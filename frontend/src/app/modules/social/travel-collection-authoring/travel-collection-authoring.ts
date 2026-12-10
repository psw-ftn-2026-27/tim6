import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { EditCollectionDto, PublishCollectionDto } from '../api/social-api-types';

const BASE_URL = '/api/social/collections';

@Injectable({ providedIn: 'root' })
export class TravelCollectionAuthoring {
  private readonly http = inject(HttpClient);

  // Returns the id of the new collection.
  async publish(dto: PublishCollectionDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  async edit(id: string, dto: EditCollectionDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${id}`, dto));
  }

  async unpublish(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/unpublish`, {}));
  }

  async republish(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/republish`, {}));
  }
}
