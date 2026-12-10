import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { PublishStoryDto } from '../api/social-api-types';

const BASE_URL = '/api/social/stories';

@Injectable({ providedIn: 'root' })
export class StoryAuthoring {
  private readonly http = inject(HttpClient);

  // Returns the id of the new story.
  async publish(dto: PublishStoryDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async markAsHighlight(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/highlight`, {}));
  }

  async removeHighlight(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}/highlight`));
  }

  async delete(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }
}
