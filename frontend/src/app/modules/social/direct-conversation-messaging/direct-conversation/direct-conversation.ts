import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { marked } from 'marked';
import { Auth } from '../../../../core/auth/auth';
import { ConversationChangedEvent } from '../../../../shared/api/conversation-changed-event';
import { PageResult } from '../../../../shared/api/page-result';
import {
  AttachmentSearch,
  ChosenAttachment,
} from '../../../../shared/conversation-chat/attachment-picker/attachment-picker';
import {
  ConversationChat,
  ConversationChatAttachment,
  ConversationChatMessage,
  EditMessageRequest,
} from '../../../../shared/conversation-chat/conversation-chat/conversation-chat';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  AttachmentOptionDto,
  ChatMessageDto,
  ConversationDto,
  MessageAttachmentDto,
  MessageCursorDto,
  MessagePageDto,
} from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { DirectConversationMessaging } from '../direct-conversation-messaging';

const ATTACHMENT_PAGE_SIZE = 5;

type MessageRequestKind = 'latest' | 'older' | 'catchup';

interface MessageRequest {
  cursor: MessageCursorDto | null;
  kind: MessageRequestKind;
  nonce: number;
}

@Component({
  selector: 'app-direct-conversation',
  imports: [ConversationChat, RouterLink, SocialMenu],
  templateUrl: './direct-conversation.html',
  styleUrl: './direct-conversation.scss',
})
export class DirectConversation {
  readonly conversationId = input.required<string>();

  protected readonly auth = inject(Auth);
  private readonly messaging = inject(DirectConversationMessaging);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly conversation = httpResource<ConversationDto>(
    () => `/api/social/conversations/${this.conversationId()}`,
  );

  private readonly messageRequest = signal<MessageRequest>({ cursor: null, kind: 'latest', nonce: 0 });
  protected readonly messagePage = httpResource<MessagePageDto>(() => {
    const request = this.messageRequest();
    const parameters = new URLSearchParams({ pageSize: '20', request: request.nonce.toString() });
    if (request.cursor !== null) {
      parameters.set('cursorCreatedAt', request.cursor.createdAt);
      parameters.set('cursorId', request.cursor.id);
      parameters.set('afterCursor', (request.kind === 'catchup').toString());
    }
    return `/api/social/conversations/${this.conversationId()}/messages?${parameters.toString()}`;
  });

  protected readonly attachmentSearch = signal<AttachmentSearch | null>(null);
  protected readonly attachmentOptions = httpResource<PageResult<AttachmentOptionDto>>(() => {
    const search = this.attachmentSearch();
    if (search === null) return undefined;
    const nameFragment = encodeURIComponent(search.nameFragment);
    return `/api/social/conversations/attachment-options?type=${search.type}&nameFragment=${nameFragment}&page=${search.page}&pageSize=${ATTACHMENT_PAGE_SIZE}`;
  });
  protected readonly attachmentPageCount = computed(() => {
    const totalCount = this.attachmentOptions.hasValue()
      ? this.attachmentOptions.value().totalCount
      : 0;
    return Math.max(1, Math.ceil(totalCount / ATTACHMENT_PAGE_SIZE));
  });
  protected readonly chosenAttachment = signal<ChosenAttachment | null>(null);

  private readonly messages = signal<ChatMessageDto[]>([]);
  protected readonly hasMore = signal(false);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  private readonly sendError = signal<string | null>(null);
  private readonly readError = signal<string | null>(null);
  private readonly liveError = signal<string | null>(null);
  protected readonly composerResetKey = signal(0);
  protected readonly editResetKey = signal(0);

  private processedPage: MessagePageDto | undefined;
  private lastReadAttempt = 0;
  private connection: HubConnection | null = null;
  private destroyed = false;

