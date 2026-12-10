import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { EditSpotDto, SuggestSpotDto } from '../api/games-api-types';

const BASE_URL = '/api/games/spot-suggestions';

@Injectable({ providedIn: 'root' })
export class SpotSuggesting {
  private readonly http = inject(HttpClient);

  // The server checks the level, the distance, the pending limit and duplicates. Returns the
  // id of the new suggestion.
  async suggest(dto: SuggestSpotDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  // Changes everything but the location of a pending suggestion of the signed-in explorer.
  async edit(id: string, dto: EditSpotDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  // Deletes a pending suggestion of the signed-in explorer.
  async withdraw(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }
}
