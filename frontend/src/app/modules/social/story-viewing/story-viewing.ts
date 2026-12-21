import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/social/stories';

@Injectable({ providedIn: 'root' })
export class StoryViewing {
  private readonly http = inject(HttpClient);

  async recordView(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/views`, {}));
  }

  async like(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/like`, {}));
  }

  async removeLike(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}/like`));
  }
}
