import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { PublishExperienceDto } from '../api/social-api-types';

const BASE_URL = '/api/social/experiences';

@Injectable({ providedIn: 'root' })
export class ExperienceAuthoring {
  private readonly http = inject(HttpClient);

  // Returns the id of the new experience.
  async publish(dto: PublishExperienceDto): Promise<string> {
    return firstValueFrom(this.http.post<string>(BASE_URL, dto));
  }
}
