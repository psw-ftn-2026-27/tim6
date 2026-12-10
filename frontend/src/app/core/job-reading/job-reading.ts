import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class JobReading {
  private readonly http = inject(HttpClient);

  retry(id: string): Promise<void> {
    return firstValueFrom(this.http.post<void>(`/api/shared/jobs/${id}/retry`, null));
  }
}
