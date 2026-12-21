import { Component, input, output } from '@angular/core';
import { PlanSuggestionDto } from '../../api/games-api-types';

// The suggested challenges in the order they are played, and how long the plan takes.
@Component({
  selector: 'app-plan-suggestion',
  styleUrl: './plan-suggestion.scss',
  templateUrl: './plan-suggestion.html',
})
export class PlanSuggestion {
  readonly suggestion = input.required<PlanSuggestionDto>();
  readonly availableMinutes = input.required<number | null>();

  readonly removeChallenge = output<string>();
}
