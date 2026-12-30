import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, signal } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { Navigation, Router, RouterLink, RouterOutlet } from '@angular/router';
import { Auth } from './core/auth/auth';
import { Analytics } from './shared/analytics/analytics';
import { NotificationCreatedDto } from './shared/api/notification-api-types';
import { NavigationGroupKey, NavigationMenu } from './shared/navigation/navigation-menu';
import { NotificationDispatcher } from './shared/notifications/notification-dispatcher';
import { NotificationUpdates } from './shared/notifications/notification-updates';
import { NotificationReading } from './shared/notifications/notification-reading/notification-reading';

// What is open in the header, and the page it was opened on.
interface HeaderState {
  page: Navigation | null;
  menuOpen: boolean;
  group: NavigationGroupKey | null;
}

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
  protected readonly navigation = inject(NavigationMenu);
  private readonly notificationReading = inject(NotificationReading);
  private readonly router = inject(Router);

  private readonly headerState = signal<HeaderState | null>(null);
  // The router reports a new page after every navigation, whatever started it. What was opened on
  // an earlier page then no longer counts as open.
  private readonly openState = computed(() => {
    const state = this.headerState();
    return state?.page === this.router.lastSuccessfulNavigation() ? state : null;
  });
  // The "Menu" button exists only on a narrow screen; the open group is shared by both widths.
  protected readonly menuOpen = computed(() => this.openState()?.menuOpen ?? false);
  protected readonly openGroup = computed(() =>
    this.navigation.groups().find((group) => group.key === this.openState()?.group),
  );
  protected readonly currentGroup = computed(() => {
    const address = this.router.lastSuccessfulNavigation()?.finalUrl?.toString() ?? '';
    return this.navigation.groupOf(address.split(/[?#]/)[0]);
  });

  protected readonly toastPending = signal(false);
  protected readonly unreadCount = httpResource<number>(() => {
    if (!this.canReadNotifications()) return undefined;
    return `/api/shared/notifications/unread-count?revision=${this.updates.revision()}`;
  });
  private connection: HubConnection | null = null;
  private reconnectTimeout: ReturnType<typeof setTimeout> | null = null;
  private readonly toastTimeouts = new Map<string, ReturnType<typeof setTimeout>>();

  constructor() {
    effect(() => {
      const token = this.auth.accessToken();
      void this.connect(token);
    });
  }

  protected async openToast(notification: NotificationCreatedDto): Promise<void> {
    if (this.toastPending()) return;
    this.closeMenu();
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

  protected toggleMenu(): void {
    this.headerState.set({
      page: this.router.lastSuccessfulNavigation(),
      menuOpen: !this.menuOpen(),
      group: null,
    });
  }

  protected toggleGroup(key: NavigationGroupKey): void {
    this.headerState.set({
      page: this.router.lastSuccessfulNavigation(),
      menuOpen: this.menuOpen(),
      group: this.openGroup()?.key === key ? null : key,
    });
  }

  // Also called by every link in the header and by a notification message: going to the current
  // page starts no navigation.
  protected closeMenu(): void {
    this.headerState.set(null);
  }

  protected logout(): void {
    this.closeMenu();
    this.auth.logout();
    void this.router.navigateByUrl('/');
  }

  private async connect(token: string | null): Promise<void> {
    this.clearReconnectTimeout();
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
    connection.onclose(() => this.scheduleReconnect(connection));
    await this.start(connection);
  }

  private async start(connection: HubConnection): Promise<void> {
    try {
      await connection.start();
      if (this.connection === connection) this.updates.refresh();
      else await connection.stop();
    } catch {
      this.scheduleReconnect(connection);
    }
  }

  private scheduleReconnect(connection: HubConnection): void {
    if (this.connection !== connection || this.reconnectTimeout) return;
    this.reconnectTimeout = setTimeout(() => {
      this.reconnectTimeout = null;
      if (this.connection === connection) void this.start(connection);
    }, 5000);
  }

  private clearReconnectTimeout(): void {
    if (this.reconnectTimeout) clearTimeout(this.reconnectTimeout);
    this.reconnectTimeout = null;
  }

  private dismissToast(id: string): void {
    const timeout = this.toastTimeouts.get(id);
    if (timeout) clearTimeout(timeout);
    this.toastTimeouts.delete(id);
    this.updates.dismiss(id);
  }
}
