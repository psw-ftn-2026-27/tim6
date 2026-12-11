import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { PageResult } from '../../../../shared/api/page-result';
import { EndedPlanDto } from '../../api/games-api-types';
import { PlanOutcome } from '../plan-outcome/plan-outcome';

const PAGE_SIZE = 20;

// The explorer's ended plans, the newest first, a page at a time.
@Component({
  imports: [DatePipe, PlanOutcome, RouterLink],
  selector: 'app-plan-history',
  styleUrl: './plan-history.scss',
  templateUrl: './plan-history.html',
})
export class PlanHistory {
  protected readonly page = signal(1);

  // Every change of the page changes the address, so the resource reads the list again.
  protected readonly plans = httpResource<PageResult<EndedPlanDto>>(
    () => `/api/games/game-plan/history?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );
  protected readonly loadError = computed(() =>
    this.plans.error()
      ? serverMessage(this.plans.error(), 'The plan history could not be loaded.')
      : null,
  );

  protected readonly pageCount = computed(() => {
    const totalCount = this.plans.hasValue() ? this.plans.value().totalCount : 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }
}
