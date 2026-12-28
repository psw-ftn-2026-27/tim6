import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CreateTripDto, UpdateTripDto } from '../api/social-api-types';

const BASE_URL = '/api/social/trips';

@Injectable({ providedIn: 'root' })
export class TripAuthoring {
  private readonly http = inject(HttpClient);

  async create(dto: CreateTripDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async update(id: string, dto: UpdateTripDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async delete(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }
}
