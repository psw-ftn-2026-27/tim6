import { Provider } from '@angular/core';
import { NOTIFICATION_HANDLERS } from '../../../shared/notifications/notification-dispatcher';
import { GroupFormedHandler } from './group-formed-handler';

export function provideGamesNotificationHandlers(): Provider[] {
  return [{ provide: NOTIFICATION_HANDLERS, useClass: GroupFormedHandler, multi: true }];
}
