import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { RecordLocationSearchDto, SaveTourReviewDto } from '../api/exploration-api-types';

const REVIEWS_URL = '/api/exploration/tour-reviews/mine';
const LOCATION_SEARCHES_URL = '/api/exploration/tours/location-searches';

@Injectable({ providedIn: 'root' })
export class TourBrowsing {
  private readonly http = inject(HttpClient);

  async writeReview(tourId: string, dto: SaveTourReviewDto): Promise<void> {
    await firstValueFrom(this.http.post<void>(`${REVIEWS_URL}/${tourId}`, dto));
  }

  async editReview(tourId: string, dto: SaveTourReviewDto): Promise<void> {
    await firstValueFrom(this.http.put<void>(`${REVIEWS_URL}/${tourId}`, dto));
  }

  // Returns the id of the recorded search.
  async recordSearch(dto: RecordLocationSearchDto): Promise<string> {
    return await firstValueFrom(this.http.post<string>(LOCATION_SEARCHES_URL, dto));
  }
}
