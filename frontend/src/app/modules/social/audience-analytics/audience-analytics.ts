import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { AnnounceTourDto } from '../api/social-api-types';

const BASE_URL = '/api/social/audiences/announcements';

@Injectable({ providedIn: 'root' })
export class AudienceAnalytics {
  private readonly http = inject(HttpClient);

  // Returns the number of members who received the announcement.
  async announce(announcement: AnnounceTourDto): Promise<number> {
    return await firstValueFrom(this.http.post<number>(BASE_URL, announcement));
  }
}
