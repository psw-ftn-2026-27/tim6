import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

// The backend serves these commands from StoryViewing; the frontend keeps them with the
// screens that run them.
const BASE_URL = '/api/social/stories';

@Injectable({ providedIn: 'root' })
export class TravelCollectionReading {
  private readonly http = inject(HttpClient);

  async recordView(storyId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${storyId}/views`, {}));
  }

  async like(storyId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${storyId}/like`, {}));
  }

  async removeLike(storyId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${storyId}/like`));
  }
}
