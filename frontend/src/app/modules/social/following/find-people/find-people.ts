import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowableUserDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { FollowButton } from '../follow-button/follow-button';
import { Following } from '../following';

@Component({
  imports: [FollowButton, FormField, SocialMenu],
  selector: 'app-find-people',
  styleUrl: './find-people.scss',
  templateUrl: './find-people.html',
})
export class FindPeople {
  private readonly following = inject(Following);
  protected readonly auth = inject(Auth);

  private readonly searchModel = signal({ searchTerm: '' });
  protected readonly searchForm = form(this.searchModel, (path) => {
    required(path.searchTerm, { message: 'Enter an email or part of an email.' });
  });
  private readonly submittedSearch = signal('');
  protected readonly users = httpResource<PageResult<FollowableUserDto>>(() => {
    const searchTerm = this.submittedSearch();
    return searchTerm.length === 0
      ? undefined
      : `/api/social/follows/users/search?searchTerm=${encodeURIComponent(searchTerm)}&page=1&pageSize=20`;
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected search(event: Event): void {
    event.preventDefault();
    if (this.searchForm().valid()) {
      this.error.set(null);
      this.submittedSearch.set(this.searchForm.searchTerm().value().trim());
    }
  }

  protected async follow(userId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.sendFollowRequest(userId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not send the follow request.'));
    } finally {
      // A failed command may still have changed the server state, so the results are re-read either way.
      this.users.reload();
      this.pending.set(false);
    }
  }
}
