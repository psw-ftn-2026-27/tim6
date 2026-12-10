import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { PageResult } from '../../../../shared/api/page-result';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  AvailableLocationChallengeDto,
  AvailableLocationChallengeSort,
  AvailableLocationChallengeState,
} from '../../api/games-api-types';
import { AvailableChallengeCard } from '../available-challenge-card/available-challenge-card';
import { LocationChallengeSolving } from '../location-challenge-solving';

@Component({
  imports: [AvailableChallengeCard, FormField, GeographicMap, RouterLink],
  selector: 'app-available-challenges',
  styleUrl: './available-challenges.scss',
  templateUrl: './available-challenges.html',
})
export class AvailableChallenges {
  private readonly locationChallengeSolving = inject(LocationChallengeSolving);
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);

  protected readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  // The list is paged, so search, state filter and sort run on the server. Every change of a
  // control changes the address, so the resource reads the first page again.
  private readonly filterModel = signal<{
    name: string;
    state: AvailableLocationChallengeState;
    sort: AvailableLocationChallengeSort;
  }>({ name: '', state: 'All', sort: 'Name' });

  protected readonly filterForm = form(this.filterModel);

  protected readonly challenges = httpResource<PageResult<AvailableLocationChallengeDto>>(() => {
    const filter = this.filterModel();
    return (
      `/api/games/location-challenges/available?searchTerm=${encodeURIComponent(filter.name.trim())}` +
      `&state=${filter.state}&sort=${filter.sort}&page=1&pageSize=20`
    );
  });

  // No control narrows the list, so an empty list means there is nothing published yet.
  protected readonly isFiltered = computed(
    () => this.filterModel().name.trim() !== '' || this.filterModel().state !== 'All',
  );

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

  protected readonly activatingId = signal<string | null>(null);
  // The rejected activation, shown on the card of that challenge.
  protected readonly activateError = signal<{ challengeId: string; message: string } | null>(null);

  // Start locations of the listed challenges.
  protected readonly pins = computed<MapPin[]>(() =>
    (this.challenges.hasValue() ? this.challenges.value().items : []).map(
      (challenge) => challenge.location,
    ),
  );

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

  // Activation checks the explorer's position on the server; after it succeeds the explorer
  // solves the challenge on its own page.
  protected async activate(challenge: AvailableLocationChallengeDto): Promise<void> {
    const position = this.explorerPosition();
    if (position === null) {
      return;
    }

    this.activatingId.set(challenge.id);
    this.activateError.set(null);
    try {
      await this.locationChallengeSolving.activate(challenge.id, position);
    } catch (failure) {
      this.activateError.set({
        challengeId: challenge.id,
        message: serverMessage(failure, 'The challenge could not be activated.'),
      });
      return;
    } finally {
      this.activatingId.set(null);
    }
    await this.router.navigate(['/games/location-challenges', challenge.id, 'solve']);
  }

  protected cardError(challengeId: string): string | null {
    const error = this.activateError();
    return error !== null && error.challengeId === challengeId ? error.message : null;
  }
}
