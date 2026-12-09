import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ChallengeOnMapDto } from '../../api/games-api-types';

// The challenge selected on the map, shown below it. A quiz is activated by opening its
// solving page; a social challenge is activated by the page, which shows a refusal here.
@Component({
  imports: [RouterLink],
  selector: 'app-challenge-details',
  styleUrl: './challenge-details.scss',
  templateUrl: './challenge-details.html',
})
export class ChallengeDetails {
  readonly challenge = input.required<ChallengeOnMapDto>();
  readonly activating = input(false);
  readonly activateError = input<string | null>(null);
  // Whether the short explanation of the challenge's kind is open; the page closes it on a new pin.
  readonly infoOpen = input(false);

  // The id of the social challenge to activate.
  readonly activate = output<string>();
  readonly toggleInfo = output<void>();
  readonly closeInfo = output<void>();
}
