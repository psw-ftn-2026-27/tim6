import { Component, input } from '@angular/core';
import { DiscountTiersDto } from '../../api/payment-api-types';

// All tiers of a discount and the percentage for the remaining purchases, shown on the
// discount's card and in its report.
@Component({
  selector: 'app-discount-tiers',
  styleUrl: './discount-tiers.scss',
  templateUrl: './discount-tiers.html',
})
export class DiscountTiers {
  readonly tiers = input.required<DiscountTiersDto>();
}
