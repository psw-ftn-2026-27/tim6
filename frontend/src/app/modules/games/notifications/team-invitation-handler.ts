import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NotificationCreatedDto } from '../../../shared/api/notification-api-types';
import { NotificationHandler } from '../../../shared/notifications/notification-dispatcher';

// A member whose team was invited to a group hunt opens the team page, where they answer.
@Injectable()
export class TeamInvitationHandler implements NotificationHandler {
  private readonly router = inject(Router);
  readonly supportedTypes = ['games.team-invitation'];

  handle(notification: NotificationCreatedDto): void {
    if (notification.entityId === null) {
      return;
    }
    void this.router.navigate(['/games/teams', notification.entityId]);
  }
}
