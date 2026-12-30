import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../api/page-result';
import { NotificationDto } from '../../../api/notification-api-types';
import { Confirmation } from '../../../confirmation/confirmation';
import { EmptyState } from '../../../empty-state/empty-state';
import { ListState } from '../../../list-state/list-state';
import { Pagination } from '../../../pagination/pagination';
import { serverMessage } from '../../../util/server-message';
import { NotificationDispatcher } from '../../notification-dispatcher';
import { NotificationUpdates } from '../../notification-updates';
import { NotificationReading } from '../notification-reading';

@Component({
  imports: [Confirmation, DatePipe, EmptyState, ListState, Pagination, RouterLink],
  selector: 'app-notification-list',
  templateUrl: './notification-list.html',
  styleUrl: './notification-list.scss',
})
export class NotificationList {
  private readonly reading = inject(NotificationReading);
  private readonly updates = inject(NotificationUpdates);
  private readonly relativeTimeFormatter = new Intl.RelativeTimeFormat('en', { numeric: 'auto' });
  private readonly openedAt = Date.now();
  private readonly receivedAtOnOpen = this.updates.receivedAt();
  protected readonly dispatcher = inject(NotificationDispatcher);

  protected readonly page = signal(1);
  protected readonly pageSize = 20;
  protected readonly displayedAt = computed(() => {
    const receivedAt = this.updates.receivedAt();
    return receivedAt === this.receivedAtOnOpen ? this.openedAt : receivedAt;
  });
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);
  // The open delete confirmation, at most one on the page. It holds the revision of the shown
  // list, so a notification that arrives meanwhile does not read the list again.
  protected readonly confirmation = signal<{ notificationId: string; revision: number } | null>(null);
  protected readonly confirmationError = signal<string | null>(null);

  // A computed address: opening a confirmation leaves the text the same, so nothing is read again.
  private readonly address = computed(() => {
    const revision = this.confirmation()?.revision ?? this.updates.revision();
    return `/api/shared/notifications?page=${this.page()}&pageSize=${this.pageSize}&revision=${revision}`;
  });
  protected readonly notifications = httpResource<PageResult<NotificationDto>>(() => this.address());

  // The list that stays on the screen while the list at `address` loads.
  private readonly previousNotifications = signal<{
    address: string;
    result: PageResult<NotificationDto>;
  } | null>(null);
  protected readonly displayedNotifications = computed(() => {
    if (this.notifications.hasValue()) return this.notifications.value();
    const previous = this.previousNotifications();
    return this.notifications.isLoading() && previous?.address === this.address() ? previous.result : null;
  });
  protected readonly loadError = computed(() =>
    this.notifications.error() && !this.notifications.isLoading()
      ? serverMessage(this.notifications.error(), 'Could not load notifications.')
      : null,
  );
  protected readonly busy = computed(() => this.pending() || this.notifications.isLoading());

  protected relativeTime(createdAt: string): string {
    const elapsedSeconds = Math.max(0, Math.round((this.displayedAt() - new Date(createdAt).getTime()) / 1000));
    if (elapsedSeconds < 45) return 'just now';
    if (elapsedSeconds < 3600) return this.relativeTimeFormatter.format(-Math.round(elapsedSeconds / 60), 'minute');
    if (elapsedSeconds < 86400) return this.relativeTimeFormatter.format(-Math.round(elapsedSeconds / 3600), 'hour');
    if (elapsedSeconds < 604800) return this.relativeTimeFormatter.format(-Math.round(elapsedSeconds / 86400), 'day');
    if (elapsedSeconds < 2592000) return this.relativeTimeFormatter.format(-Math.round(elapsedSeconds / 604800), 'week');
    if (elapsedSeconds < 31536000) return this.relativeTimeFormatter.format(-Math.round(elapsedSeconds / 2592000), 'month');
    return this.relativeTimeFormatter.format(-Math.round(elapsedSeconds / 31536000), 'year');
  }

  protected changePage(page: number): void {
    this.startAction();
    this.keepList(() => this.page.set(page));
  }

  protected tryAgain(): void {
    this.startAction();
    this.notifications.reload();
  }

  protected async markAsRead(notification: NotificationDto): Promise<void> {
    if (notification.isRead) return;
    await this.run(() => this.reading.markAsRead(notification.id));
  }

  protected async markAllAsRead(): Promise<void> {
    await this.run(() => this.reading.markAllAsRead());
  }

  protected async open(notification: NotificationDto): Promise<void> {
    if (notification.isRead) {
      this.startAction();
    } else {
      const succeeded = await this.run(() => this.reading.markAsRead(notification.id));
      if (!succeeded) return;
    }
    if (this.dispatcher.hasHandler(notification)) this.dispatcher.handle(notification);
  }

  // Replaces the confirmation that is already open, if any, and keeps the revision it held.
  protected askToDelete(notification: NotificationDto): void {
    this.error.set(null);
    this.confirmationError.set(null);
    this.confirmation.update((open) => ({
      notificationId: notification.id,
      revision: open?.revision ?? this.updates.revision(),
    }));
  }

  protected cancelDelete(): void {
    this.startAction();
  }

  protected async delete(notification: NotificationDto): Promise<void> {
    this.pending.set(true);
    this.confirmationError.set(null);
    try {
      await this.reading.delete(notification.id);
      this.showWithoutDeleted();
    } catch (failure) {
      const message = serverMessage(failure, 'Could not delete the notification.');
      if (failure instanceof HttpErrorResponse && failure.status === 404) {
        this.error.set(message);
        this.showWithoutDeleted();
      } else {
        this.confirmationError.set(message);
        // The open confirmation holds the old revision, so the list is read again once it closes.
        this.updates.refresh();
      }
    } finally {
      this.pending.set(false);
    }
  }

  // Every action of the user removes the previous message and closes an open confirmation.
  private startAction(): void {
    this.error.set(null);
    this.keepList(() => this.confirmation.set(null));
  }

  private showWithoutDeleted(): void {
    const emptiesPage = this.page() > 1 && this.displayedNotifications()?.items.length === 1;
    this.keepList(() => {
      this.confirmation.set(null);
      if (emptiesPage) this.page.update((page) => page - 1);
      this.updates.refresh();
    });
  }

  // Runs a change of the address. The shown list is taken first, because the resource drops it
  // when the address changes, and is kept for the new address only: a notification that arrives
  // later changes the address again and never brings an older list back.
  private keepList(change: () => void): void {
    const shown = this.displayedNotifications();
    change();
    this.previousNotifications.set(
      shown !== null && shown.items.length > 0 ? { address: this.address(), result: shown } : null,
    );
  }

  private async run(command: () => Promise<void>): Promise<boolean> {
    this.startAction();
    this.pending.set(true);
    try {
      await command();
      this.keepList(() => this.updates.refresh());
      return true;
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Notification is unavailable.'));
      return false;
    } finally {
      this.pending.set(false);
    }
  }
}
