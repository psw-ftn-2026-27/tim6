import { httpResource } from '@angular/common/http';
import { Component, effect, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { RouterLink, RouterOutlet } from '@angular/router';
import { Auth } from './core/auth/auth';
import { Analytics } from './shared/analytics/analytics';
import { NotificationCreatedDto } from './shared/api/notification-api-types';
import { NotificationDispatcher } from './shared/notifications/notification-dispatcher';
import { NotificationUpdates } from './shared/notifications/notification-updates';
import { NotificationReading } from './shared/notifications/notification-reading/notification-reading';

@Component({
  imports: [RouterLink, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly auth = inject(Auth);
  protected readonly analytics = inject(Analytics);
  protected readonly updates = inject(NotificationUpdates);
  protected readonly dispatcher = inject(NotificationDispatcher);
  private readonly notificationReading = inject(NotificationReading);
  protected readonly toastPending = signal(false);
  protected readonly unreadCount = httpResource<number>(() =>
    this.canReadNotifications() ? '/api/shared/notifications/unread-count' : undefined,
  );
  private connection: HubConnection | null = null;
  private readonly toastTimeouts = new Map<string, ReturnType<typeof setTimeout>>();

  constructor() {
    effect(() => {
      const token = this.auth.accessToken();
      void this.connect(token);
    });
    effect(() => {
      this.updates.revision();
      this.unreadCount.reload();
    });
  }

  protected async openToast(notification: NotificationCreatedDto): Promise<void> {
    if (this.toastPending()) return;
    this.toastPending.set(true);
    const timeout = this.toastTimeouts.get(notification.id);
    if (timeout) clearTimeout(timeout);
    this.toastTimeouts.delete(notification.id);
    try {
      await this.notificationReading.markAsRead(notification.id);
    } catch {
      // The next HTTP read will show the saved notification state.
    } finally {
      this.updates.refresh();
      this.dismissToast(notification.id);
      this.toastPending.set(false);
      this.dispatcher.handle(notification);
    }
  }

  protected canReadNotifications(): boolean {
    const roles = this.auth.user()?.roles ?? [];
    return roles.includes('explorer') || roles.includes('administrator');
  }

  private async connect(token: string | null): Promise<void> {
    for (const timeout of this.toastTimeouts.values()) clearTimeout(timeout);
    this.toastTimeouts.clear();
    this.updates.clearToasts();
    if (this.connection) {
      const previous = this.connection;
      this.connection = null;
      await previous.stop();
    }
    if (!token || !this.canReadNotifications()) return;

    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/shared/notifications', { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .build();
    this.connection = connection;
    connection.on('NotificationCreated', (notification: NotificationCreatedDto) => {
      this.updates.received(notification);
      const previousTimeout = this.toastTimeouts.get(notification.id);
      if (previousTimeout) clearTimeout(previousTimeout);
      this.toastTimeouts.set(notification.id, setTimeout(() => this.dismissToast(notification.id), 6000));
    });
    connection.onreconnected(() => this.updates.refresh());
    try {
      await connection.start();
      if (this.connection === connection) this.updates.refresh();
      else await connection.stop();
    } catch {
      // The saved state remains available through HTTP and on the next connection.
    }
  }

  private dismissToast(id: string): void {
    const timeout = this.toastTimeouts.get(id);
    if (timeout) clearTimeout(timeout);
    this.toastTimeouts.delete(id);
    this.updates.dismiss(id);
  }
}
