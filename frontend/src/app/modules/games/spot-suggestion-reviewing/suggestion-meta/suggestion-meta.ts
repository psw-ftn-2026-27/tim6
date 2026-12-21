import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { SpotCategory, SpotSuggestionStatus } from '../../api/games-api-types';

// The category, the submission date and the state of a suggestion, shown the same way in a row
// of the list and on the detail page.
@Component({
  imports: [DatePipe],
  selector: 'app-suggestion-meta',
  styleUrl: './suggestion-meta.scss',
  templateUrl: './suggestion-meta.html',
})
export class SuggestionMeta {
  readonly category = input.required<SpotCategory>();
  readonly submittedAt = input.required<string>();
  readonly status = input.required<SpotSuggestionStatus>();
}
