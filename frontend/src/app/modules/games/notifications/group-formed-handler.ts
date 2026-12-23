import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NotificationCreatedDto } from '../../../shared/api/notification-api-types';
import { NotificationHandler } from '../../../shared/notifications/notification-dispatcher';

// A member of a newly formed group opens the waiting room of the group hunt, where the group is shown.
@Injectable()
export class GroupFormedHandler implements NotificationHandler {
  private readonly router = inject(Router);
  readonly supportedTypes = ['games.group-hunt-group-formed'];

  handle(notification: NotificationCreatedDto): void {
    if (notification.entityId === null) {
      return;
    }
    void this.router.navigate(['/games/group-hunts', notification.entityId, 'waiting-room']);
  }
}
