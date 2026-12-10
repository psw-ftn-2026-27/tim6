import { DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { SpotSuggestionDto } from '../../api/games-api-types';

// One of the explorer's spot suggestions: its state, the reason of a rejected one, and the
// "Edit" and "Withdraw" buttons of a pending one, which only report the click.
@Component({
  imports: [DatePipe],
  selector: 'app-spot-suggestion-card',
  styleUrl: './spot-suggestion-card.scss',
  templateUrl: './spot-suggestion-card.html',
})
export class SpotSuggestionCard {
  readonly suggestion = input.required<SpotSuggestionDto>();
  readonly disabled = input(false);

  readonly edit = output<SpotSuggestionDto>();
  readonly withdraw = output<string>();
}
