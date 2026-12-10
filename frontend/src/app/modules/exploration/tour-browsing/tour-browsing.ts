import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SaveTourReviewDto } from '../api/exploration-api-types';

const REVIEWS_URL = '/api/exploration/tour-reviews/mine';

@Injectable({ providedIn: 'root' })
export class TourBrowsing {
  private readonly http = inject(HttpClient);

  async writeReview(tourId: string, dto: SaveTourReviewDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${REVIEWS_URL}/${tourId}`, dto));
  }

  async editReview(tourId: string, dto: SaveTourReviewDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${REVIEWS_URL}/${tourId}`, dto));
  }
}
