import { Component, computed, input } from '@angular/core';
import { EpisodeStatisticsDto } from '../../api/games-api-types';

// The numbers of one episode. The bar shows how many of all explorers who started the story gave up
// on this episode; the sentence above it says the same, so the bar is hidden from screen readers.
@Component({
  selector: 'app-episode-row',
  styleUrl: './episode-row.scss',
  templateUrl: './episode-row.html',
})
export class EpisodeRow {
  readonly episode = input.required<EpisodeStatisticsDto>();
  // Never 0: the episodes are shown only once someone has started the story.
  readonly startedCount = input.required<number>();

  protected readonly abandonedPercent = computed(
    () => (100 * this.episode().abandonedCount) / this.startedCount(),
  );
}
