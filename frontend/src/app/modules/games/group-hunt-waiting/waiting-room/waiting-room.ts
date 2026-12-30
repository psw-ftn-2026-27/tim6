import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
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
import { WaitingRoomDto } from '../../api/games-api-types';
import { FormedGroup } from '../formed-group/formed-group';
import { GroupHuntWaiting } from '../group-hunt-waiting';

// What the page shows below the map, decided from the waiting room the server returned.
type WaitingRoomView = 'waiting' | 'group-ready' | 'left-area' | 'not-in-room';

// The waiting room of a group hunt. While the explorer waits, every 10 s the page sends the
// explorer's position as a signal and reads the waiting room again. Opening the page does not
// join the waiting room; closing it sends nothing, the server stops counting after two minutes.
@Component({
  imports: [FormedGroup, GeographicMap, RouterLink],
  selector: 'app-waiting-room',
  styleUrl: './waiting-room.scss',
  templateUrl: './waiting-room.html',
})
export class WaitingRoom {
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly groupHuntWaiting = inject(GroupHuntWaiting);
  private readonly router = inject(Router);

  // The group hunt id from the route /games/group-hunts/:id/waiting-room.
  readonly id = input.required<string>();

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

  protected readonly waitingRoom = httpResource<WaitingRoomDto>(
    () => `/api/games/group-hunts/${this.id()}/waiting-room`,
  );
  protected readonly room = computed(() =>
    this.waitingRoom.hasValue() ? this.waitingRoom.value() : null,
  );
  protected readonly roomError = computed(() =>
    this.waitingRoom.error()
      ? serverMessage(this.waitingRoom.error(), 'The waiting room could not be loaded.')
      : null,
  );

  // True once the explorer was counted during this visit, so that no longer being counted
  // means they left the meeting area rather than that they were never in this waiting room.
  private readonly wasWaiting = signal(false);
  // When the explorer's previous group formed, remembered while they wait, so that group is not
  // shown as ready after they leave the circle; null when they had no group.
  private readonly previousGroupFormedAt = signal<string | null>(null);
  protected readonly view = computed<WaitingRoomView | null>(() => {
    const room = this.room();
    if (room === null) {
      return null;
    }
    if (room.isWaiting) {
      return 'waiting';
    }
    if (room.formedGroup !== null && room.formedGroup.formedAt !== this.previousGroupFormedAt()) {
      return 'group-ready';
    }
    return this.wasWaiting() ? 'left-area' : 'not-in-room';
  });

  // The time left until the deadline the server set, read again with every check.
  private readonly now = signal(Date.now());
  protected readonly deadlineTimeLeft = computed(() => {
    const deadline = this.room()?.formationDeadline ?? null;
    if (deadline === null) {
      return null;
    }
    const seconds = Math.max(0, Math.ceil((Date.parse(deadline) - this.now()) / 1000));
    return `${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, '0')}`;
  });

  // The meeting point as a pin, with the meeting area the server checks around it.
  protected readonly pins = computed<MapPin[]>(() => {
    const room = this.room();
    return room === null ? [] : [room.hunt.meetingPoint];
  });
  protected readonly meetingArea = computed<MapCircle | null>(() => {
    const room = this.room();
    return room === null
      ? null
      : { center: room.hunt.meetingPoint, radiusMeters: room.hunt.meetingAreaRadiusInMeters };
  });

  private intervalId: number | null = null;
  protected readonly checking = signal(false);
  protected readonly checkError = signal<string | null>(null);

  protected readonly leaving = signal(false);
  protected readonly leaveError = signal<string | null>(null);

  constructor() {
    // The explorer joined on the challenge map, so the check starts with the page.
    this.startChecking();
    // Leaving the page stops the check.
    inject(DestroyRef).onDestroy(() => this.stopChecking());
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

  // Leaves the waiting room and returns to the challenge map; a failure reads the waiting room again.
  protected async leave(): Promise<void> {
    if (this.leaving()) {
      return;
    }

    this.leaving.set(true);
    this.leaveError.set(null);
    try {
      await this.groupHuntWaiting.leave(this.id());
      await this.router.navigate(['/games/challenge-map']);
    } catch (failure) {
      this.leaveError.set(serverMessage(failure, 'You could not leave the waiting room.'));
      this.waitingRoom.reload();
    } finally {
      this.leaving.set(false);
    }
  }

  private startChecking(): void {
    this.stopChecking();
    this.intervalId = setInterval(() => this.check(), 10_000);
  }

  private stopChecking(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
  }

  private async check(): Promise<void> {
    this.now.set(Date.now());
    const room = this.room();
    // The check serves waiting only: it stops once the group formed or the explorer is no longer counted.
    if (room !== null && !room.isWaiting) {
      this.stopChecking();
      return;
    }

    const position = this.explorerPosition();
    // While the previous check is pending or there is no position, this one is skipped. So is the first
    // read of the waiting room; once the explorer waited, a failed read does not stop the signals, or
    // the server would stop counting them after two minutes.
    if (this.checking() || position === null || (room === null && !this.wasWaiting())) {
      return;
    }

    if (room !== null) {
      this.previousGroupFormedAt.set(room.formedGroup?.formedAt ?? null);
    }
    this.wasWaiting.set(true);
    this.checking.set(true);
    this.checkError.set(null);
    try {
      await this.groupHuntWaiting.signal(this.id(), {
        latitude: position.latitude,
        longitude: position.longitude,
      });
    } catch (failure) {
      this.checkError.set(serverMessage(failure, 'Your position could not be sent.'));
    } finally {
      // After a success or a refusal the page shows what the server decided.
      this.waitingRoom.reload();
      this.checking.set(false);
    }
  }
}
