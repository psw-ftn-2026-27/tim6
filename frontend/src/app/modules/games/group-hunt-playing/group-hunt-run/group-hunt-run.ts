import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import { GeographicMap, MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { GroupHuntRunStateDto } from '../../api/games-api-types';
import { SolvedPanel } from '../../explorer-experiences/solved-panel/solved-panel';
import { FoundStations } from '../found-stations/found-stations';
import { GroupHuntPlaying } from '../group-hunt-playing';
import { RunClues } from '../run-clues/run-clues';
import { RunMembers } from '../run-members/run-members';

// The run of a group hunt. Every 10 s the page reads the run again, so it sees other members
// arrive, stations found because of them and arrivals that expired; the time left comes from the
// server with each read. The map shows only the explorer's position, never the station (P3).
@Component({
  imports: [DatePipe, FoundStations, GeographicMap, RouterLink, RunClues, RunMembers, SolvedPanel],
  selector: 'app-group-hunt-run',
  styleUrl: './group-hunt-run.scss',
  templateUrl: './group-hunt-run.html',
})
export class GroupHuntRun {
  private readonly auth = inject(Auth);
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly groupHuntPlaying = inject(GroupHuntPlaying);

  // The run id from the route /games/group-hunt-runs/:runId.
  readonly runId = input.required<string>();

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

  protected readonly runResource = httpResource<GroupHuntRunStateDto>(
    () => `/api/games/group-hunt-runs/${this.runId()}`,
  );
  protected readonly run = computed(() =>
    this.runResource.hasValue() ? this.runResource.value() : null,
  );
  protected readonly runError = computed(() =>
    this.runResource.error()
      ? serverMessage(this.runResource.error(), 'The group could not be loaded.')
      : null,
  );

  protected readonly myId = computed(() => this.auth.user()?.id ?? null);

  // Minutes since the group formed, recomputed on every read of the run.
  protected readonly elapsedMinutes = computed(() => {
    const run = this.run();
    return run === null ? 0 : Math.floor((Date.now() - Date.parse(run.formedAt)) / 60_000);
  });

  // The station the explorer last arrived at during this visit, with the state of the run that was
  // shown when the arrival succeeded. When a newer state still has that station active but no longer
  // shows them waiting, nobody arrived in time. The older state never shows them waiting, so it is
  // not read as an expired arrival.
  private readonly arrival = signal<{ station: number; shownRun: GroupHuntRunStateDto | null } | null>(
    null,
  );
  protected readonly myArrivalExpired = computed(() => {
    const run = this.run();
    const arrival = this.arrival();
    const me = run?.members.find((member) => member.id === this.myId());
    return (
      run !== null &&
      arrival !== null &&
      run !== arrival.shownRun &&
      me !== undefined &&
      arrival.station === run.activeStationNumber &&
      me.waitingSecondsLeft === null
    );
  });

  protected readonly checkingIn = signal(false);
  // A failed arrival belongs to the station it was sent at; once the group moves on, it is not shown.
  private readonly checkInFailure = signal<{ message: string; station: number } | null>(null);
  protected readonly checkInError = computed(() => {
    const failure = this.checkInFailure();
    return failure !== null && failure.station === this.run()?.activeStationNumber
      ? failure.message
      : null;
  });

  private intervalId: number | null = null;

  constructor() {
    this.intervalId = setInterval(() => this.check(), 10_000);
    // Leaving the page stops the check.
    inject(DestroyRef).onDestroy(() => this.stopChecking());
  }

  // The duration as hours, minutes and seconds, computed from the two moments so that a hunt longer
  // than a day shows its hours too (the server's duration then starts with a number of days).
  protected duration(run: GroupHuntRunStateDto): string {
    if (run.completedAt === null) {
      return '';
    }
    const totalSeconds = Math.floor((Date.parse(run.completedAt) - Date.parse(run.formedAt)) / 1000);
    const hours = Math.floor(totalSeconds / 3600);
    const minutes = Math.floor((totalSeconds % 3600) / 60);
    const seconds = totalSeconds % 60;
    return `${hours}:${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`;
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

  // "I'm here" with the explorer's position; afterwards the page reads the run again to show
  // whether they wait, found the station or completed the hunt.
  protected async checkIn(): Promise<void> {
    const run = this.run();
    const position = this.explorerPosition();
    if (this.checkingIn() || run === null || position === null) {
      return;
    }

    this.checkingIn.set(true);
    this.checkInFailure.set(null);
    try {
      await this.groupHuntPlaying.checkIn(this.runId(), {
        latitude: position.latitude,
        longitude: position.longitude,
      });
      this.arrival.set({ station: run.activeStationNumber, shownRun: this.run() });
    } catch (failure) {
      this.checkInFailure.set({
        message: serverMessage(failure, 'Your arrival could not be sent.'),
        station: run.activeStationNumber,
      });
    } finally {
      this.runResource.reload();
      this.checkingIn.set(false);
    }
  }

  private stopChecking(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
  }

  private check(): void {
    // The check serves the game only: it stops once the hunt is completed.
    if (this.run()?.status === 'Succeeded') {
      this.stopChecking();
      return;
    }
    // While the previous read is pending, this check is skipped.
    if (this.runResource.isLoading()) {
      return;
    }
    this.runResource.reload();
  }
}
