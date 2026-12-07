import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { NotificationHandler } from '../../../shared/notifications/notification-dispatcher';

@Injectable()
export class GiftCardReceivedHandler implements NotificationHandler {
  private readonly router = inject(Router);
  readonly supportedTypes = ['payment.gift-card-received'];

  handle(): void {
    void this.router.navigate(['/payment/gift-cards']);
  }
}
