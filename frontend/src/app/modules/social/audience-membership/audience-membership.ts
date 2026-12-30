import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/social/audiences';

@Injectable({ providedIn: 'root' })
export class AudienceMembership {
  private readonly http = inject(HttpClient);

  async join(authorId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${authorId}/join`, {}));
  }

  async decline(authorId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${authorId}/decline`, {}));
  }

  async leave(authorId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${authorId}/leave`, {}));
  }
}
