import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, max, min, required, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  ActivePlanDto,
  ChallengeTheme,
  EndedPlanDto,
  PlanSuggestionDto,
} from '../../api/games-api-types';
import { CHALLENGE_THEMES } from '../../challenge-themes/theme-and-duration-form/theme-and-duration-form';
import { GamePlanning } from '../game-planning';
import { PlanOutcome } from '../plan-outcome/plan-outcome';
import { PlanSuggestion } from '../plan-suggestion/plan-suggestion';

const MIN_AVAILABLE_MINUTES = 15;
const MAX_AVAILABLE_MINUTES = 480;

const MINUTES_RANGE_MESSAGE = `The time is between ${MIN_AVAILABLE_MINUTES} and ${MAX_AVAILABLE_MINUTES} minutes.`;

// The time and themes while they are being entered.
interface PlanInput {
  availableMinutes: number | null;
  themes: Record<ChallengeTheme, boolean>;
}

// Suggests challenges between two points that fit the time the explorer has, and starts the
// suggested plan. While a plan is active, the page only leads to it.
@Component({
  imports: [FormField, GeographicMap, PlanOutcome, PlanSuggestion, RouterLink],
  selector: 'app-game-plan',
  templateUrl: './game-plan.html',
})
export class GamePlan {
  private readonly gamePlanning = inject(GamePlanning);
  private readonly router = inject(Router);

  // The server answers 204 with no body when there is no active plan; the value is then null.
  protected readonly activePlan = httpResource<ActivePlanDto | null>(
    () => '/api/games/game-plan/active',
  );
  protected readonly activePlanError = computed(() =>
    this.activePlan.error()
      ? serverMessage(this.activePlan.error(), 'The plan could not be loaded.')
      : null,
  );

  // The server answers 204 with no body when the explorer has not ended a plan yet; the value is
  // then null.
  protected readonly lastOutcome = httpResource<EndedPlanDto | null>(
    () => '/api/games/game-plan/last-outcome',
  );
  protected readonly lastOutcomeError = computed(() =>
    this.lastOutcome.error()
      ? serverMessage(this.lastOutcome.error(), 'The last plan could not be loaded.')
      : null,
  );

  protected readonly starting = signal(false);
  protected readonly startError = signal<string | null>(null);

  protected readonly themes = CHALLENGE_THEMES;

  protected readonly start = signal<MapCoordinate | null>(null);
  protected readonly end = signal<MapCoordinate | null>(null);

  private readonly planModel = signal<PlanInput>({
    availableMinutes: null,
    themes: { Action: false, Calm: false, Food: false, Sights: false },
  });
  protected readonly planForm = form(this.planModel, (path) => {
    required(path.availableMinutes, { message: 'The time is required.' });
    min(path.availableMinutes, MIN_AVAILABLE_MINUTES, { message: MINUTES_RANGE_MESSAGE });
    max(path.availableMinutes, MAX_AVAILABLE_MINUTES, { message: MINUTES_RANGE_MESSAGE });
    validate(path.availableMinutes, ({ value }) => {
      const minutes = value();
      return minutes === null || Number.isInteger(minutes)
        ? undefined
        : { kind: 'integer', message: 'The time is a whole number of minutes.' };
    });
  });

  private readonly selectedThemes = computed(() =>
    this.themes.filter((theme) => this.planModel().themes[theme]),
  );

  protected readonly canSuggest = computed(
    () =>
      this.start() !== null &&
      this.end() !== null &&
      this.planForm().valid() &&
      this.selectedThemes().length > 0,
  );

  // Whether the explorer asked for a plan with the points, time and themes shown now.
  private readonly requested = signal(false);
  private readonly excludedIds = signal<string[]>([]);

  // What a click on the map does next.
  protected readonly mapHint = computed(() => {
    if (this.start() === null) {
      return 'Click the start point.';
    }
    if (this.end() === null) {
      return 'Click the end point.';
    }
    return 'Clear points to choose again.';
  });

