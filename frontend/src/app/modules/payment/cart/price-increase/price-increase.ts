import { Component, input, output } from '@angular/core';

export interface RaisedItem {
  entityId: string;
  name: string;
  oldPrice: number;
  newPrice: number;
  remainingSeats: number | null;
}

@Component({
  selector: 'app-price-increase',
  styleUrl: './price-increase.scss',
  templateUrl: './price-increase.html',
})
export class PriceIncrease {
  readonly items = input.required<RaisedItem[]>();
  readonly walletCharge = input.required<number>();
  readonly pending = input(false);
  readonly confirmed = output<void>();
  readonly cancelled = output<void>();
}
