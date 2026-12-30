import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { ActivePlanDto, ActivePlanStepDto, EndedPlanDto } from '../../api/games-api-types';
import { GamePlanning } from '../game-planning';
import { LastPlan } from '../last-plan/last-plan';

// The plan the explorer is playing: where to go next, how much is solved and how much time is
// left. Without an active plan, how the last plan ended.
@Component({
  imports: [GeographicMap, LastPlan, RouterLink],
  selector: 'app-active-plan',
  styleUrl: './active-plan.scss',
  templateUrl: './active-plan.html',
})
export class ActivePlan {
  private readonly gamePlanning = inject(GamePlanning);
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly router = inject(Router);

  // The server answers 204 with no body when there is no active plan; the value is then null.
  protected readonly activePlan = httpResource<ActivePlanDto | null>(
    () => '/api/games/game-plan/active',
  );
  protected readonly loadError = computed(() =>
    this.activePlan.error()
      ? serverMessage(this.activePlan.error(), 'The plan could not be loaded.')
      : null,
  );

  // Shown when there is no active plan. The server answers 204 with no body when the explorer
  // has not ended a plan yet; the value is then null.
  protected readonly lastOutcome = httpResource<EndedPlanDto | null>(
    () => '/api/games/game-plan/last-outcome',
  );
  protected readonly lastOutcomeError = computed(() =>
    this.lastOutcome.error()
      ? serverMessage(this.lastOutcome.error(), 'The last plan could not be loaded.')
      : null,
  );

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

  protected readonly activating = signal(false);
  // A refused activation of the next challenge, shown under the list.
  protected readonly activateError = signal<string | null>(null);

  // While a new position is being saved or loaded, the page still holds the old one, so solving waits.
  protected readonly solveDisabled = computed(
    () =>
      this.explorerPosition() === null ||
      this.moving() ||
      this.position.isLoading() ||
      this.activating(),
  );

  // The start, the end and the challenges. The same start and end is one pin, so the map does
  // not zoom all the way in on two.
  protected readonly pins = computed<MapPin[]>(() => {
    const plan = this.activePlan.hasValue() ? this.activePlan.value() : null;
    if (plan === null) {
      return [];
    }
    const sameEnds =
      plan.start.latitude === plan.end.latitude && plan.start.longitude === plan.end.longitude;
    const ends = sameEnds ? [plan.start] : [plan.start, plan.end];
    return [...ends, ...plan.steps.map((step) => step.location)];
  });

  // A straight line from the start through the challenges to the end.
  protected readonly path = computed<MapCoordinate[] | null>(() => {
    const plan = this.activePlan.hasValue() ? this.activePlan.value() : null;
    return plan === null
      ? null
      : [plan.start, ...plan.steps.map((step) => step.location), plan.end];
  });

  private readonly now = signal(Date.now());
  private readonly secondsLeft = computed<number | null>(() => {
    const plan = this.activePlan.hasValue() ? this.activePlan.value() : null;
    return plan === null
      ? null
      : Math.max(0, Math.ceil((Date.parse(plan.deadline) - this.now()) / 1000));
  });
  // The server ends the plan at the deadline; the page shows that without asking it again.
  protected readonly timeIsUp = computed(() => this.secondsLeft() === 0);
  // Hours, minutes and seconds, for example 1:05:09.
  protected readonly timeLeft = computed(() => {
    const seconds = this.secondsLeft() ?? 0;
    const minutes = String(Math.floor(seconds / 60) % 60).padStart(2, '0');
    return `${Math.floor(seconds / 3600)}:${minutes}:${String(seconds % 60).padStart(2, '0')}`;
  });

  // Whether the explorer is being asked to confirm abandoning the plan.
  protected readonly confirming = signal(false);
  protected readonly abandoning = signal(false);
  protected readonly abandonError = signal<string | null>(null);

  private intervalId: number | null = null;

  constructor() {
    this.intervalId = setInterval(() => this.tick(), 1000);
    // Leaving the page stops the timer.
    inject(DestroyRef).onDestroy(() => this.stopTimer());
  }

  // The pins and the path come only from the plan, so moving the explorer never moves the map's view.
  protected async onExplorerMoved(coordinates: MapCoordinate): Promise<void> {
    // A click while saving is ignored, so two saves are never sent at once.
    if (this.moving()) {
      return;
    }

    this.moving.set(true);
    this.moveError.set(null);
    // A refusal was about the old position.
    this.activateError.set(null);
    try {
      await this.explorerPositioning.move(coordinates);
      this.position.reload();
    } catch (failure) {
      this.moveError.set(serverMessage(failure, 'Your position could not be saved.'));
    } finally {
      this.moving.set(false);
    }
  }

  // Opening a quiz's page activates it, and that page shows a refusal. A location challenge is
  // activated here first; the server continues an attempt that is already open.
  protected async solve(step: ActivePlanStepDto): Promise<void> {
    const position = this.explorerPosition();
    // The null check repeats part of solveDisabled only so that the type of position is narrowed.
    if (this.solveDisabled() || position === null) {
      return;
    }

    if (step.kind === 'Quiz') {
      await this.router.navigate(['/games/quizzes', step.challengeId, 'solve'], {
        queryParams: { from: 'plan' },
      });
      return;
    }

    this.activating.set(true);
    this.activateError.set(null);
    try {
      await this.gamePlanning.activateLocationChallenge(step.challengeId, {
        latitude: position.latitude,
        longitude: position.longitude,
      });
      await this.router.navigate(['/games/location-challenges', step.challengeId, 'solve'], {
        queryParams: { from: 'plan' },
      });
    } catch (failure) {
      this.activateError.set(serverMessage(failure, 'The challenge could not be activated.'));
    } finally {
      this.activating.set(false);
    }
  }

  protected askToAbandon(): void {
    this.abandonError.set(null);
    this.confirming.set(true);
  }

  protected cancelAbandon(): void {
    this.confirming.set(false);
  }

  protected async abandon(): Promise<void> {
    this.abandoning.set(true);
    this.abandonError.set(null);
    try {
      await this.gamePlanning.abandon();
    } catch (failure) {
      this.abandonError.set(serverMessage(failure, 'The plan could not be abandoned.'));
      this.confirming.set(false);
      // The plan may be gone, abandoned in another tab for example.
      this.activePlan.reload();
      return;
    } finally {
      this.abandoning.set(false);
    }
    await this.router.navigate(['/games/game-plan']);
  }

  // There is nothing left to count once the time has run out.
  private tick(): void {
    this.now.set(Date.now());
    if (this.secondsLeft() === 0) {
      this.stopTimer();
    }
  }

  private stopTimer(): void {
    if (this.intervalId !== null) {
      clearInterval(this.intervalId);
      this.intervalId = null;
    }
  }
}
