import { Component, input } from '@angular/core';
import { SpotSuggestionDetailDto } from '../../api/games-api-types';
import { SuggestionMeta } from '../suggestion-meta/suggestion-meta';

// What the explorer suggested: the state, the description, the photos and the clues, and the
// reason of a rejected suggestion.
@Component({
  host: { class: 'stack' },
  imports: [SuggestionMeta],
  selector: 'app-suggestion-content',
  styleUrl: './suggestion-content.scss',
  templateUrl: './suggestion-content.html',
})
export class SuggestionContent {
  readonly suggestion = input.required<SpotSuggestionDetailDto>();
}
