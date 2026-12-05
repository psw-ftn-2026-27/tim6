import { Injectable, InjectionToken, inject } from '@angular/core';
import { NotificationCreatedDto } from '../api/notification-api-types';

export interface NotificationHandler {
  supportedTypes: string[];
  handle(notification: NotificationCreatedDto): void;
}

export const NOTIFICATION_HANDLERS = new InjectionToken<NotificationHandler[]>('Notification handlers');

@Injectable({ providedIn: 'root' })
export class NotificationDispatcher {
  private readonly handlers = inject(NOTIFICATION_HANDLERS, { optional: true }) ?? [];

  constructor() {
    const types = this.handlers.flatMap((handler) => handler.supportedTypes);
    if (new Set(types).size !== types.length) {
      throw new Error('A notification type has more than one handler.');
    }
  }

  handle(notification: NotificationCreatedDto): void {
    this.handlers.find((handler) => handler.supportedTypes.includes(notification.type))?.handle(notification);
  }

  hasHandler(notification: NotificationCreatedDto): boolean {
    return notification.entityId !== null &&
      this.handlers.some((handler) => handler.supportedTypes.includes(notification.type));
  }
}
