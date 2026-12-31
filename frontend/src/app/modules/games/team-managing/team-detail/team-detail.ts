import { DatePipe } from '@angular/common';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, maxLength, pattern, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { Confirmation } from '../../../../shared/confirmation/confirmation';
import { serverMessage } from '../../../../shared/util/server-message';
import { TeamDto } from '../../api/games-api-types';
import { TeamManaging } from '../team-managing';

const NAME_MESSAGE = 'Name is required.';

// One team: its name and members, with whether the explorer follows each of them and a link to their
// profile (P7). A member renames the team in a form on this page and leaves it after confirming.
@Component({
  imports: [Confirmation, DatePipe, FormField, RouterLink],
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
}
