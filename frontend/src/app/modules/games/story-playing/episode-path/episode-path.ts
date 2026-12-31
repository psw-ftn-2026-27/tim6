import { DatePipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Confirmation } from '../../../../shared/confirmation/confirmation';
import { EpisodeForPlayingDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';

// How long until the given moment, for example "2 days 3 h"; null when it has passed. Minutes are
// rounded up, so it never says 0 before the moment.
function timeUntil(moment: string): string | null {
  const milliseconds = Date.parse(moment) - Date.now();
  if (milliseconds <= 0) {
    return null;
  }

  const totalMinutes = Math.ceil(milliseconds / 60_000);
  const days = Math.floor(totalMinutes / (24 * 60));
  const hours = Math.floor(totalMinutes / 60) % 24;
  const minutes = totalMinutes % 60;
  if (days > 0) {
    return `${days} ${days === 1 ? 'day' : 'days'} ${hours} h`;
  }
  return hours > 0 ? `${hours} h ${minutes} min` : `${minutes} min`;
}

// The episodes of a story in order, as stations of a path. Unlocked and solved stations can be
// selected; the first locked station after a solved one can be unlocked once it is released.
@Component({
  imports: [CoinIcon, Confirmation, DatePipe, RouterLink],
  selector: 'app-episode-path',
  styleUrl: './episode-path.scss',
  templateUrl: './episode-path.html',
})
export class EpisodePath {
  readonly episodes = input.required<EpisodeForPlayingDto[]>();
  // A finished story has one more station, which shows its final text.
  readonly finished = input.required<boolean>();
  // The episode shown below the path; null while the final text or no episode is shown.
  readonly selectedId = input.required<string | null>();
  // Null when the balance is not known; the server then decides whether there are enough coins.
  readonly balance = input.required<number | null>();
  readonly disabled = input(false);
  readonly confirmingId = input<string | null>(null);
  // A command is running.
  readonly pending = input(false);
  readonly confirmationError = input<string | null>(null);

  readonly episodeSelected = output<string>();
  readonly finalTextSelected = output<void>();
  readonly startUnlock = output<string>();
  readonly cancelUnlock = output<void>();
  readonly confirmUnlock = output<string>();

  // The time left is computed when the story is read and does not tick.
  protected readonly stations = computed(() =>
    this.episodes().map((episode, index, episodes) => ({
      episode,
      timeLeft: timeUntil(episode.releaseMoment),
      isNext: episode.state === 'Locked' && episodes[index - 1]?.state === 'Solved',
    })),
  );

  protected missingCoins(price: number | null): number {
    const balance = this.balance();
    return balance === null ? 0 : Math.max(0, (price ?? 0) - balance);
  }
}
