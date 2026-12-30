import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { BlogDto, FollowedStoryAuthorDto, FollowedUserDto } from '../../api/social-api-types';
import { PublishedBlogs } from '../../blog-reading/published-blogs/published-blogs';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { Following } from '../following';

// The first social page, also opened by /social: a guest gets the published blogs instead.
// A resource without an address reads nothing, so each user loads only their part.
@Component({
  imports: [FormField, PublishedBlogs, RouterLink, SocialMenu],
  selector: 'app-followed-users',
  styleUrl: './followed-users.scss',
  templateUrl: './followed-users.html',
})
export class FollowedUsers {
  private readonly following = inject(Following);
  protected readonly auth = inject(Auth);

  protected readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  protected readonly blogs = httpResource<PageResult<BlogDto>>(() =>
    this.auth.isLoggedIn() ? undefined : '/api/social/blogs/published?page=1&pageSize=20',
  );

  protected readonly followedUsers = httpResource<FollowedUserDto[]>(() =>
    this.auth.isLoggedIn() ? '/api/social/follows/following' : undefined,
  );

  // The row of followed users with active stories, above the table; only explorers have stories.
  protected readonly storyAuthors = httpResource<FollowedStoryAuthorDto[]>(() =>
    this.isExplorer() ? '/api/social/stories/followed' : undefined,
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
      // An unfollowed user's stories are no longer visible, so the row is read again too.
      this.storyAuthors.reload();
      this.pending.set(false);
    }
  }
}
