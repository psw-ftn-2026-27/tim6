import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AvailableLocationChallengeDto } from '../../api/games-api-types';

// The completion condition, built from the number of hidden points. The solving page uses it too.
export function findCondition(hiddenPointCount: number): string {
  return hiddenPointCount === 1
    ? 'Find the place from the photo'
    : `Find all ${hiddenPointCount} places from the photos`;
}

@Component({
  imports: [RouterLink],
  selector: 'app-available-challenge-card',
  styleUrl: './available-challenge-card.scss',
  templateUrl: './available-challenge-card.html',
})
export class AvailableChallengeCard {
  readonly challenge = input.required<AvailableLocationChallengeDto>();
  // The explorer has a saved position, so the page can send it to the server.
  readonly canActivate = input(false);
  readonly pending = input(false);
  // The server's message when it rejected the activation of this challenge.
  readonly error = input<string | null>(null);

  readonly activate = output<void>();

  protected readonly findCondition = findCondition;
}
