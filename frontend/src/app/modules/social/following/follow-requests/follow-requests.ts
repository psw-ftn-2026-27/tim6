import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { ReceivedFollowRequestDto, SentFollowRequestDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { Following } from '../following';

interface FollowRequestRow {
  id: string;
  userId: string;
  email: string | null;
  createdAt: string;
  direction: 'sent' | 'received';
}

@Component({
  imports: [DatePipe, FormField, SocialMenu],
  selector: 'app-follow-requests',
  styleUrl: './follow-requests.scss',
  templateUrl: './follow-requests.html',
})
export class FollowRequests {
  private readonly following = inject(Following);
  protected readonly auth = inject(Auth);

  protected readonly sent = httpResource<SentFollowRequestDto[]>(
    () => '/api/social/follows/requests/sent',
  );
  protected readonly received = httpResource<ReceivedFollowRequestDto[]>(
    () => '/api/social/follows/requests/received',
  );

  protected readonly rows = computed<FollowRequestRow[]>(() => {
    const sentRows = (this.sent.value() ?? []).map((request) => ({
        id: request.id,
        userId: request.recipientId,
        email: request.email,
        createdAt: request.createdAt,
        direction: 'sent' as const,
      }));
    const receivedRows = (this.received.value() ?? []).map((request) => ({
      id: request.id,
      userId: request.senderId,
      email: request.email,
      createdAt: request.createdAt,
      direction: 'received' as const,
    }));
    return [...sentRows, ...receivedRows].sort((a, b) => b.createdAt.localeCompare(a.createdAt));
  });

  private readonly filterModel = signal({ email: '' });
  protected readonly filterForm = form(this.filterModel);
  protected readonly visibleRows = computed(() => {
    const filter = this.filterModel().email.trim().toLowerCase();
    return this.rows().filter((request) =>
      (request.email ?? request.userId).toLowerCase().includes(filter),
    );
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async cancel(requestId: string): Promise<void> {
    await this.run(() => this.following.cancelRequest(requestId), 'Could not cancel the follow request.');
  }

  protected async accept(requestId: string): Promise<void> {
    await this.run(() => this.following.acceptRequest(requestId), 'Could not accept the follow request.');
  }

  protected async reject(requestId: string): Promise<void> {
    await this.run(() => this.following.rejectRequest(requestId), 'Could not reject the follow request.');
  }

  private async run(action: () => Promise<void>, errorMessage: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await action();
    } catch (failure) {
      this.error.set(serverMessage(failure, errorMessage));
    } finally {
      // A failed command may still have changed the server state, so the lists are re-read either way.
      this.sent.reload();
      this.received.reload();
      this.pending.set(false);
    }
  }
}
