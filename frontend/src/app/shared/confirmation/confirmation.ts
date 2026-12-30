import { Component, input, output } from '@angular/core';

// The question before an action, shown in place of the element's buttons. It sends nothing: the
// page runs the command on `confirmed` and closes the confirmation, see the README.
@Component({
  selector: 'app-confirmation',
  styleUrl: './confirmation.scss',
  templateUrl: './confirmation.html',
})
export class Confirmation {
  readonly question = input.required<string>();
  readonly consequence = input.required<string>();
  readonly confirmLabel = input.required<string>();
  readonly pendingLabel = input.required<string>();
  readonly irreversible = input(true);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly cancelled = output<void>();
  readonly confirmed = output<void>();
}
