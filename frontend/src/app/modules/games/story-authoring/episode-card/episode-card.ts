import { DatePipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { Confirmation } from '../../../../shared/confirmation/confirmation';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { EpisodeDto, EpisodeMoveDirection } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';

// One episode of a story, in the order of its number. The actions are shown only while the story
// is a draft.
@Component({
  imports: [CoinIcon, Confirmation, DatePipe, GeographicMap],
  selector: 'app-episode-card',
  styleUrl: './episode-card.scss',
  templateUrl: './episode-card.html',
})
export class EpisodeCard {
  readonly episode = input.required<EpisodeDto>();
  readonly editable = input(false);
  readonly isLast = input(false);
  readonly disabled = input(false);
  readonly confirmingRemove = input(false);
  // The confirmed command is running.
  readonly pending = input(false);
  // The server's refusal of the removal, shown inside the confirmation.
  readonly confirmationError = input<string | null>(null);

  readonly edit = output<void>();
  readonly move = output<EpisodeMoveDirection>();
  readonly startRemove = output<void>();
  readonly confirmRemove = output<void>();
  readonly cancelRemove = output<void>();

  protected readonly isFirst = computed(() => this.episode().number === 1);

  // For example "Price missing" or "Story part missing".
  protected readonly missingLabels = computed(() =>
    this.episode().missingParts.map(
      (part) => `${part.charAt(0).toUpperCase()}${part.slice(1)} missing`,
    ),
  );

  protected readonly pins = computed<MapPin[]>(() => {
    const location = this.episode().location;
    return location === null ? [] : [location];
  });
}
