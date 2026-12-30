import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DiscountDto, DiscountStatus } from '../../api/payment-api-types';
import { DiscountTiers } from '../discount-tiers/discount-tiers';

@Component({
  imports: [DiscountTiers, RouterLink],
  selector: 'app-discount-card',
  styleUrl: './discount-card.scss',
  templateUrl: './discount-card.html',
})
export class DiscountCard {
  readonly discount = input.required<DiscountDto>();
  readonly pending = input(false);

  readonly edit = output<void>();
  readonly delete = output<void>();
  readonly endEarly = output<void>();

  protected statusLabel(status: DiscountStatus): string {
    switch (status) {
      case 'Scheduled':
        return 'zakazan';
      case 'Active':
        return 'aktivan';
      case 'Ended':
        return 'završen';
    }
  }

  // The server sends a day without time, "2026-12-09", so it is shown as written.
  protected date(value: string): string {
    const [year, month, day] = value.split('-');
    return `${day}.${month}.${year}.`;
  }
}
