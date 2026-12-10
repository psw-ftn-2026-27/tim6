import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { PublicCollectionStoriesDto } from '../../api/social-api-types';
import { PublicCollectionStoryViewer } from '../public-collection-story-viewer/public-collection-story-viewer';
import { TravelCollectionReading } from '../travel-collection-reading';

@Component({
  imports: [PublicCollectionStoryViewer, RouterLink],
  selector: 'app-public-collection-stories',
  styleUrl: './public-collection-stories.scss',
  templateUrl: './public-collection-stories.html',
})
export class PublicCollectionStories {
  readonly collectionId = input.required<string>();

  private readonly travelCollectionReading = inject(TravelCollectionReading);

  // The server returns the stories from the oldest to the newest, and answers 404 for a
  // withdrawn or missing collection.
  protected readonly collection = httpResource<PublicCollectionStoriesDto>(
    () => `/api/social/collections/${this.collectionId()}/stories`,
  );
  protected readonly loadError = computed(() =>
    serverMessage(this.collection.error(), 'Could not load the collection.'),
  );

  // The current story is page state, not part of the address; the page starts from the oldest.
  private readonly chosenIndex = signal(0);
  protected readonly index = computed(() => {
    const stories = this.collection.hasValue() ? this.collection.value().stories : [];
    return Math.min(this.chosenIndex(), stories.length - 1);
  });
  protected readonly story = computed(() => {
    const stories = this.collection.hasValue() ? this.collection.value().stories : [];
    return stories[this.index()] ?? null;
  });
  private readonly storyId = computed(() => this.story()?.id ?? null);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // The story on screen drives a write to the server: a story is recorded as viewed when
    // it is shown. The effect runs again only when another story is shown, not after a reload.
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
    this.pending.set(true);
    this.error.set(null);
    try {
      if (story.isLiked) {
        await this.travelCollectionReading.removeLike(story.id);
      } else {
        await this.travelCollectionReading.like(story.id);
      }
      this.collection.reload();
    } catch (failure) {
      // The heart keeps its previous state, because the page did not reload.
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

  // A failed view shows no message, because the user clicked nothing;
  // the view is sent again the next time the story is shown.
  private async recordView(storyId: string): Promise<void> {
    try {
      await this.travelCollectionReading.recordView(storyId);
    } catch {
      // Nothing to show.
    }
  }
}
