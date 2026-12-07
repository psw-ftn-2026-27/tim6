import { Component, computed, input } from '@angular/core';
import { RatingCountDto, TourReviewSummaryDto } from '../../api/exploration-api-types';

@Component({
  selector: 'app-tour-review-summary',
  styleUrl: './tour-review-summary.scss',
  templateUrl: './tour-review-summary.html',
})
export class TourReviewSummary {
  readonly summary = input.required<TourReviewSummaryDto>();

  // The server sends ratings 1 to 5; the summary shows them from 5 down to 1.
  protected readonly rows = computed<RatingCountDto[]>(() =>
    [...this.summary().distribution].reverse(),
  );

  // The bar's width is the share of all reviews that gave this rating.
  protected barWidth(count: number): number {
    const total = this.summary().totalCount;
    return total === 0 ? 0 : (count / total) * 100;
  }
}
