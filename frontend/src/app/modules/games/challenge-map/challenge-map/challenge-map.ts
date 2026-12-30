import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import {
  GeographicMap,
  MapCircle,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { ChallengeKind, ChallengeOnMapDto } from '../../api/games-api-types';
import { ChallengeMapCommands } from '../challenge-map';
import { ChallengeDetails } from '../challenge-details/challenge-details';
import { GroupHuntDetails } from '../group-hunt-details/group-hunt-details';

// The filters as the explorer chose them; '' means "All".
interface ChallengeFilters {
  name: string;
  kind: ChallengeKind | '';
  state: 'solved' | 'unsolved' | '';
}

// The icon of each kind on the map, repeated in the legend. Location challenges are not listed
// because the server never puts them on this map.
const KIND_ICONS: Partial<Record<ChallengeKind, string>> = {
  Quiz: 'quiz',
  SocialChallenge: 'groups',
  GroupHunt: 'travel_explore',
};

const NO_FILTERS: ChallengeFilters = { name: '', kind: '', state: '' };

// Prepares a name for comparison: no case, no surrounding spaces, and the Serbian letters
// written the way they are often typed ("Tvrđava" and "tvrdjava", "Čačak" and "cacak").
function searchable(text: string): string {
  return text
    .trim()
    .toLowerCase()
    .replaceAll('đ', 'dj')
    .replaceAll('č', 'c')
    .replaceAll('ć', 'c')
    .replaceAll('š', 's')
    .replaceAll('ž', 'z');
}

// The published challenges on a map. A click on a pin shows that challenge below the map;
// a click elsewhere marks where the explorer is.
@Component({
  imports: [ChallengeDetails, FormField, GeographicMap, GroupHuntDetails, RouterLink],
  selector: 'app-challenge-map',
  styleUrl: './challenge-map.scss',
  templateUrl: './challenge-map.html',
})
export class ChallengeMap {
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly challengeMapCommands = inject(ChallengeMapCommands);
  private readonly router = inject(Router);

  // The challenge to select on opening, from ?select=<id>; the waiting room links back with it.
  readonly select = input<string>();

  // The server answers 204 with no body when the explorer has no position yet; the value is then null.
  protected readonly position = httpResource<CoordinatesDto | null>(
    () => '/api/shared/positions/mine',
  );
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

  // The challenges are shown with or without a position; they load again whenever the position changes.
  protected readonly challenges = httpResource<ChallengeOnMapDto[]>(() => {
    if (this.position.isLoading()) {
      return undefined;
    }
    const position = this.explorerPosition();
    return position === null
      ? '/api/games/challenge-map'
      : `/api/games/challenge-map?latitude=${position.latitude}&longitude=${position.longitude}`;
  });
  protected readonly challengesError = computed(() =>
    this.challenges.error()
      ? serverMessage(this.challenges.error(), 'The challenges could not be loaded.')
      : null,
  );
  // The server returns all published challenges, so the kind, state and name filters run here and combine.
  private readonly filterModel = signal<ChallengeFilters>(NO_FILTERS);
  protected readonly filterForm = form(this.filterModel);

  protected readonly visibleChallenges = computed<ChallengeOnMapDto[]>(() => {
    const all = this.challenges.hasValue() ? this.challenges.value() : [];
    const name = searchable(this.filterModel().name);
    const kind = this.filterModel().kind;
    const state = this.filterModel().state;
    return all.filter(
      (challenge) =>
        searchable(challenge.name).includes(name) &&
        (kind === '' || challenge.kind === kind) &&
        (state === '' || challenge.isSolved === (state === 'solved')),
    );
  });
  // The names under the search field, shown only while something is typed.
  protected readonly searchResults = computed(() =>
    searchable(this.filterModel().name) === '' ? [] : this.visibleChallenges(),
  );
  // Challenges exist, but none of them matches the filters.
  protected readonly noneMatch = computed(
    () =>
      this.challenges.hasValue() &&
      this.challenges.value().length > 0 &&
      this.visibleChallenges().length === 0,
  );

  protected readonly pins = computed<MapPin[]>(() =>
    this.visibleChallenges().map((challenge) => ({
      id: challenge.id,
      latitude: challenge.location.latitude,
      longitude: challenge.location.longitude,
      icon: KIND_ICONS[challenge.kind],
      done: challenge.isSolved,
    })),
  );
  protected readonly kindIcons = KIND_ICONS;

  // The challenge as it was when its pin was clicked. A new position changes the address of the
  // challenges, so the list is empty until the server answers; the section shows this meanwhile,
  // with activation off until the server says again whether it is possible.
  private readonly picked = signal<ChallengeOnMapDto | null>(null);
  // The selected challenge is taken from the list read last, so it shows the new distance after a move.
  // A challenge the filters hide is not selected, so its details and circle disappear. Until a pin
  // is clicked, the challenge from ?select is selected.
  protected readonly selected = computed(() => {
    const picked = this.picked();
    const id = picked?.id ?? this.select();
    if (id === undefined) {
      return null;
    }
    if (this.challenges.hasValue()) {
      return this.visibleChallenges().find((challenge) => challenge.id === id) ?? null;
    }
    return picked === null ? null : { ...picked, canActivate: false };
  });
  // A circle of the selected challenge's activation radius around it.
  protected readonly activationCircle = computed<MapCircle | null>(() => {
    const challenge = this.selected();
    return challenge === null
      ? null
      : { center: challenge.location, radiusMeters: challenge.activationRadiusInMeters };
  });

  // The location of the challenge from ?select. Once found it stays the same object: after a move
  // the list loads again with new objects, and a new object would center the map again.
  private readonly openedLocation = computed<MapCoordinate | null>(
    () => {
      const challenges = this.challenges.hasValue() ? this.challenges.value() : [];
      return challenges.find((challenge) => challenge.id === this.select())?.location ?? null;
    },
    { equal: (previous) => previous !== null },
  );
  // The location of the search result clicked last.
  private readonly resultLocation = signal<MapCoordinate | null>(null);
  // The map centers whenever this becomes a new object.
  protected readonly mapCenter = computed(() => this.resultLocation() ?? this.openedLocation());

  // Joining a group hunt's waiting room is its activation, so it uses the same two signals.
  protected readonly activating = signal(false);
  // A refused activation, shown in the section of the selected challenge.
  protected readonly activateError = signal<string | null>(null);

  // The short explanation of the selected challenge's kind; closed until its "i" is clicked.
  protected readonly infoOpen = signal(false);

  protected onPinSelected(id: string): void {
    const challenges = this.challenges.hasValue() ? this.challenges.value() : [];
    this.picked.set(challenges.find((challenge) => challenge.id === id) ?? null);
    this.activateError.set(null);
    // The details stay on screen with another challenge, so the explanation is closed explicitly.
    this.infoOpen.set(false);
  }

  // A search result is selected like its pin, and the map also centers on it.
  protected onResultSelected(challenge: ChallengeOnMapDto): void {
    this.onPinSelected(challenge.id);
    // A copy is a new object, so another click on the same result centers the map again.
    this.resultLocation.set({ ...challenge.location });
  }

  protected clearFilters(): void {
    this.filterModel.set(NO_FILTERS);
  }

  protected toggleInfo(): void {
    this.infoOpen.update((open) => !open);
  }

  protected closeInfo(): void {
    this.infoOpen.set(false);
  }

  // Activates a social challenge with the current position and opens its solving page;
  // a refusal keeps the explorer on the map.
  protected async onActivate(id: string): Promise<void> {
    const position = this.explorerPosition();
    if (this.activating() || position === null) {
      return;
    }

    this.activating.set(true);
    this.activateError.set(null);
    try {
      await this.challengeMapCommands.activateSocialChallenge(id, {
        latitude: position.latitude,
        longitude: position.longitude,
      });
      await this.router.navigate(['/games/social-challenges', id, 'solve']);
    } catch (failure) {
      this.activateError.set(serverMessage(failure, 'The challenge could not be activated.'));
    } finally {
      this.activating.set(false);
    }
  }

  // Joins a group hunt's waiting room with the current position and opens the waiting room;
  // a refusal keeps the explorer on the map and reads the challenges again.
  protected async onJoinWaitingRoom(id: string): Promise<void> {
    const position = this.explorerPosition();
    if (this.activating() || position === null) {
      return;
    }

    this.activating.set(true);
    this.activateError.set(null);
    try {
      await this.challengeMapCommands.joinWaitingRoom(id, {
        latitude: position.latitude,
        longitude: position.longitude,
      });
      await this.router.navigate(['/games/group-hunts', id, 'waiting-room']);
    } catch (failure) {
      this.activateError.set(serverMessage(failure, 'You could not join the waiting room.'));
      this.challenges.reload();
    } finally {
      this.activating.set(false);
    }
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
}
