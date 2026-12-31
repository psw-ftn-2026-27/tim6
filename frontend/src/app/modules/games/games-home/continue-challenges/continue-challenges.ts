import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AvailableLocationChallengeDto, AvailableStoryDto } from '../../api/games-api-types';

// The location challenges the explorer started and has not solved, each with how many places
// they found and a link back to it, and the stories they started and have not finished.
@Component({
  imports: [RouterLink],
  selector: 'app-continue-challenges',
  styleUrl: './continue-challenges.scss',
  templateUrl: './continue-challenges.html',
})
export class ContinueChallenges {
  readonly challenges = input.required<AvailableLocationChallengeDto[]>();
  readonly stories = input.required<AvailableStoryDto[]>();
}
