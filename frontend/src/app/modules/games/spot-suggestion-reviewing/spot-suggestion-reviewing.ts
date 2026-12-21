import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { RejectSpotSuggestionDto } from '../api/games-api-types';

const BASE_URL = '/api/games/spot-suggestions';

@Injectable({ providedIn: 'root' })
export class SpotSuggestionReviewing {
  private readonly http = inject(HttpClient);

  // Approves a pending suggestion; the server adds the spot to the bank and awards the author.
  async approve(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/approve`, null));
  }

  // Rejects a pending suggestion; the server requires a reason that is not empty.
  async reject(id: string, dto: RejectSpotSuggestionDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/reject`, dto));
  }
}
