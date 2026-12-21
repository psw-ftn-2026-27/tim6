import { Injectable, signal } from '@angular/core';
import { NotificationCreatedDto } from '../api/notification-api-types';

@Injectable({ providedIn: 'root' })
export class NotificationUpdates {
  readonly revision = signal(0);
  readonly receivedAt = signal(0);
  readonly toasts = signal<NotificationCreatedDto[]>([]);

  received(notification: NotificationCreatedDto): void {
    this.toasts.update((current) => [...current.filter((item) => item.id !== notification.id), notification]);
    this.receivedAt.set(Date.now());
    this.refresh();
  }

  refresh(): void {
    this.revision.update((value) => value + 1);
  }

  dismiss(id: string): void {
    this.toasts.update((current) => current.filter((notification) => notification.id !== id));
  }

  clearToasts(): void {
    this.toasts.set([]);
  }
}
