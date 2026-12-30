import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowableUserDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { FollowButton } from '../follow-button/follow-button';
import { Following } from '../following';

@Component({
  imports: [FollowButton, SocialMenu],
  selector: 'app-user-profile',
  styleUrl: './user-profile.scss',
  templateUrl: './user-profile.html',
})
export class UserProfile {
  private readonly following = inject(Following);
  protected readonly auth = inject(Auth);

  readonly userId = input.required<string>();

  protected readonly isOwnPage = computed(() => this.auth.user()?.id === this.userId());

  protected readonly user = httpResource<FollowableUserDto>(
    () => `/api/social/follows/users/${this.userId()}`,
  );
  protected readonly loadError = computed(() =>
    this.user.error() ? serverMessage(this.user.error(), 'Could not load the user.') : null,
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async follow(): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.following.sendFollowRequest(this.userId());
      this.user.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not send the follow request.'));
    } finally {
      this.pending.set(false);
    }
  }
}
