import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SaveQuestionnaireAnswerDto } from '../api/exploration-api-types';

const BASE_URL = '/api/exploration/questionnaires';

@Injectable({ providedIn: 'root' })
export class QuestionnaireResponding {
  private readonly http = inject(HttpClient);

  async submit(questionnaireId: string, dto: SaveQuestionnaireAnswerDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(`${BASE_URL}/${questionnaireId}/answer`, dto));
  }

  async update(questionnaireId: string, dto: SaveQuestionnaireAnswerDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${BASE_URL}/${questionnaireId}/answer`, dto));
  }

  async delete(questionnaireId: string): Promise<void> {
    await firstValueFrom(this.http.delete<void>(`${BASE_URL}/${questionnaireId}/answer`));
  }
}
