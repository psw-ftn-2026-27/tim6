import { Component, input, output } from '@angular/core';
import { ProductGroupPricesDto } from '../../api/payment-api-types';

@Component({
  selector: 'app-group-price-card',
  styleUrl: './group-price-card.scss',
  templateUrl: './group-price-card.html',
})
export class GroupPriceCard {
  readonly product = input.required<ProductGroupPricesDto>();
  readonly pending = input(false);

  readonly edit = output<void>();
  readonly remove = output<void>();
}
