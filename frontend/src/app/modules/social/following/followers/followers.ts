import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowerDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { Following } from '../following';

@Component({
  imports: [FormField, SocialMenu],
  selector: 'app-followers',
  styleUrl: './followers.scss',
  templateUrl: './followers.html',
})
export class Followers {
  private readonly following = inject(Following);
  protected readonly auth = inject(Auth);

  protected readonly followers = httpResource<FollowerDto[]>(() => '/api/social/follows/followers');

  private readonly filterModel = signal({ email: '' });
  protected readonly filterForm = form(this.filterModel);
  protected readonly visibleFollowers = computed(() => {
    const filter = this.filterModel().email.trim().toLowerCase();
    return (this.followers.value() ?? []).filter((follower) =>
      (follower.email ?? follower.userId).toLowerCase().includes(filter),
    );
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async remove(followerId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.removeFollower(followerId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not remove the follower.'));
    } finally {
      // A failed command may still have changed the server state, so the list is re-read either way.
      this.followers.reload();
      this.pending.set(false);
    }
  }

  protected async followBack(userId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.sendFollowRequest(userId);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not follow back.'));
    } finally {
      // A failed command may still have changed the server state, so the list is re-read either way.
      this.followers.reload();
      this.pending.set(false);
    }
  }
}
