import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { LocationDto, PlanSuggestionQuery } from '../api/games-api-types';

const BASE_URL = '/api/games/game-plan';
const LOCATION_CHALLENGES_URL = '/api/games/location-challenges';

@Injectable({ providedIn: 'root' })
export class GamePlanning {
  private readonly http = inject(HttpClient);

  // Starts a plan. The server suggests it again from what the explorer asked for.
  async start(plan: PlanSuggestionQuery): Promise<string> {
    return await firstValueFrom(this.http.post<string>(BASE_URL, plan));
  }

  async abandon(): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/active/abandon`, {}));
  }

  // Opens an attempt at a location challenge of the plan, or continues the open one.
  async activateLocationChallenge(id: string, position: LocationDto): Promise<void> {
    await firstValueFrom(
      this.http.post<string>(`${LOCATION_CHALLENGES_URL}/${id}/activate`, position),
    );
  }
}
