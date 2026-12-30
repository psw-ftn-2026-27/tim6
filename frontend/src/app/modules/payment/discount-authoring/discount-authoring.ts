import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SaveDiscountDto, SaveTieredDiscountDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/discounts';

@Injectable({ providedIn: 'root' })
export class DiscountAuthoring {
  private readonly http = inject(HttpClient);

  async create(dto: SaveDiscountDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async createTiered(dto: SaveTieredDiscountDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/tiered`, dto));
  }

  async change(discountId: string, dto: SaveDiscountDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${discountId}`, dto));
  }

  async changeTiered(discountId: string, dto: SaveTieredDiscountDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${discountId}/tiered`, dto));
  }

  async delete(discountId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${discountId}`));
  }

  async endEarly(discountId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${discountId}/end-early`, null));
  }
}
