import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { InviteFriendsDto, ProposeLocationDto, ProposeTourDto } from '../api/social-api-types';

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

  async proposeTour(tripId: string, dto: ProposeTourDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${tripId}/proposals/tour`, dto));
  }

  async proposeLocation(tripId: string, dto: ProposeLocationDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${tripId}/proposals/location`, dto));
  }

  async vote(tripId: string, proposalId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${BASE_URL}/${tripId}/proposals/${proposalId}/vote`, {}),
    );
  }

  async withdrawVote(tripId: string, proposalId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`${BASE_URL}/${tripId}/proposals/${proposalId}/vote`),
    );
  }
}
