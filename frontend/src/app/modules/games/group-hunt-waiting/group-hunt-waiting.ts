import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { LocationDto } from '../api/games-api-types';

const BASE_URL = '/api/games/group-hunts';

// The commands of the group hunt waiting room page.
@Injectable({ providedIn: 'root' })
export class GroupHuntWaiting {
  private readonly http = inject(HttpClient);

  // Tells the server the explorer is still here; the page reads the waiting room again afterwards.
  async signal(id: string, position: LocationDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/waiting-room/signal`, position));
  }

  async leave(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/waiting-room/leave`, null));
  }
}
