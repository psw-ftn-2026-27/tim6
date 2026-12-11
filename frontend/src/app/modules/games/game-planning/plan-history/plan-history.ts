import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { EndedPlanDto } from '../../api/games-api-types';
import { PlanOutcome } from '../plan-outcome/plan-outcome';

// The explorer's ended plans, the newest first.
@Component({
  imports: [DatePipe, PlanOutcome, RouterLink],
  selector: 'app-plan-history',
  styleUrl: './plan-history.scss',
  templateUrl: './plan-history.html',
})
export class PlanHistory {
  protected readonly plans = httpResource<EndedPlanDto[]>(() => '/api/games/game-plan/history');
  protected readonly loadError = computed(() =>
    this.plans.error()
      ? serverMessage(this.plans.error(), 'The plan history could not be loaded.')
      : null,
  );
}
