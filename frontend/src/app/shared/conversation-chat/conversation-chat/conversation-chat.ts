import { DatePipe } from '@angular/common';
import { Component, effect, input, output, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import {
  AttachmentOption,
  AttachmentPicker,
  AttachmentSearch,
  AttachmentType,
  ChosenAttachment,
} from '../attachment-picker/attachment-picker';

export interface ConversationChatMessage {
  id: string;
  authorId: string;
  authorLabel: string;
  content: string | null;
  createdAt: string;
  isDeleted: boolean;
  canDelete: boolean;
  moderationTarget: ConversationChatParticipant | null;
  canEdit?: boolean;
  isEdited?: boolean;
  attachment?: ConversationChatAttachment | null;
}

export interface ConversationChatAttachment {
  type: AttachmentType;
  isAvailable: boolean;
  name: string | null;
  description: string | null;
  // The route of the attached content, built by the page.
  link: string;
}

export interface ConversationChatParticipant {
  userId: string;
  label: string;
  isPrivileged: boolean;
  mutedUntil: string | null;
  isPermanentlyMuted: boolean;
  canModerate: boolean;
}

export type ConversationMuteDuration = 'FifteenMinutes' | 'OneHour' | 'TwentyFourHours' | 'Permanent';

export interface MuteParticipantRequest {
  participantId: string;
  duration: ConversationMuteDuration;
}

export interface EditMessageRequest {
  messageId: string;
  content: string;
}

@Component({
  selector: 'app-conversation-chat',
  imports: [AttachmentPicker, DatePipe, FormField, RouterLink],
  templateUrl: './conversation-chat.html',
  styleUrl: './conversation-chat.scss',
})
export class ConversationChat {
  readonly messages = input.required<ConversationChatMessage[]>();
  readonly currentUserId = input.required<string>();
  readonly readMessageIds = input<string[] | null>(null);
  readonly showAuthors = input(true);
  readonly isMuted = input(false);
  readonly muteDescription = input<string | null>(null);
  readonly hasMore = input(false);
  readonly loading = input(false);
  readonly pending = input(false);
  readonly error = input<string | null>(null);
  readonly composerResetKey = input(0);
  // A change closes the open edit field.
  readonly editResetKey = input(0);
  // When set, this text stands in place of the composer.
  readonly composerNotice = input<string | null>(null);
  // Enter sends or saves, Shift+Enter starts a new line, Escape cancels an edit.
  readonly submitOnEnter = input(false);
  readonly canAttach = input(false);
  readonly chosenAttachment = input<ChosenAttachment | null>(null);
  readonly attachmentOptions = input<AttachmentOption[]>([]);
  readonly attachmentPageCount = input(1);
  readonly attachmentsLoading = input(false);
  readonly attachmentsFailed = input(false);

  readonly sendMessage = output<string>();
  readonly editMessage = output<EditMessageRequest>();
  readonly deleteMessage = output<string>();
  readonly muteParticipant = output<MuteParticipantRequest>();
  readonly unmuteParticipant = output<string>();
  readonly loadOlderMessages = output<void>();
  readonly searchAttachments = output<AttachmentSearch>();
  readonly attachmentChanged = output<ChosenAttachment | null>();

  private readonly model = signal({ content: '' });
  protected readonly confirmingMessageId = signal<string | null>(null);
  protected readonly messageForm = form(this.model, (path) => {
    required(path.content, { message: 'Message cannot be empty.' });
  });

  protected readonly editingMessageId = signal<string | null>(null);
  protected readonly editForm = form(signal({ content: '' }), (path) => {
    required(path.content, { message: 'Message cannot be empty.' });
  });
  protected readonly pickingAttachment = signal(false);

  private lastResetKey = 0;
  private lastEditResetKey = 0;

  constructor() {
    effect(() => {
      const resetKey = this.composerResetKey();
      if (resetKey !== this.lastResetKey) {
        this.lastResetKey = resetKey;
        this.messageForm().reset({ content: '' });
        this.pickingAttachment.set(false);
      }
    });

    effect(() => {
      const resetKey = this.editResetKey();
      if (resetKey !== this.lastEditResetKey) {
        this.lastEditResetKey = resetKey;
        this.editingMessageId.set(null);
      }
    });
  }

  protected submit(event: Event): void {
    event.preventDefault();
    if (!this.messageForm().valid() || this.pending() || this.isMuted()) {
      return;
    }
    this.sendMessage.emit(this.messageForm.content().value());
  }

  protected sendOnEnter(event: Event): void {
    if (!this.isShortcut(event)) return;
    event.preventDefault();
    if (this.messageForm.content().value().trim() !== '') this.submit(event);
  }

  protected saveOnEnter(event: Event, messageId: string): void {
    if (!this.isShortcut(event)) return;
    event.preventDefault();
    if (this.editForm.content().value().trim() !== '') this.submitEdit(event, messageId);
  }

  protected cancelOnEscape(event: Event): void {
    if (this.isShortcut(event) && !this.pending()) this.editingMessageId.set(null);
  }

  // While text is composed with an input method, Enter and Escape belong to that method.
  private isShortcut(event: Event): boolean {
    return this.submitOnEnter() && !(event as KeyboardEvent).isComposing;
  }

  protected startEdit(message: ConversationChatMessage): void {
    this.editForm().reset({ content: message.content ?? '' });
    this.editingMessageId.set(message.id);
  }

  protected submitEdit(event: Event, messageId: string): void {
    event.preventDefault();
    if (!this.editForm().valid() || this.pending()) return;
    this.editMessage.emit({ messageId, content: this.editForm.content().value() });
  }

  protected chooseAttachment(attachment: ChosenAttachment): void {
    this.pickingAttachment.set(false);
    this.attachmentChanged.emit(attachment);
  }

  protected requestDelete(messageId: string): void {
    this.confirmingMessageId.set(messageId);
  }

  protected confirmDelete(): void {
    const messageId = this.confirmingMessageId();
    if (messageId === null) return;
    this.confirmingMessageId.set(null);
    this.deleteMessage.emit(messageId);
  }
}
