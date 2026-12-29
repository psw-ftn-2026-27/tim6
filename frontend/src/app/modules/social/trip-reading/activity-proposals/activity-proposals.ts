import { Component, input, output } from '@angular/core';
import { ActivityProposalDto } from '../../api/social-api-types';

// The server's message for the last refused vote, shown next to the proposal it is about.
export interface ProposalVoteError {
  proposalId: string;
  message: string;
}

@Component({
  selector: 'app-activity-proposals',
  styleUrl: './activity-proposals.scss',
  templateUrl: './activity-proposals.html',
})
export class ActivityProposals {
  // Shown in the order the server returns them: most votes first (P5).
  readonly proposals = input.required<ActivityProposalDto[]>();
  readonly loading = input(false);
  readonly failed = input(false);
  // False once the trip has ended: the proposals are shown without the vote buttons.
  readonly canVote = input.required<boolean>();
  readonly pending = input(false);
  readonly voteError = input<ProposalVoteError | null>(null);

  readonly vote = output<string>();
  readonly withdrawVote = output<string>();
}
