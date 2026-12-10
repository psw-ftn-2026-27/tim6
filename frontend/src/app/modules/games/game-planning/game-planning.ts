import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { PlanSuggestionQuery } from '../api/games-api-types';

const BASE_URL = '/api/games/game-plan';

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
}
