import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SetGroupPriceScaleDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/products';

@Injectable({ providedIn: 'root' })
export class GroupPriceAuthoring {
  private readonly http = inject(HttpClient);

  // Sets the first scale of a product or replaces the one it already has.
  async setScale(productId: string, dto: SetGroupPriceScaleDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${productId}/group-price-scale`, dto));
  }

  async removeScale(productId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${productId}/group-price-scale`));
  }
}
