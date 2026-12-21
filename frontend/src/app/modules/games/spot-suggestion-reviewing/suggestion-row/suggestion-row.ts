import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SpotSuggestionSummaryDto } from '../../api/games-api-types';
import { SuggestionMeta } from '../suggestion-meta/suggestion-meta';

// One suggestion in the list: the whole row is a link to its detail page.
@Component({
  imports: [RouterLink, SuggestionMeta],
  selector: 'app-suggestion-row',
  styleUrl: './suggestion-row.scss',
  templateUrl: './suggestion-row.html',
})
export class SuggestionRow {
  readonly suggestion = input.required<SpotSuggestionSummaryDto>();
}
