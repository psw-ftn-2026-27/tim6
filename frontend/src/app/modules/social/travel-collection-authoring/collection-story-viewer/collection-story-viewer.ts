import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CollectionStoryDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-collection-story-viewer',
  styleUrl: './collection-story-viewer.scss',
  templateUrl: './collection-story-viewer.html',
})
export class CollectionStoryViewer {
  readonly story = input.required<CollectionStoryDto>();
  // The position of the story on screen and how many there are, for the progress bars.
  readonly index = input.required<number>();
  readonly total = input.required<number>();

  readonly previous = output<void>();
  readonly next = output<void>();

  protected readonly hasPrevious = computed(() => this.index() > 0);
  protected readonly hasNext = computed(() => this.index() < this.total() - 1);
  // One bar per story; the bars up to the current one are filled.
  protected readonly bars = computed(() =>
    Array.from({ length: this.total() }, (_, position) => position <= this.index()),
  );
  protected readonly publishedAt = computed(() =>
    new Date(this.story().publishedAt).toLocaleString('en-GB'),
  );
}
