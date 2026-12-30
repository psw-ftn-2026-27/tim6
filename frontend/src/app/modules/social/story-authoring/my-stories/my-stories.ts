import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { MyStoryDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { StoryCard } from '../story-card/story-card';
import { StoryAuthoring } from '../story-authoring';

@Component({
  imports: [RouterLink, SocialMenu, StoryCard],
  selector: 'app-my-stories',
  styleUrl: './my-stories.scss',
  templateUrl: './my-stories.html',
})
export class MyStories {
  private readonly storyAuthoring = inject(StoryAuthoring);
  protected readonly auth = inject(Auth);

  protected readonly stories = httpResource<MyStoryDto[]>(() => '/api/social/stories/mine');

  // The three lists come from one resource. Active and Archive split the stories by age;
  // Highlights holds every highlight, so a highlight is also in Active or in Archive.
  protected readonly active = computed(() =>
    (this.stories.value() ?? []).filter((story) => story.isActive),
  );
  protected readonly highlights = computed(() =>
    (this.stories.value() ?? []).filter((story) => story.isHighlight),
  );
  protected readonly archive = computed(() =>
    (this.stories.value() ?? []).filter((story) => !story.isActive),
  );

  protected readonly confirmingStoryId = signal<string | null>(null);
  protected readonly pending = signal(false);
  // The failed command's message is shown in the card of the story it was run on.
  protected readonly errorStoryId = signal<string | null>(null);
  protected readonly error = signal<string | null>(null);

  protected startDelete(storyId: string): void {
    this.clearError();
    this.confirmingStoryId.set(storyId);
  }

  protected cancelDelete(): void {
    this.confirmingStoryId.set(null);
  }

  protected async markAsHighlight(storyId: string): Promise<void> {
    this.cancelDelete();
    await this.run(
      storyId,
      () => this.storyAuthoring.markAsHighlight(storyId),
      'Could not mark the story as a highlight.',
    );
  }

  protected async removeHighlight(storyId: string): Promise<void> {
    this.cancelDelete();
    await this.run(
      storyId,
      () => this.storyAuthoring.removeHighlight(storyId),
      'Could not remove the highlight.',
    );
  }

  protected async confirmDelete(storyId: string): Promise<void> {
    await this.run(
      storyId,
      () => this.storyAuthoring.delete(storyId),
      'Could not delete the story.',
    );
    this.cancelDelete();
  }

  private async run(
    storyId: string,
    command: () => Promise<void>,
    fallback: string,
  ): Promise<void> {
    this.pending.set(true);
    this.clearError();
    try {
      await command();
      this.stories.reload();
    } catch (failure) {
      this.errorStoryId.set(storyId);
      this.error.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
    }
  }

  private clearError(): void {
    this.errorStoryId.set(null);
    this.error.set(null);
  }
}
