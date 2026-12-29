import { DecimalPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { AudienceOverviewDto } from '../../api/social-api-types';

@Component({
  imports: [DecimalPipe],
  selector: 'app-audience-summary',
  styleUrl: './audience-summary.scss',
  templateUrl: './audience-summary.html',
})
export class AudienceSummary {
  readonly overview = input.required<AudienceOverviewDto>();
}
