import { Component, input } from '@angular/core';
import { PublicTourReviewDto } from '../../api/exploration-api-types';

@Component({
  selector: 'app-tour-review-item',
  styleUrl: './tour-review-item.scss',
  templateUrl: './tour-review-item.html',
})
export class TourReviewItem {
  readonly review = input.required<PublicTourReviewDto>();

  protected formatDate(value: string): string {
    return new Date(value).toLocaleDateString('en-GB');
  }
}
