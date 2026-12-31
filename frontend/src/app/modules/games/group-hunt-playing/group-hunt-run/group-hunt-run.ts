import { DatePipe } from '@angular/common';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import { GeographicMap, MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { GroupHuntRunStateDto, TeamOfferDto } from '../../api/games-api-types';
import { SolvedPanel } from '../../explorer-experiences/solved-panel/solved-panel';
import { FoundStations } from '../found-stations/found-stations';
import { GroupHuntPlaying } from '../group-hunt-playing';
import { RunClues } from '../run-clues/run-clues';
import { RunMembers } from '../run-members/run-members';
import { TeamOffer } from '../team-offer/team-offer';

// The run of a group hunt. Every 10 s the page reads the run again, so it sees other members
// arrive, stations found because of them and arrivals that expired; the time left comes from the
// server with each read. The map shows only the explorer's position, never the station (P3).
// After the hunt the same check reads the offer "Stay a team" until its ten minutes run out.
@Component({
  imports: [
    DatePipe,
    FoundStations,
    GeographicMap,
    RouterLink,
    RunClues,
    RunMembers,
    SolvedPanel,
    TeamOffer,
  ],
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
  // A run is never deleted, so for a member it is reported as missing once an administrator deleted its
  // hunt; the server answers the same to an explorer who is not a member.
  protected readonly runNotFound = computed(() => {
    const error = this.runResource.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });
  protected readonly runError = computed(() =>
    this.runResource.error() && !this.runNotFound()
      ? serverMessage(this.runResource.error(), 'The group could not be loaded.')
      : null,
  );

  protected readonly myId = computed(() => this.auth.user()?.id ?? null);

  // Read only after the hunt is completed. A 404, for a run that is not successful, shows no section.
  protected readonly teamOfferResource = httpResource<TeamOfferDto>(() =>
    this.run()?.status === 'Succeeded'
      ? `/api/games/group-hunt-runs/${this.runId()}/team-offer`
      : undefined,
  );
  // The offer read last, kept before every new read, so a read that fails for another reason does not
  // hide the section; the next check reads it again.
  private readonly lastTeamOffer = signal<TeamOfferDto | null>(null);
  protected readonly teamOffer = computed(() =>
    this.teamOfferResource.hasValue() ? this.teamOfferResource.value() : this.lastTeamOffer(),
  );
  private readonly teamOfferNotFound = computed(() => {
    const error = this.teamOfferResource.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });
  protected readonly accepting = signal(false);
  protected readonly acceptError = signal<string | null>(null);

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

  // How long the explorer's own arrival still waits for another member, or null while they do not wait.
  protected readonly myWaitingSecondsLeft = computed(
    () => this.run()?.members.find((member) => member.id === this.myId())?.waitingSecondsLeft ?? null,
  );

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

  protected minutesLeft(seconds: number): number {
    return Math.ceil(seconds / 60);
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

  // "Stay a team"; afterwards the page reads the offer again. A rejection (400) shows the server's
  // message, which asks to try again when another member accepted at the same moment; the offer section
  // shows it only while the explorer can still accept, so a rejection whose reason the offer read
  // afterwards already shows (the time ran out, five teams, the team is gone) is not repeated. Any other
  // failure asks to try again.
  protected async acceptTeamOffer(): Promise<void> {
    if (this.accepting()) {
      return;
    }

    this.accepting.set(true);
    this.acceptError.set(null);
    try {
      await this.groupHuntPlaying.acceptTeamOffer(this.runId());
    } catch (failure) {
      this.acceptError.set(
        failure instanceof HttpErrorResponse && failure.status === 400
          ? serverMessage(failure, 'Try again.')
          : 'Try again.',
      );
    } finally {
      this.reloadTeamOffer();
      this.accepting.set(false);
    }
  }

  private stopChecking(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
  }

  private check(): void {
    if (this.runNotFound()) {
      this.stopChecking();
      return;
    }
    if (this.run()?.status === 'Succeeded') {
      this.checkTeamOffer();
      return;
    }
    // While the previous read is pending, this check is skipped.
    if (this.runResource.isLoading()) {
      return;
    }
    this.runResource.reload();
  }

  // After the hunt the check serves the offer only: it stops once the ten minutes have run out or the
  // offer is reported as missing (404). After any other failure it reads the offer again ten seconds
  // later.
  private checkTeamOffer(): void {
    if (this.teamOfferNotFound() || this.teamOffer()?.secondsLeft === 0) {
      this.stopChecking();
      return;
    }
    if (this.teamOfferResource.isLoading()) {
      return;
    }
    this.reloadTeamOffer();
  }

  private reloadTeamOffer(): void {
    if (this.teamOfferResource.hasValue()) {
      this.lastTeamOffer.set(this.teamOfferResource.value());
    }
    this.teamOfferResource.reload();
  }
}
