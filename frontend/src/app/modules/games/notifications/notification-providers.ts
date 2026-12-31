import { Provider } from '@angular/core';
import { NOTIFICATION_HANDLERS } from '../../../shared/notifications/notification-dispatcher';
import { GroupFormedHandler } from './group-formed-handler';
import { TeamDepartedHandler } from './team-departed-handler';
import { TeamInvitationHandler } from './team-invitation-handler';

export function provideGamesNotificationHandlers(): Provider[] {
  return [
    { provide: NOTIFICATION_HANDLERS, useClass: GroupFormedHandler, multi: true },
    { provide: NOTIFICATION_HANDLERS, useClass: TeamInvitationHandler, multi: true },
    { provide: NOTIFICATION_HANDLERS, useClass: TeamDepartedHandler, multi: true },
  ];
}
