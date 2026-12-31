import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NotificationCreatedDto } from '../../../shared/api/notification-api-types';
import { NotificationHandler } from '../../../shared/notifications/notification-dispatcher';

// A member whose team set off on a group hunt opens the game.
@Injectable()
export class TeamDepartedHandler implements NotificationHandler {
  private readonly router = inject(Router);
  readonly supportedTypes = ['games.team-departed'];

  handle(notification: NotificationCreatedDto): void {
    if (notification.entityId === null) {
      return;
    }
    void this.router.navigate(['/games/group-hunt-runs', notification.entityId]);
  }
}
