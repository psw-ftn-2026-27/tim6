import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  InvitationResponseDto,
  NotFreeReason,
  TeamInvitationStateDto,
  TeamMemberDto,
} from '../../api/games-api-types';

const REASONS: Record<NotFreeReason, string> = {
  PlayingHunt: 'You are playing a group hunt. Finish it first.',
  WaitingInRoom: 'You are waiting in a waiting room. Leave it first.',
  AcceptedAnotherInvitation: 'You have already accepted another team invitation.',
  SolvedHunt: 'You have already solved this group hunt.',
};

// The section of the team page about inviting the team: the active or the last invitation with every
// member's answer, "Going" and "Can't go" for an invited member who has not answered, and why the
// explorer cannot go or invite now. The state and the reason come from the server. Once the hunt of an
// invitation that set off is deleted, the section says so instead of leading to the game.
@Component({
  imports: [RouterLink],
  selector: 'app-team-invitation',
  styleUrl: './team-invitation.scss',
  templateUrl: './team-invitation.html',
})
export class TeamInvitation {
  readonly state = input.required<TeamInvitationStateDto>();
  readonly members = input.required<TeamMemberDto[]>();
  // The signed-in explorer, whose row is marked "(you)".
  readonly myId = input.required<string | null>();
  readonly pending = input.required<boolean>();
  // The refusal of the last answer, shown only while the explorer can still answer.
  readonly error = input.required<string | null>();
  readonly accept = output();
  readonly decline = output();

  protected readonly invitation = computed(() => this.state().invitation);
  protected readonly isActive = computed(() => this.invitation()?.status === 'Active');
  protected readonly reason = computed(() => {
    const reason = this.state().reasonNotFree;
    return reason === null ? null : REASONS[reason];
  });
  protected readonly myResponse = computed(() => this.responseOf(this.myId()));
  // An invited member answers once, while the invitation is active.
  protected readonly canAnswer = computed(
    () => this.isActive() && (this.invitation()?.isInvited ?? false) && this.myResponse() === null,
  );

  protected answerOf(memberId: string): string {
    const response = this.responseOf(memberId);
    if (response !== null) {
      return response.isGoing ? 'Going' : "Can't go";
    }
    return this.isActive() ? 'Waiting' : 'No answer';
  }

  protected timeLeft(seconds: number): string {
    return seconds >= 60 ? `${Math.ceil(seconds / 60)} min left` : `${seconds} s left`;
  }

  private responseOf(memberId: string | null): InvitationResponseDto | null {
    return this.invitation()?.responses.find((response) => response.touristId === memberId) ?? null;
  }
}
