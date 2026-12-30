import { httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { DiscountReportDto } from '../../api/payment-api-types';
import { DiscountTiers } from '../discount-tiers/discount-tiers';

@Component({
  imports: [DiscountTiers, RouterLink],
  selector: 'app-discount-report',
  styleUrl: './discount-report.scss',
  templateUrl: './discount-report.html',
})
export class DiscountReport {
  readonly id = input.required<string>();

  protected readonly report = httpResource<DiscountReportDto>(
    () => `/api/payment/discounts/${this.id()}/report`,
  );

  // A discount that has not ended, belongs to someone else or does not exist is refused by
  // the server; the page shows the server's message instead of the table.
  protected readonly errorMessage = computed(() =>
    serverMessage(this.report.error(), 'Izveštaj nije moguće učitati.'),
  );

  // The server sends a day without time, "2026-12-09", so it is shown as written.
  protected date(value: string): string {
    const [year, month, day] = value.split('-');
    return `${day}.${month}.${year}.`;
  }
}
