import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MyStoryDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-story-card',
  styleUrl: './story-card.scss',
  templateUrl: './story-card.html',
})
export class StoryCard {
  readonly story = input.required<MyStoryDto>();
  readonly confirmingDelete = input(false);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly markAsHighlight = output<void>();
  readonly removeHighlight = output<void>();
  readonly startDelete = output<void>();
  readonly confirmDelete = output<void>();
  readonly cancelDelete = output<void>();

  protected readonly publishedAt = computed(() =>
    new Date(this.story().publishedAt).toLocaleString('en-GB'),
  );
}
