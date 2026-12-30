import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AddParticipantDto, ContributeDto, OpenGroupPurchaseDto } from '../api/payment-api-types';

const BASE_URL = '/api/payment/group-purchases';

@Injectable({ providedIn: 'root' })
export class GroupPurchasing {
  private readonly http = inject(HttpClient);

  // Returns the id of the new group purchase.
  async open(dto: OpenGroupPurchaseDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async addParticipant(id: string, dto: AddParticipantDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/participants`, dto));
  }

  // Saves the first share of the current user or changes the existing one; nothing is charged.
  async contribute(id: string, dto: ContributeDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}/shares/mine`, dto));
  }

  async complete(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/complete`, null));
  }
}
