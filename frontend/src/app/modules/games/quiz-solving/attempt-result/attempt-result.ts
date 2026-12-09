import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { QuizAttemptResultDto } from '../../api/games-api-types';
import { XpAwardLine } from '../../games-home/xp-award-line/xp-award-line';

// The result of a finished attempt. A quiz that is not solved offers a new attempt.
@Component({
  imports: [RouterLink, XpAwardLine],
  selector: 'app-attempt-result',
  styleUrl: './attempt-result.scss',
  templateUrl: './attempt-result.html',
})
export class AttemptResult {
  readonly result = input.required<QuizAttemptResultDto>();

  readonly tryAgain = output<void>();
}
