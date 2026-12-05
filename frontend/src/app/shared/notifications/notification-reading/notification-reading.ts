import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class NotificationReading {
  private readonly http = inject(HttpClient);

  markAsRead(id: string): Promise<void> {
    return firstValueFrom(this.http.put<void>(`/api/shared/notifications/${id}/read`, null));
  }

  markAllAsRead(): Promise<void> {
    return firstValueFrom(this.http.put<void>('/api/shared/notifications/read-all', null));
  }

  delete(id: string): Promise<void> {
    return firstValueFrom(this.http.delete<void>(`/api/shared/notifications/${id}`));
  }
}
