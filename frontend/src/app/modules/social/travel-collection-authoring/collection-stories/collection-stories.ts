import { httpResource } from '@angular/common/http';
import { Component, computed, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CollectionStoryDto } from '../../api/social-api-types';
import { CollectionStoryViewer } from '../collection-story-viewer/collection-story-viewer';

@Component({
  imports: [CollectionStoryViewer, RouterLink],
  selector: 'app-collection-stories',
  styleUrl: './collection-stories.scss',
  templateUrl: './collection-stories.html',
})
export class CollectionStories {
  // A group is read by its tour, so an unpublished group can be viewed as well.
  readonly tourId = input.required<string>();

  // The server returns the stories from the oldest to the newest.
  protected readonly stories = httpResource<CollectionStoryDto[]>(
    () => `/api/social/collections/tours/${this.tourId()}/stories`,
  );

  // The current story is page state, not part of the address; the page starts from the oldest.
  private readonly chosenIndex = signal(0);
  protected readonly index = computed(() => {
    const stories = this.stories.hasValue() ? this.stories.value() : [];
    return Math.min(this.chosenIndex(), stories.length - 1);
  });
  protected readonly story = computed(() => {
    const stories = this.stories.hasValue() ? this.stories.value() : [];
    return stories[this.index()] ?? null;
  });

  protected previous(): void {
    this.chosenIndex.set(this.index() - 1);
  }

  protected next(): void {
    this.chosenIndex.set(this.index() + 1);
  }
}