  // Nothing is stored on the server, so removing a challenge asks for the whole plan again.
  protected readonly plan = httpResource<PlanSuggestionDto>(() => {
    const start = this.start();
    const end = this.end();
    if (!this.requested() || start === null || end === null) {
      return undefined;
    }
    const themes = this.selectedThemes()
      .map((theme) => `&themes=${theme}`)
      .join('');
    const excluded = this.excludedIds()
      .map((id) => `&excludedIds=${id}`)
      .join('');
    return (
      '/api/games/game-plan/suggestion' +
      `?startLatitude=${start.latitude}&startLongitude=${start.longitude}` +
      `&endLatitude=${end.latitude}&endLongitude=${end.longitude}` +
      `&availableMinutes=${this.planModel().availableMinutes}${themes}${excluded}`
    );
  });
  protected readonly planError = computed(() =>
    this.plan.error()
      ? serverMessage(this.plan.error(), 'The plan could not be suggested.')
      : null,
  );

  // The start, the end and the suggested challenges. The same start and end is one pin, so the map
  // does not zoom all the way in on two.
  protected readonly pins = computed<MapPin[]>(() => {
    const start = this.start();
    const end = this.end();
    if (start === null) {
      return [];
    }
    const points = end === null || this.samePoint(start, end) ? [start] : [start, end];
    const challenges = this.plan.hasValue() ? this.plan.value().challenges : [];
    return [...points, ...challenges.map((challenge) => challenge.location)];
  });

  // A straight line from the start through the challenges to the end.
  protected readonly path = computed<MapCoordinate[] | null>(() => {
    const start = this.start();
    const end = this.end();
    if (!this.plan.hasValue() || start === null || end === null) {
      return null;
    }
    const plan = this.plan.value();
    if (
      plan.outcome === 'RouteDoesNotFit' ||
      (plan.challenges.length === 0 && this.samePoint(start, end))
    ) {
      return null;
    }
    return [start, ...plan.challenges.map((challenge) => challenge.location), end];
  });

  // The first click is the start and the second the end; later clicks do nothing.
  protected onLocationSelected(location: MapCoordinate): void {
    if (this.start() === null) {
      this.start.set(location);
      this.clearSuggestion();
    } else if (this.end() === null) {
      this.end.set(location);
      this.clearSuggestion();
    }
  }

  // Two clicks never hit exactly the same place, so this is how a plan can return to its start.
  protected endAtStart(): void {
    this.end.set(this.start());
    this.clearSuggestion();
  }

  protected clearPoints(): void {
    this.start.set(null);
    this.end.set(null);
    this.clearSuggestion();
  }

  // Changed points, time or themes make the suggestion and the removed challenges outdated.
  protected clearSuggestion(): void {
    this.requested.set(false);
    this.excludedIds.set([]);
    this.startError.set(null);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    this.startError.set(null);
    // Asking again with nothing changed repeats the request, for example after a server error.
    if (this.requested()) {
      this.plan.reload();
    } else {
      this.requested.set(true);
    }
  }

  protected remove(id: string): void {
    this.excludedIds.update((ids) => [...ids, id]);
    this.startError.set(null);
  }

  // Sends what the suggestion was asked with, not the suggested challenges.
  protected async startPlan(): Promise<void> {
    const start = this.start();
    const end = this.end();
    const availableMinutes = this.planModel().availableMinutes;
    if (start === null || end === null || availableMinutes === null) {
      return;
    }

    this.starting.set(true);
    this.startError.set(null);
    try {
      await this.gamePlanning.start({
        startLatitude: start.latitude,
        startLongitude: start.longitude,
        endLatitude: end.latitude,
        endLongitude: end.longitude,
        availableMinutes,
        themes: this.selectedThemes(),
        excludedIds: this.excludedIds(),
      });
    } catch (failure) {
      this.startError.set(serverMessage(failure, 'The plan could not be started.'));
      // Another tab may have started a plan meanwhile; the page then shows the link to it.
      this.activePlan.reload();
      return;
    } finally {
      this.starting.set(false);
    }
    await this.router.navigate(['/games/game-plan/active']);
  }

  private samePoint(first: MapCoordinate, second: MapCoordinate): boolean {
    return first.latitude === second.latitude && first.longitude === second.longitude;
  }
}
