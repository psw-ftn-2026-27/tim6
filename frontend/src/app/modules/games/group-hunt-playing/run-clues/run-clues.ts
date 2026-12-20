import { Component, input } from '@angular/core';
import { ClueDto } from '../../api/games-api-types';

// The signed-in member's clues for the active station; each is a text or a photo.
@Component({
  selector: 'app-run-clues',
  styleUrl: './run-clues.scss',
  templateUrl: './run-clues.html',
})
export class RunClues {
  readonly clues = input.required<ClueDto[]>();
}
