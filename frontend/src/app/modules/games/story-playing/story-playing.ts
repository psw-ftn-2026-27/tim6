import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SolveEpisodeDto } from '../api/games-api-types';

const BASE_URL = '/api/games/stories';

@Injectable({ providedIn: 'root' })
export class StoryPlaying {
  private readonly http = inject(HttpClient);

  // Starts the story with its first episode unlocked. Returns the id of the play.
  async start(storyId: string): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${storyId}/start`, null));
  }

  // Spends the episode's price and unlocks it.
  async unlockEpisode(storyId: string, episodeId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${BASE_URL}/${storyId}/episodes/${episodeId}/unlock`, null),
    );
  }

  // The server refuses a wrong answer and an answer sent from too far away.
  async solveEpisode(storyId: string, episodeId: string, dto: SolveEpisodeDto): Promise<void> {
    await firstValueFrom(
      this.http.post<void>(`${BASE_URL}/${storyId}/episodes/${episodeId}/solve`, dto),
    );
  }
}
