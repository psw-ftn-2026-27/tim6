import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

const BASE_URL = '/api/social/follows';
const RECOMMENDATIONS_URL = '/api/social/companion-recommendations';

@Injectable({ providedIn: 'root' })
export class Following {
  private readonly http = inject(HttpClient);

  async sendFollowRequest(recipientId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/users/${recipientId}/requests`, {}));
  }

  async cancelRequest(requestId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/requests/${requestId}`));
  }

  async unfollow(userId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/following/${userId}`));
  }

  async acceptRequest(requestId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/requests/${requestId}/accept`, {}));
  }

  async rejectRequest(requestId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/requests/${requestId}/reject`, {}));
  }

  async removeFollower(followerId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/followers/${followerId}`));
  }

  async dismissRecommendation(dismissedUserId: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${RECOMMENDATIONS_URL}/${dismissedUserId}/dismiss`, {}));
  }
}
