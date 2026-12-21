import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PartiallySolvedQuizDto } from '../../api/games-api-types';

// The quizzes the explorer submitted and has not solved, each with the XP earned so far and a
// link to try again.
@Component({
  imports: [RouterLink],
  selector: 'app-try-again-quizzes',
  styleUrl: './try-again-quizzes.scss',
  templateUrl: './try-again-quizzes.html',
})
export class TryAgainQuizzes {
  readonly quizzes = input.required<PartiallySolvedQuizDto[]>();
}
