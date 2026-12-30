import { Component, computed, input, output } from '@angular/core';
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
  // True while the challenges are read again for a new position; the distance is then an old one.
  readonly refreshing = input(false);
  readonly activating = input(false);
  readonly activateError = input<string | null>(null);
  // Whether the short explanation of the challenge's kind is open; the page closes it on a new pin.
  readonly infoOpen = input(false);

  // The id of the social challenge to activate.
  readonly activate = output<string>();
  readonly toggleInfo = output<void>();
  readonly closeInfo = output<void>();

  // The distance as shown; rounded up, so that 50.3 m does not read as "50 m" from a radius of 50 m.
  protected readonly shownDistance = computed(() => {
    const distance = this.challenge().distanceInMeters;
    return distance === null ? null : Math.ceil(distance);
  });

  // Why "Activate" is off; null when it is on, for a solved challenge (the section already says
  // so) and until the new distance is known.
  protected readonly blockedReason = computed(() => {
    const challenge = this.challenge();
    if (this.refreshing() || challenge.canActivate || challenge.isSolved) {
      return null;
    }

    const distance = challenge.distanceInMeters;
    const radius = challenge.activationRadiusInMeters;
    if (distance === null) {
      return 'Click the map to set your position first.';
    }
    if (distance > radius) {
      return `Get within ${radius} m to activate. You are ${this.shownDistance()} m away.`;
    }
    // Close enough and not solved, so only a social challenge outside its time of day is left.
    return 'This challenge is not open at this time of day.';
  });
}
