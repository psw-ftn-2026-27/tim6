import { DatePipe } from '@angular/common';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { FormField, form, maxLength, pattern, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { Confirmation } from '../../../../shared/confirmation/confirmation';
import { serverMessage } from '../../../../shared/util/server-message';
import { InvitableHuntDto, TeamDto, TeamInvitationStateDto } from '../../api/games-api-types';
import { TeamInvitation } from '../team-invitation/team-invitation';
import { TeamManaging } from '../team-managing';

const NAME_MESSAGE = 'Name is required.';

// One team: its name and members, with whether the explorer follows each of them and a link to their
// profile (P7). A member renames the team in a form on this page and leaves it after confirming. While
// the team has no active invitation, a member who is free to go invites it to a group hunt; an invited
// member answers the active invitation, and every ten seconds the page reads it again until it sets off
// or ends.
@Component({
  imports: [Confirmation, DatePipe, FormField, RouterLink, TeamInvitation],
  selector: 'app-team-detail',
  styleUrl: './team-detail.scss',
  templateUrl: './team-detail.html',
})
export class TeamDetail {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  private readonly teamManaging = inject(TeamManaging);

  // The team id from the route /games/teams/:teamId.
  readonly teamId = input.required<string>();

  protected readonly teamResource = httpResource<TeamDto>(() => `/api/games/teams/${this.teamId()}`);
  protected readonly team = computed(() =>
    this.teamResource.hasValue() ? this.teamResource.value() : null,
  );
  // A deleted team, or one the explorer is not in, is reported as missing.
  protected readonly notFound = computed(() => {
    const error = this.teamResource.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });
  protected readonly loadError = computed(() =>
    this.teamResource.error() && !this.notFound()
      ? serverMessage(this.teamResource.error(), 'Could not load the team.')
      : null,
  );

  protected readonly myId = computed(() => this.auth.user()?.id ?? null);

  protected readonly invitationResource = httpResource<TeamInvitationStateDto>(
    () => `/api/games/teams/${this.teamId()}/invitation`,
  );
  protected readonly invitationState = computed(() =>
    this.invitationResource.hasValue() ? this.invitationResource.value() : null,
  );
  protected readonly huntsResource = httpResource<InvitableHuntDto[]>(
    () => `/api/games/teams/${this.teamId()}/invitable-hunts`,
  );
  protected readonly hunts = computed(() =>
    this.huntsResource.hasValue() ? this.huntsResource.value() : [],
  );
  // The form is shown while the team has no active invitation and the explorer is free to go; the
  // server decides both.
  protected readonly canInvite = computed(() => {
    const state = this.invitationState();
    return state !== null && state.invitation?.status !== 'Active' && state.reasonNotFree === null;
  });
  protected readonly inviting = signal(false);
  protected readonly inviteError = signal<string | null>(null);
  protected readonly answerError = signal<string | null>(null);

  protected readonly inviteForm = form(signal({ huntId: '' }), (path) => {
    required(path.huntId, { message: 'Choose a group hunt.' });
  });

  private intervalId: number | null = null;

  constructor() {
    this.startChecking();
    // Leaving the page stops the check.
    inject(DestroyRef).onDestroy(() => this.stopChecking());
  }

  // At most one of the two is open: the rename form or the leave confirmation.
  protected readonly renaming = signal(false);
  protected readonly leaving = signal(false);
  protected readonly pending = signal(false);
  protected readonly renameError = signal<string | null>(null);
  protected readonly leaveError = signal<string | null>(null);

  // P5: required, not only spaces, at most 50 characters.
  protected readonly nameForm = form(signal({ name: '' }), (path) => {
    required(path.name, { message: NAME_MESSAGE });
    pattern(path.name, /\S/, { message: NAME_MESSAGE });
    maxLength(path.name, 50, { message: 'Name can have at most 50 characters.' });
  });

  protected openRename(team: TeamDto): void {
    this.closeAll();
    this.nameForm().reset({ name: team.name });
    this.renaming.set(true);
  }

  protected askToLeave(): void {
    this.closeAll();
    this.leaving.set(true);
  }

  protected closeAll(): void {
    this.renaming.set(false);
    this.leaving.set(false);
    this.renameError.set(null);
    this.leaveError.set(null);
  }

  protected async rename(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.nameForm().valid() || this.pending()) {
      return;
    }

    this.pending.set(true);
    this.renameError.set(null);
    try {
      await this.teamManaging.rename(this.teamId(), { name: this.nameForm().value().name });
      this.renaming.set(false);
      this.teamResource.reload();
    } catch (failure) {
      this.renameError.set(serverMessage(failure, 'The name was not saved.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async leave(): Promise<void> {
    this.pending.set(true);
    this.leaveError.set(null);
    try {
      await this.teamManaging.leave(this.teamId());
      await this.router.navigate(['/games/teams']);
    } catch (failure) {
      this.leaveError.set(serverMessage(failure, 'You did not leave the team.'));
    } finally {
      this.pending.set(false);
    }
  }

  // "Invite the team"; afterwards the page reads the invitation again and checks it until it sets off
  // or ends.
  protected async invite(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.inviteForm().valid() || this.inviting()) {
      return;
    }

    this.inviting.set(true);
    this.inviteError.set(null);
    try {
      await this.teamManaging.invite(this.teamId(), { huntId: this.inviteForm().value().huntId });
      this.inviteForm().reset({ huntId: '' });
      this.startChecking();
    } catch (failure) {
      this.inviteError.set(this.commandMessage(failure));
    } finally {
      this.invitationResource.reload();
      this.inviting.set(false);
    }
  }

  protected async answer(going: boolean): Promise<void> {
    const invitation = this.invitationState()?.invitation;
    if (!invitation || this.inviting()) {
      return;
    }

    this.inviting.set(true);
    this.answerError.set(null);
    try {
      if (going) {
        await this.teamManaging.acceptInvitation(invitation.id);
      } else {
        await this.teamManaging.declineInvitation(invitation.id);
      }
    } catch (failure) {
      this.answerError.set(this.commandMessage(failure));
    } finally {
      this.invitationResource.reload();
      this.inviting.set(false);
    }
  }

  // A rejection (400) says why, for a state that changed since the last read; any other failure, such as
  // two invitations sent at once, asks to try again.
  private commandMessage(failure: unknown): string {
    return failure instanceof HttpErrorResponse && failure.status === 400
      ? serverMessage(failure, 'Try again.')
      : 'Try again.';
  }

  private startChecking(): void {
    if (this.intervalId === null) {
      this.intervalId = setInterval(() => this.checkInvitation(), 10_000);
    }
  }

  private stopChecking(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
  }

  // The check serves an active invitation only: it stops once there is none, it set off or ended, or it
  // cannot be read. While the previous read is pending, this check is skipped.
  private checkInvitation(): void {
    if (this.invitationResource.isLoading()) {
      return;
    }
    if (this.invitationResource.error() || this.invitationState()?.invitation?.status !== 'Active') {
      this.stopChecking();
      return;
    }
    this.invitationResource.reload();
  }
}
