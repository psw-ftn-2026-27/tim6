import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SetNotificationPreferenceDto } from '../../api/notification-api-types';

const PREFERENCES_URL = '/api/shared/notifications/preferences';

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

  setTypeEnabled(type: string, enabled: boolean): Promise<void> {
    const dto: SetNotificationPreferenceDto = { enabled };
    return firstValueFrom(this.http.put<void>(`${PREFERENCES_URL}/${encodeURIComponent(type)}`, dto));
  }

  disableAll(): Promise<void> {
    return firstValueFrom(this.http.put<void>(`${PREFERENCES_URL}/disable-all`, null));
  }
}
