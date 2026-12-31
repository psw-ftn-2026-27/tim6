import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TeamOfferDto } from '../../api/games-api-types';

// The section "Your group" under a completed hunt: the members, whether the explorer follows them, who
// chose to stay a team, and what the explorer can do now. The state comes from the server.
@Component({
  imports: [RouterLink],
  selector: 'app-team-offer',
  styleUrl: './team-offer.scss',
  templateUrl: './team-offer.html',
})
export class TeamOffer {
  readonly offer = input.required<TeamOfferDto>();
  // The signed-in explorer, whose row has no follow status and no profile link.
  readonly myId = input.required<string | null>();
  readonly pending = input.required<boolean>();
  // The refusal of the last acceptance, shown only while the explorer can still accept.
  readonly error = input.required<string | null>();
  readonly accept = output();

  protected timeLeft(seconds: number): string {
    return seconds >= 60 ? `${Math.ceil(seconds / 60)} min left` : `${seconds} s left`;
  }
}
