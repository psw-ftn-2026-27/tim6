import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { InviteFriendsDto } from '../api/social-api-types';

const BASE_URL = '/api/social/trips';

@Injectable({ providedIn: 'root' })
export class TripReading {
  private readonly http = inject(HttpClient);

  async invite(tripId: string, dto: InviteFriendsDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tripId}/invitations`, dto));
  }

  async leave(tripId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${tripId}/membership`));
  }
}