  protected readonly currentUserId = computed(() => this.auth.user()?.id ?? '');
  // Reading value() of a resource that failed to load throws, so it is read only when present.
  private readonly loadedConversation = computed(() =>
    this.conversation.hasValue() ? this.conversation.value() : undefined,
  );
  // While the conversation is loading or failed to load, it is unknown whether the users are
  // connected, so there is no notice, but editing is not offered either.
  protected readonly composerNotice = computed(() =>
    this.loadedConversation()?.canMessage === false
      ? 'You are no longer connected with this user, so you cannot send new messages.'
      : null,
  );
  private readonly participantLabels = computed(
    () => new Map(
      (this.loadedConversation()?.participants ?? []).map(
        (participant) => [participant.userId, participant.userEmail ?? 'User'],
      ),
    ),
  );
  protected readonly conversationTitle = computed(() => {
    const otherParticipant = this.loadedConversation()?.participants.find(
      (participant) => participant.userId !== this.currentUserId(),
    );
    return otherParticipant?.userEmail ?? 'User';
  });
  protected readonly chatMessages = computed<ConversationChatMessage[]>(() =>
    this.messages().map((message) => ({
      id: message.id,
      authorId: message.authorId,
      authorLabel:
        message.authorId === this.currentUserId()
          ? 'You'
          : (this.participantLabels().get(message.authorId) ?? 'User'),
      content: message.content,
      createdAt: message.createdAt,
      isDeleted: message.isDeleted,
      canDelete: !message.isDeleted && message.authorId === this.currentUserId(),
      moderationTarget: null,
      canEdit:
        !message.isDeleted &&
        message.authorId === this.currentUserId() &&
        this.loadedConversation()?.canMessage === true,
      isEdited: message.isEdited,
      attachment: message.attachment === null ? null : this.toChatAttachment(message.attachment),
    })),
  );
  protected readonly readMessageIds = computed(() =>
    this.messages().filter((message) => message.isRead).map((message) => message.id),
  );
  protected readonly displayError = computed(() => {
    if (this.error() !== null) return this.error();
    // A failed send reloads the conversation. If the users are no longer connected, the notice
    // in place of the composer already says so; any other reason is shown here.
    if (this.sendError() !== null && !this.conversation.isLoading() && this.composerNotice() === null) {
      return this.sendError();
    }
    if (this.readError() !== null) return this.readError();
    if (this.liveError() !== null) return this.liveError();
    if (this.conversation.error()) return serverMessage(this.conversation.error(), 'Could not load the conversation.');
    if (this.messagePage.error()) return serverMessage(this.messagePage.error(), 'Could not load messages.');
    return null;
  });

  constructor() {
    effect(() => {
      const page = this.messagePage.value();
      if (page === undefined || page === this.processedPage) return;
      const isFirstPage = this.processedPage === undefined;
      this.processedPage = page;
      const request = this.messageRequest();
      untracked(() => {
        this.applyPage(page, request);
        if (isFirstPage || (request.kind !== 'older' && this.hasUnreadFromOther(page))) {
          void this.markAsRead();
        }
      });
    });

    effect(() => {
      const conversationId = this.conversationId();
      untracked(() => {
        this.messages.set([]);
        this.hasMore.set(false);
        this.processedPage = undefined;
        this.lastReadAttempt++;
        this.readError.set(null);
        // A draft, a chosen attachment and an open edit field belong to the previous conversation.
        this.chosenAttachment.set(null);
        this.composerResetKey.update((value) => value + 1);
        this.editResetKey.update((value) => value + 1);
        this.messageRequest.set({ cursor: null, kind: 'latest', nonce: this.messageRequest().nonce + 1 });
        void this.connect(conversationId);
      });
    });

    this.destroyRef.onDestroy(() => {
      this.destroyed = true;
      void this.connection?.stop();
    });
  }

  protected loadOlder(): void {
    const oldest = this.messages()[0];
    if (oldest === undefined) return;
    this.messageRequest.set({
      cursor: { createdAt: oldest.createdAt, id: oldest.id },
      kind: 'older',
      nonce: this.messageRequest().nonce + 1,
    });
  }

  protected async send(content: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.sendError.set(null);
    const chosen = this.chosenAttachment();
    try {
      await this.messaging.send(this.conversationId(), {
        content,
        attachment: chosen === null ? null : { type: chosen.type, referenceId: chosen.id },
      });
      this.chosenAttachment.set(null);
      this.composerResetKey.update((value) => value + 1);
      this.catchUp();
    } catch (failure) {
      this.sendError.set(serverMessage(failure, 'Could not send the message.'));
      // The users may no longer be connected; the fresh conversation then locks the composer.
      this.conversation.reload();
    } finally {
      this.pending.set(false);
    }
  }

