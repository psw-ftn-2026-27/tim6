import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { LocationDto } from '../api/games-api-types';

const BASE_URL = '/api/games/group-hunt-runs';

// The commands of the group hunt run page.
@Injectable({ providedIn: 'root' })
export class GroupHuntPlaying {
  private readonly http = inject(HttpClient);

  // "I'm here"; the page reads the run again afterwards to see what the arrival caused.
  async checkIn(runId: string, position: LocationDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${runId}/check-in`, position));
  }
}
