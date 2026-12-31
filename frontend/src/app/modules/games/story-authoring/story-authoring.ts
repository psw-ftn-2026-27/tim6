import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  EpisodeContentDto,
  EpisodeMoveDirection,
  MoveEpisodeDto,
  StoryDetailsDto,
} from '../api/games-api-types';

const BASE_URL = '/api/games/stories';

// The commands of the story pages. On the server they belong to three groups: the story as a
// whole, its episodes and its status.
@Injectable({ providedIn: 'root' })
export class StoryAuthoring {
  private readonly http = inject(HttpClient);

  // Returns the id of the new draft.
  async create(dto: StoryDetailsDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async editDetails(id: string, dto: StoryDetailsDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async delete(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }

  // The new episode is added after the last one. Returns its id.
  async addEpisode(id: string, dto: EpisodeContentDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${id}/episodes`, dto));
  }

  async editEpisode(id: string, episodeId: string, dto: EpisodeContentDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}/episodes/${episodeId}`, dto));
  }

  async removeEpisode(id: string, episodeId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}/episodes/${episodeId}`));
  }

  // Swaps the episode's number with the episode above or below it.
  async moveEpisode(id: string, episodeId: string, direction: EpisodeMoveDirection): Promise<void> {
    const dto: MoveEpisodeDto = { direction };
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/episodes/${episodeId}/move`, dto));
  }

  // Publishes a draft or republishes a retired story; the server checks that it is complete.
  async publish(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/publish`, null));
  }

  async retire(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/retire`, null));
  }

  async archive(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/archive`, null));
  }
}
