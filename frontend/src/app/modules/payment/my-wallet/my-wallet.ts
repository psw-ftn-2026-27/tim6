import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { TopUpDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/wallets/mine';

@Injectable({ providedIn: 'root' })
export class MyWallet {
  private readonly http = inject(HttpClient);

  // Creates the wallet when the user has none; otherwise changes nothing.
  async open(): Promise<void> {
    await firstValueFrom(this.http.post<void>(BASE_URL, null));
  }

  async topUp(dto: TopUpDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/top-ups`, dto));
  }
}
