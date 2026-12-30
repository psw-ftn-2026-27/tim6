import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';

export interface EmptyStateAction {
  label: string;
  link: string;
}

// An empty list: an icon, one sentence and, when there is one, a link to the page that helps.
@Component({
  imports: [RouterLink],
  selector: 'app-empty-state',
  styleUrl: './empty-state.scss',
  templateUrl: './empty-state.html',
})
export class EmptyState {
  readonly icon = input.required<string>();
  readonly message = input.required<string>();
  readonly action = input<EmptyStateAction | null>(null);
}
