import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { StoryDto } from '../../api/social-api-types';
import { StoryViewer } from '../story-viewer/story-viewer';
import { StoryViewing } from '../story-viewing';

@Component({
  imports: [RouterLink, StoryViewer],
  selector: 'app-user-stories',
  styleUrl: './user-stories.scss',
  templateUrl: './user-stories.html',
})
export class UserStories {
  readonly userId = input.required<string>();

  private readonly storyViewing = inject(StoryViewing);

  // The server returns the active stories from the oldest to the newest.
  protected readonly stories = httpResource<StoryDto[]>(
    () => `/api/social/stories/users/${this.userId()}`,
  );

  // The current story is page state, not part of the address. Until the follower moves,
  // the page shows the oldest unviewed story, or the oldest one when all are viewed, so
  // coming back from a reference does not start from the beginning again.
  private readonly chosenIndex = signal<number | null>(null);
  protected readonly index = computed(() => {
    const stories = this.stories.hasValue() ? this.stories.value() : [];
    const chosen = this.chosenIndex();
    if (chosen !== null) {
      return Math.min(chosen, stories.length - 1);
    }
    const firstUnviewed = stories.findIndex((story) => !story.isViewed);
    return firstUnviewed === -1 ? 0 : firstUnviewed;
  });
  protected readonly story = computed(() => {
    const stories = this.stories.hasValue() ? this.stories.value() : [];
    return stories[this.index()] ?? null;
  });
  private readonly storyId = computed(() => this.story()?.id ?? null);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // The story on screen drives a write to the server: a story becomes viewed when it is
    // shown. The effect runs again only when another story is shown, not after a reload.
    effect(() => {
      const storyId = this.storyId();
      if (storyId !== null) {
        void this.recordView(storyId);
      }
    });
  }

  protected previous(): void {
    this.error.set(null);
    this.chosenIndex.set(this.index() - 1);
  }

  protected next(): void {
    this.error.set(null);
    this.chosenIndex.set(this.index() + 1);
  }

  protected async toggleLike(): Promise<void> {
    const story = this.story();
    if (story === null) {
      return;
    }
    // The page stays on this story after the reload, even if it was the first unviewed one.
    this.chosenIndex.set(this.index());
    this.pending.set(true);
    this.error.set(null);
    try {
      if (story.isLiked) {
        await this.storyViewing.removeLike(story.id);
      } else {
        await this.storyViewing.like(story.id);
      }
      this.stories.reload();
    } catch (failure) {
      this.error.set(
        serverMessage(
          failure,
          story.isLiked ? 'Could not remove the like.' : 'Could not like the story.',
        ),
      );
    } finally {
      this.pending.set(false);
    }
  }

  // A failed view shows no message, because the follower clicked nothing;
  // the view is sent again the next time the story is shown.
  private async recordView(storyId: string): Promise<void> {
    try {
      await this.storyViewing.recordView(storyId);
    } catch {
      // Nothing to show.
    }
  }
}
