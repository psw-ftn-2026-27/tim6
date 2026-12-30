import { Component, input } from '@angular/core';
import { DemandSummaryDto, PriceRangeDto } from '../../api/exploration-api-types';

// The summary of the searches in an area or a zone: their count, the average result count and
// up to three most common difficulties, tags and price ranges.
@Component({
  selector: 'app-demand-summary',
  styleUrl: './demand-summary.scss',
  templateUrl: './demand-summary.html',
})
export class DemandSummary {
  readonly summary = input.required<DemandSummaryDto>();
  // Shown instead of the average when there are no searches.
  readonly emptyMessage = input.required<string>();

  // A range has at least one limit; a missing one means "no limit".
  protected priceRangeText(range: PriceRangeDto): string {
    if (range.minimum !== null && range.maximum !== null) {
      return `${range.minimum}–${range.maximum} EC`;
    }
    if (range.minimum !== null) {
      return `from ${range.minimum} EC`;
    }
    return `up to ${range.maximum} EC`;
  }
}
