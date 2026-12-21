import { httpResource } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../api/page-result';
import { NotificationDto } from '../../../api/notification-api-types';
import { serverMessage } from '../../../util/server-message';
import { NotificationDispatcher } from '../../notification-dispatcher';
import { NotificationUpdates } from '../../notification-updates';
import { NotificationReading } from '../notification-reading';

@Component({
  imports: [DatePipe, RouterLink],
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
  protected readonly notifications = httpResource<PageResult<NotificationDto>>(() =>
    `/api/shared/notifications?page=${this.page()}&pageSize=${this.pageSize}&revision=${this.updates.revision()}`,
  );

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

  protected next(): void {
    this.page.update((page) => page + 1);
  }

  protected previous(): void {
    this.page.update((page) => Math.max(1, page - 1));
  }

  protected async markAsRead(notification: NotificationDto): Promise<void> {
    if (notification.isRead) return;
    await this.run(() => this.reading.markAsRead(notification.id));
  }

  protected async markAllAsRead(): Promise<void> {
    await this.run(() => this.reading.markAllAsRead());
  }

  protected async delete(notification: NotificationDto): Promise<void> {
    await this.run(async () => {
      await this.reading.delete(notification.id);
      const notifications = this.notifications.value();
      if (!notifications || notifications.items.length === 1)
        this.page.update(page => Math.max(1, page - 1));
    });
  }

  protected async open(notification: NotificationDto): Promise<void> {
    if (!notification.isRead) {
      const succeeded = await this.run(() => this.reading.markAsRead(notification.id));
      if (!succeeded) return;
    }
    if (this.dispatcher.hasHandler(notification)) this.dispatcher.handle(notification);
  }

  private async run(command: () => Promise<void>): Promise<boolean> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await command();
      this.updates.refresh();
      return true;
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Notification is unavailable.'));
      return false;
    } finally {
      this.pending.set(false);
    }
  }
}
