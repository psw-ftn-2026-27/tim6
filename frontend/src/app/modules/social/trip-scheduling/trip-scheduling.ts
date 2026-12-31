import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { MoveActivityDto, ScheduleActivityDto } from '../api/social-api-types';

const BASE_URL = '/api/social/trips';

@Injectable({ providedIn: 'root' })
export class TripScheduling {
  private readonly http = inject(HttpClient);

  async schedule(tripId: string, dto: ScheduleActivityDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${tripId}/schedule/activities`, dto));
  }

  async move(tripId: string, proposalId: string, dto: MoveActivityDto): Promise<void> {
    await firstValueFrom(
      this.http.put<void>(`${BASE_URL}/${tripId}/schedule/activities/${proposalId}`, dto),
    );
  }

  async remove(tripId: string, proposalId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<void>(`${BASE_URL}/${tripId}/schedule/activities/${proposalId}`),
    );
  }
}
