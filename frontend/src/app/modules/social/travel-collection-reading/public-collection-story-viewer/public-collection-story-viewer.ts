import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PublicCollectionStoryDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-public-collection-story-viewer',
  styleUrl: './public-collection-story-viewer.scss',
  templateUrl: './public-collection-story-viewer.html',
})
export class PublicCollectionStoryViewer {
  readonly story = input.required<PublicCollectionStoryDto>();
  // The tour of the collection, shown as a link to its page in Exploration.
  readonly tourId = input.required<string>();
  readonly tourName = input.required<string>();
  // Only a follower of the author may like a story, so only a follower sees the heart.
  readonly canLike = input.required<boolean>();
  // The position of the story on screen and how many there are, for the progress bars.
  readonly index = input.required<number>();
  readonly total = input.required<number>();
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly previous = output<void>();
  readonly next = output<void>();
  readonly toggleLike = output<void>();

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
