import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Analytics } from '../../../../shared/analytics/analytics';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import {
  GeographicMap,
  MapCircle,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { LocationChallengeAttemptDto } from '../../api/games-api-types';
import { SolvedPanel } from '../../explorer-experiences/solved-panel/solved-panel';
import { XpAwardLine } from '../../explorer-experiences/xp-award-line/xp-award-line';
import { findCondition } from '../available-challenge-card/available-challenge-card';
import { LocationChallengeSolving } from '../location-challenge-solving';

// The attempt of a location challenge the explorer activated on the list. Opening the page does
// not activate the challenge; it shows whatever attempt the server returns, and none means the
// explorer has not activated it yet.
@Component({
  imports: [GeographicMap, RouterLink, SolvedPanel, XpAwardLine],
  selector: 'app-solve-location-challenge',
  styleUrl: './solve-location-challenge.scss',
  templateUrl: './solve-location-challenge.html',
})
export class SolveLocationChallenge {
  private readonly locationChallengeSolving = inject(LocationChallengeSolving);
  private readonly analytics = inject(Analytics);
  private readonly explorerPositioning = inject(ExplorerPositioning);

  // The challenge id from the route /games/location-challenges/:id/solve.
  readonly id = input.required<string>();

  // The query parameter from; "plan" when the active plan opened this page, so the link leads back there.
  readonly from = input<string>();

  // The server answers 204 with no body when the explorer has no position yet; the value is then null.
  protected readonly position = httpResource<CoordinatesDto | null>(
    () => '/api/shared/positions/mine',
  );
  // While the read is pending or failed, there is no marker.
  protected readonly explorerPosition = computed(() =>
    this.position.hasValue() ? this.position.value() : null,
  );
  protected readonly loadError = computed(() =>
    this.position.error()
      ? serverMessage(this.position.error(), 'Your position could not be loaded.')
      : null,
  );
  protected readonly moving = signal(false);
  protected readonly moveError = signal<string | null>(null);

  // The server answers 204 with no body when the explorer has no attempt; the value is then null.
  protected readonly attempt = httpResource<LocationChallengeAttemptDto | null>(
    () => `/api/games/location-challenges/${this.id()}/attempt`,
  );
  protected readonly attemptError = computed(() =>
    this.attempt.error()
      ? serverMessage(this.attempt.error(), 'The attempt could not be loaded.')
      : null,
  );

  // The "i" section that explains location challenges; closed until the "i" button is clicked.
  protected readonly infoOpen = signal(false);

  protected readonly checking = signal(false);
  protected readonly checkError = signal<string | null>(null);

  // True after a check, until the reloaded attempt shows whether it solved the challenge.
  // Opening an already solved attempt sends nothing.
  private awaitingCheckResult = false;

  protected readonly findCondition = findCondition;

  constructor() {
    effect(() => {
      const attempt = this.attempt.hasValue() ? this.attempt.value() : null;
      if (this.awaitingCheckResult && attempt?.completedAt) {
        this.awaitingCheckResult = false;
        this.analytics.challengeSolved(this.id(), 'location');
      }
    });
  }

  // The revealed points of the attempt.
  protected readonly pins = computed<MapPin[]>(() => {
    const attempt = this.attempt.hasValue() ? this.attempt.value() : null;
    return (attempt?.hiddenPoints ?? [])
      .map((point) => point.location)
      .filter((location) => location !== null);
  });

  // The circle exactly as the server saved it at activation.
  protected readonly circle = computed<MapCircle | null>(() => {
    const attempt = this.attempt.hasValue() ? this.attempt.value() : null;
    return attempt ? { center: attempt.center, radiusMeters: attempt.radiusInMeters } : null;
  });

  protected toggleInfo(): void {
    this.infoOpen.update((open) => !open);
  }

  protected closeInfo(): void {
    this.infoOpen.set(false);
  }

  protected async onExplorerMoved(coordinates: MapCoordinate): Promise<void> {
    // A click while saving is ignored, so two saves are never sent at once.
    if (this.moving()) {
      return;
    }

    this.moving.set(true);
    this.moveError.set(null);
    try {
      await this.explorerPositioning.move(coordinates);
      this.position.reload();
    } catch (failure) {
      this.moveError.set(serverMessage(failure, 'Your position could not be saved.'));
    } finally {
      this.moving.set(false);
    }
  }

  protected async checkLocation(): Promise<void> {
    const position = this.explorerPosition();
    if (position === null) {
      return;
    }

    this.checking.set(true);
    this.checkError.set(null);
    try {
      await this.locationChallengeSolving.checkLocation(this.id(), position);
      this.awaitingCheckResult = true;
      this.attempt.reload();
    } catch (failure) {
      this.checkError.set(serverMessage(failure, 'Your location could not be checked.'));
    } finally {
      this.checking.set(false);
    }
  }
}
