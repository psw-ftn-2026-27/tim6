import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmptyState } from '../../../../shared/empty-state/empty-state';
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';
import { StoryStatisticsDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';
import { EpisodeRow } from '../episode-row/episode-row';

// The server's duration, "[days.]hours:minutes:seconds", as for example "2 days 3 h" or "3 h 5 min".
function formatDuration(duration: string): string {
  const [daysAndHours, minutesText] = duration.split(':');
  const parts = daysAndHours.split('.').map(Number);
  const days = parts.length === 2 ? parts[0] : 0;
  const hours = parts[parts.length - 1];
  const minutes = Number(minutesText);

  if (days > 0) {
    return `${days} ${days === 1 ? 'day' : 'days'} ${hours} h`;
  }
  if (hours > 0) {
    return `${hours} h ${minutes} min`;
  }
  return minutes > 0 ? `${minutes} min` : 'Less than 1 min';
}

// How explorers play one story: the totals, and for every episode how many of them gave up on it.
@Component({
  imports: [CoinIcon, DecimalPipe, EmptyState, EpisodeRow, ListState, RouterLink],
  selector: 'app-story-statistics',
  styleUrl: './story-statistics.scss',
  templateUrl: './story-statistics.html',
})
export class StoryStatistics {
  // The story id from the route /games/stories/:id/statistics.
  readonly id = input.required<string>();

  protected readonly statistics = httpResource<StoryStatisticsDto>(
    () => `/api/games/stories/${this.id()}/statistics`,
  );
  // A story that was never published is reported as missing too.
  protected readonly notFound = computed(() => {
    const error = this.statistics.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });
  protected readonly loadError = computed(() =>
    this.statistics.error() && !this.statistics.isLoading()
      ? serverMessage(this.statistics.error(), 'The statistics could not be loaded.')
      : null,
  );

  // Null while nobody has finished the story.
  protected readonly averageDuration = computed(() => {
    const duration = this.statistics.hasValue() ? this.statistics.value().averageDuration : null;
    return duration === null ? null : formatDuration(duration);
  });

  protected tryAgain(): void {
    this.statistics.reload();
  }
}
