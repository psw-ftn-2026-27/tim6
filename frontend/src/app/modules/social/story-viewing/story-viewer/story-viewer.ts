import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { StoryDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-story-viewer',
  styleUrl: './story-viewer.scss',
  templateUrl: './story-viewer.html',
})
export class StoryViewer {
  readonly story = input.required<StoryDto>();
  // What is being watched, shown next to the author: "Stories" or "Highlights".
  readonly label = input.required<string>();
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
