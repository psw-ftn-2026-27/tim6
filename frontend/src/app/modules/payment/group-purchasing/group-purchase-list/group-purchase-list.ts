import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GroupPurchaseStatus, GroupPurchaseSummaryDto } from '../../api/payment-api-types';

@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-group-purchase-list',
  styleUrl: './group-purchase-list.scss',
  templateUrl: './group-purchase-list.html',
})
export class GroupPurchaseList {
  // Both the purchases the explorer opened and the ones a friend added them to.
  protected readonly groupPurchases = httpResource<GroupPurchaseSummaryDto[]>(
    () => '/api/payment/group-purchases/mine',
  );

  protected statusLabel(status: GroupPurchaseStatus): string {
    switch (status) {
      case 'Open':
        return 'otvorena';
      case 'Completed':
        return 'završena';
      case 'Expired':
        return 'istekla';
    }
  }
}
