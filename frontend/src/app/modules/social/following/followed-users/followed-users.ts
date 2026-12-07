import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowedUserDto } from '../../api/social-api-types';
import { FollowTabs } from '../follow-tabs/follow-tabs';
import { Following } from '../following';

@Component({
  imports: [FollowTabs, FormField],
  selector: 'app-followed-users',
  styleUrl: './followed-users.scss',
  templateUrl: './followed-users.html',
})
export class FollowedUsers {
  private readonly following = inject(Following);

  protected readonly followedUsers = httpResource<FollowedUserDto[]>(
    () => '/api/social/follows/following',
  );

  private readonly filterModel = signal({ email: '' });
  protected readonly filterForm = form(this.filterModel);
  protected readonly visibleUsers = computed(() => {
    const filter = this.filterModel().email.trim().toLowerCase();
    return (this.followedUsers.value() ?? []).filter((user) =>
      (user.email ?? user.userId).toLowerCase().includes(filter),
    );
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async unfollow(userId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.unfollow(userId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not stop following the user.'));
    } finally {
      // A failed command may still have changed the server state, so the list is re-read either way.
      this.followedUsers.reload();
      this.pending.set(false);
    }
  }
}