  protected async edit(request: EditMessageRequest): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.sendError.set(null);
    try {
      await this.messaging.edit(request.messageId, { content: request.content });
      this.editResetKey.update((value) => value + 1);
      this.reloadLatest(true);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not edit the message.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async delete(messageId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    this.sendError.set(null);
    try {
      await this.messaging.delete(messageId);
      this.reloadLatest(true);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not delete the message.'));
    } finally {
      this.pending.set(false);
    }
  }

  private toChatAttachment(attachment: MessageAttachmentDto): ConversationChatAttachment {
    return {
      type: attachment.type,
      isAvailable: attachment.isAvailable,
      name: attachment.name,
      description:
        attachment.type === 'Blog' && attachment.description !== null
          ? this.toPlainText(attachment.description)
          : attachment.description,
      link:
        attachment.type === 'Tour'
          ? `/exploration/tours/${attachment.referenceId}`
          : `/social/${attachment.referenceId}`,
    };
  }

  // A blog's description is Markdown; the card shows its plain text, like the blog list.
  private toPlainText(markdown: string): string {
    const html = marked.parse(markdown, { async: false });
    return new DOMParser().parseFromString(html, 'text/html').body.textContent ?? '';
  }

  private hasUnreadFromOther(page: MessagePageDto): boolean {
    return page.items.some(
      (message) => message.authorId !== this.currentUserId() && !message.isRead && !message.isDeleted,
    );
  }

  // Only the latest attempt reports its outcome; opening another conversation outdates it too.
  private async markAsRead(): Promise<void> {
    const attempt = ++this.lastReadAttempt;
    try {
      await this.messaging.markAsRead(this.conversationId());
      if (attempt === this.lastReadAttempt) this.readError.set(null);
    } catch {
      if (attempt === this.lastReadAttempt) {
        this.readError.set('Could not mark messages as read.');
      }
    }
  }

  private applyPage(page: MessagePageDto, request: MessageRequest): void {
    const merged = new Map(this.messages().map((message) => [message.id, message]));
    page.items.forEach((message) => merged.set(message.id, message));
    this.messages.set(
      [...merged.values()].sort(
        (left, right) => left.createdAt.localeCompare(right.createdAt) || left.id.localeCompare(right.id),
      ),
    );

    if (request.kind === 'catchup' && page.hasMore && page.nextCursor !== null) {
      this.messageRequest.set({
        cursor: page.nextCursor,
        kind: 'catchup',
        nonce: request.nonce + 1,
      });
      return;
    }
    if (request.kind !== 'catchup') {
      this.hasMore.set(page.hasMore);
    }
  }

  private catchUp(): void {
    const newest = this.messages().at(-1);
    if (newest === undefined) {
      this.reloadLatest(false);
      return;
    }
    this.messageRequest.set({
      cursor: { createdAt: newest.createdAt, id: newest.id },
      kind: 'catchup',
      nonce: this.messageRequest().nonce + 1,
    });
  }

  private reloadLatest(clear: boolean): void {
    if (clear) this.messages.set([]);
    this.messageRequest.set({ cursor: null, kind: 'latest', nonce: this.messageRequest().nonce + 1 });
    this.conversation.reload();
  }

  private async connect(conversationId: string): Promise<void> {
    await this.connection?.stop();
    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/social/conversations', {
        accessTokenFactory: () => this.auth.accessToken() ?? '',
      })
      .withAutomaticReconnect()
      .build();
    this.connection = connection;

    connection.on('ConversationChanged', (event: ConversationChangedEvent) => {
      if (event.conversationId !== conversationId) return;
      if (event.changeType === 'MessageDeleted') this.reloadLatest(true);
      else this.catchUp();
    });
    connection.onreconnected(async () => {
      try {
        await connection.invoke('JoinConversation', conversationId);
        this.liveError.set(null);
        this.catchUp();
      } catch {
        this.liveError.set('Could not restore live conversation updates.');
      }
    });
    connection.onclose(() => {
      if (!this.destroyed) this.liveError.set('Live updates are temporarily unavailable.');
    });

    try {
      await connection.start();
      await connection.invoke('JoinConversation', conversationId);
      this.liveError.set(null);
    } catch {
      if (!this.destroyed) this.liveError.set('Could not connect to live conversation updates.');
    }
  }
}
