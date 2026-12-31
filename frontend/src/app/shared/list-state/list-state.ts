import { Component, input, output } from '@angular/core';

// Stands in place of a list the page cannot show yet: the error when there is one, otherwise
// the loading text.
@Component({
  selector: 'app-list-state',
  styleUrl: './list-state.scss',
  templateUrl: './list-state.html',
})
export class ListState {
  readonly error = input<string | null>(null);

  readonly tryAgain = output<void>();
}
