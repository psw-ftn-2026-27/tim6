import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';
import { CoinBalanceDto, StoryForPlayingDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';
import { XpAwardLine } from '../../explorer-experiences/xp-award-line/xp-award-line';
import { EpisodePath } from '../episode-path/episode-path';
import { EpisodeQuestion } from '../episode-question/episode-question';
import { StoryPlaying } from '../story-playing';

// One story: its path of episodes and, below it, the selected episode with its place on the map.
// Before the start the page is a preview; a finished story opens with its final text.
@Component({
  imports: [
    CoinIcon,
    EpisodePath,
    EpisodeQuestion,
    GeographicMap,
    ListState,
    RouterLink,
    XpAwardLine,
  ],
  selector: 'app-play-story',
  styleUrl: './play-story.scss',
  templateUrl: './play-story.html',
})
export class PlayStory {
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly storyPlaying = inject(StoryPlaying);

  // The story id from the route /games/stories/:id/play.
  readonly id = input.required<string>();

  // The server answers 204 with no body when the explorer has no position yet; the value is then null.
  protected readonly position = httpResource<CoordinatesDto | null>(
    () => '/api/shared/positions/mine',
  );
  protected readonly explorerPosition = computed(() =>
    this.position.hasValue() ? this.position.value() : null,
  );
  protected readonly positionError = computed(() =>
    this.position.error()
      ? serverMessage(this.position.error(), 'Your position could not be loaded.')
      : null,
  );
  protected readonly moving = signal(false);
  protected readonly moveError = signal<string | null>(null);

  // The server decides from the position whether to send the distance or the question. The first
  // read waits for the position. The address is a computed text, so the story is read again only
  // when the text changes.
  private readonly storyUrl = computed(() => {
    if (this.position.isLoading() && !this.position.hasValue()) {
      return undefined;
    }
    const url = `/api/games/stories/${this.id()}/play`;
    const position = this.explorerPosition();
    return position === null
      ? url
      : `${url}?latitude=${position.latitude}&longitude=${position.longitude}`;
  });
  protected readonly storyResource = httpResource<StoryForPlayingDto>(() => this.storyUrl());
  protected readonly loadError = computed(() =>
    this.storyResource.error() && !this.storyResource.isLoading()
      ? serverMessage(this.storyResource.error(), 'The story could not be loaded.')
      : null,
  );

  // A new position changes the address and the resource drops its story, so the previous one stays
  // on the screen until the new one arrives.
  private readonly previousStory = signal<StoryForPlayingDto | null>(null);
  protected readonly story = computed(() => {
    if (this.storyResource.hasValue()) {
      return this.storyResource.value();
    }
    const previous = this.previousStory();
    return this.loadError() === null && previous?.id === this.id() ? previous : null;
  });

  protected readonly coins = httpResource<CoinBalanceDto>(() => '/api/games/coins/balance');
  protected readonly balance = computed(() =>
    this.coins.hasValue() ? this.coins.value().balance : null,
  );
  protected readonly balanceError = computed(() =>
    this.coins.error() && !this.coins.isLoading()
      ? serverMessage(this.coins.error(), 'Your Game coins could not be loaded.')
      : null,
  );

  // The station the explorer clicked; null until then and after every successful command.
  private readonly pickedId = signal<string | null>(null);
  // Without a click it is the current episode, or the last solved one while the next is locked.
  // Null means the final text of a finished story, or a story that is not started.
  protected readonly selectedEpisode = computed(() => {
    const story = this.story();
    const opened = story?.episodes.filter((episode) => episode.state !== 'Locked') ?? [];
    const picked = opened.find((episode) => episode.id === this.pickedId());
    if (picked) {
      return picked;
    }
    return story?.state === 'Finished' ? null : (opened.at(-1) ?? null);
  });

  // Rounded up, so it never says 0 while the explorer is too far.
  protected readonly metersToGo = computed(() =>
    Math.ceil(this.selectedEpisode()?.metersToGo ?? 0),
  );

  // The map moves its view whenever it gets new pins. The pins depend on two numbers and not on the
  // episode, so the view stays where it is when the same episode is read again.
  private readonly latitude = computed(() => this.selectedEpisode()?.location?.latitude);
  private readonly longitude = computed(() => this.selectedEpisode()?.location?.longitude);
  protected readonly pins = computed<MapPin[]>(() => {
    const latitude = this.latitude();
    const longitude = this.longitude();
    return latitude === undefined || longitude === undefined ? [] : [{ latitude, longitude }];
  });

  protected readonly confirmingId = signal<string | null>(null);
  protected readonly confirmationError = signal<string | null>(null);
  // The refusal of the start, or of unlocking something that no longer exists.
  protected readonly actionError = signal<string | null>(null);
  protected readonly answerError = signal<string | null>(null);

  protected readonly pending = signal(false);
  // The buttons wait while a command runs or the page reads what they depend on.
  protected readonly busy = computed(
    () =>
      this.pending() ||
      this.moving() ||
      this.position.isLoading() ||
      this.storyResource.isLoading() ||
      this.coins.isLoading(),
  );

  protected tryAgain(): void {
    this.previousStory.set(null);
    this.storyResource.reload();
  }

  protected selectEpisode(episodeId: string): void {
    this.closeMessages();
    this.pickedId.set(episodeId);
  }

  // Without a clicked station a finished story shows its final text.
  protected selectFinalText(): void {
    this.closeMessages();
    this.pickedId.set(null);
  }

  protected async start(): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.closeMessages();
    this.pending.set(true);
    try {
      await this.storyPlaying.start(this.id());
      this.pickedId.set(null);
    } catch (failure) {
      this.actionError.set(serverMessage(failure, 'The story could not be started.'));
    } finally {
      this.pending.set(false);
      this.storyResource.reload();
    }
  }

  protected startUnlock(episodeId: string): void {
    this.closeMessages();
    this.confirmingId.set(episodeId);
  }

  protected cancelUnlock(): void {
    this.closeMessages();
  }

  protected async unlock(episodeId: string): Promise<void> {
    if (this.busy()) {
      return;
    }

    this.pending.set(true);
    this.confirmationError.set(null);
    try {
      await this.storyPlaying.unlockEpisode(this.id(), episodeId);
      this.confirmingId.set(null);
      this.pickedId.set(null);
      this.reloadStoryAndCoins();
    } catch (failure) {
      const message = serverMessage(failure, 'The episode could not be unlocked.');
      if (failure instanceof HttpErrorResponse && failure.status === 404) {
        this.confirmingId.set(null);
        this.actionError.set(message);
        this.reloadStoryAndCoins();
      } else {
        this.confirmationError.set(message);
      }
    } finally {
      this.pending.set(false);
    }
  }

  protected async answer(episodeId: string, optionIndex: number): Promise<void> {
    const position = this.explorerPosition();
    if (this.busy() || position === null) {
      return;
    }

    this.closeMessages();
    this.pending.set(true);
    try {
      await this.storyPlaying.solveEpisode(this.id(), episodeId, {
        position: { latitude: position.latitude, longitude: position.longitude },
        optionIndex,
      });
      this.pickedId.set(null);
      this.storyResource.reload();
    } catch (failure) {
      this.answerError.set(serverMessage(failure, 'Your answer could not be sent.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async onExplorerMoved(coordinates: MapCoordinate): Promise<void> {
    // A click while saving is ignored, so two saves are never sent at once. During a command it is
    // ignored too, because the command and the new position both read the story again.
    if (this.moving() || this.pending()) {
      return;
    }

    this.closeMessages();
    this.moving.set(true);
    this.moveError.set(null);
    try {
      await this.explorerPositioning.move(coordinates);
      this.previousStory.set(this.story());
      this.position.reload();
    } catch (failure) {
      this.moveError.set(serverMessage(failure, 'Your position could not be saved.'));
    } finally {
      this.moving.set(false);
    }
  }

  // Closes the confirmation and removes the messages of the previous action. After a refused
  // unlocking the page does not know whether what it shows is still current, so it reads it again.
  private closeMessages(): void {
    const failed = this.confirmationError() !== null;
    this.confirmingId.set(null);
    this.confirmationError.set(null);
    this.actionError.set(null);
    this.answerError.set(null);
    if (failed) {
      this.reloadStoryAndCoins();
    }
  }

  private reloadStoryAndCoins(): void {
    this.storyResource.reload();
    this.coins.reload();
  }
}
