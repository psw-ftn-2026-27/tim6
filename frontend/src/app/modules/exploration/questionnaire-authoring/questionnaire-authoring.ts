import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CreateQuestionnaireDto } from '../api/exploration-api-types';

const BASE_URL = '/api/exploration/questionnaires';

@Injectable({ providedIn: 'root' })
export class QuestionnaireAuthoring {
  private readonly http = inject(HttpClient);

  async create(dto: CreateQuestionnaireDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }

  // Publishes a draft, and publishes a closed questionnaire again.
  async publish(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/publish`, {}));
  }

  async close(id: string): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${BASE_URL}/${id}/close`, {}));
  }

  async delete(id: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${id}`));
  }
}
