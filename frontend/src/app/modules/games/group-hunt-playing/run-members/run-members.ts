import { Component, input } from '@angular/core';
import { RunMemberDto } from '../../api/games-api-types';

// The members of the group: how many clues each has (not their content) and who waits at the
// active station, with the time the server says is left.
@Component({
  selector: 'app-run-members',
  styleUrl: './run-members.scss',
  templateUrl: './run-members.html',
})
export class RunMembers {
  readonly members = input.required<RunMemberDto[]>();
  // The signed-in member, whose row says when nobody arrived in time.
  readonly myId = input.required<string | null>();
  // True when the signed-in member arrived at the active station and their arrival expired.
  readonly myArrivalExpired = input.required<boolean>();

  protected timeLeft(seconds: number): string {
    return seconds >= 60 ? `${Math.ceil(seconds / 60)} min left` : `${seconds} s left`;
  }
}
