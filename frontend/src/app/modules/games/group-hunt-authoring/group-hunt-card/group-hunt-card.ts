import { DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GroupHuntSummaryDto } from '../../api/games-api-types';

// An action on a hunt that asks for confirmation first. "republish" and "publish" call the same
// server command; they differ only in the button and the question.
export type GroupHuntAction = 'publish' | 'republish' | 'retire' | 'archive' | 'delete';

// One hunt in the administrator's list, with the actions its status allows.
@Component({
  imports: [DatePipe, RouterLink],
  selector: 'app-group-hunt-card',
  styleUrl: './group-hunt-card.scss',
  templateUrl: './group-hunt-card.html',
})
export class GroupHuntCard {
  readonly hunt = input.required<GroupHuntSummaryDto>();
  readonly confirming = input<GroupHuntAction | null>(null);
  readonly pending = input(false);
  // The server's refusal of the last action clicked on this card.
  readonly error = input<string | null>(null);

  readonly startAction = output<GroupHuntAction>();
  readonly confirmAction = output<GroupHuntAction>();
  readonly cancelAction = output<void>();

  protected confirm(): void {
    const action = this.confirming();
    if (action !== null) {
      this.confirmAction.emit(action);
    }
  }
}
