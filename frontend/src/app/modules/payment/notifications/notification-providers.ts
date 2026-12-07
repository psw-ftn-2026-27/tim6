import { Provider } from '@angular/core';
import { NOTIFICATION_HANDLERS } from '../../../shared/notifications/notification-dispatcher';
import { GiftCardReceivedHandler } from './gift-card-received-handler';

export function providePaymentNotificationHandlers(): Provider[] {
  return [{ provide: NOTIFICATION_HANDLERS, useClass: GiftCardReceivedHandler, multi: true }];
}
