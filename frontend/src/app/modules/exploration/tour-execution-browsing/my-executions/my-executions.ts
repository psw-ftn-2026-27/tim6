import { httpResource } from '@angular/common/http';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { ExecutionStatisticsDto, MyExecutionDto } from '../../api/exploration-api-types';

const PAGE_SIZE = 10;
const NO_DATA = 'No data yet';

@Component({
  imports: [RouterLink],
  selector: 'app-my-executions',
  styleUrl: './my-executions.scss',
  templateUrl: './my-executions.html',
})
export class MyExecutions {
  // The page of the list; it starts over on every visit.
  protected readonly page = signal(1);

  protected readonly executions = httpResource<PageResult<MyExecutionDto>>(
    () => `/api/exploration/tour-executions/mine?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );
  protected readonly statistics = httpResource<ExecutionStatisticsDto>(
    () => '/api/exploration/tour-executions/mine/statistics',
  );

  private readonly totalCount = computed(() =>
    this.executions.hasValue() ? this.executions.value().totalCount : 0,
  );
  protected readonly pageCount = computed(() =>
    Math.max(1, Math.ceil(this.totalCount() / PAGE_SIZE)),
  );

  // The list is empty while another page loads. Whoever has turned a page has executions, so
  // the statistics stay visible meanwhile.
  private readonly pageTurned = signal(false);
  // The statistics wait for the list, because an explorer without executions must not see them.
  // A list that failed to load does not hide them.
  protected readonly showStatistics = computed(
    () => this.pageTurned() || this.totalCount() > 0 || this.executions.error() !== undefined,
  );

  // Null means there is no data; zero is a real value and is shown as such.
  protected readonly completionPercentage = computed(() => {
    const percentage = this.statistics.value()?.completionPercentage ?? null;
    return percentage === null ? NO_DATA : this.formatPercentage(percentage);
  });
  protected readonly averageDuration = computed(() => {
    const seconds = this.statistics.value()?.averageCompletedDurationInSeconds ?? null;
    return seconds === null ? NO_DATA : this.formatDuration(seconds);
  });
  protected readonly favoriteTags = computed(
    () => this.statistics.value()?.favoriteTags.join(', ') || NO_DATA,
  );

  protected previousPage(): void {
    this.pageTurned.set(true);
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.pageTurned.set(true);
    this.page.update((page) => page + 1);
  }

  protected formatDate(value: string): string {
    return new Date(value).toLocaleDateString('en-GB');
  }

  protected formatDuration(seconds: number): string {
    const totalMinutes = Math.floor(seconds / 60);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;
    return hours > 0 ? `${hours} h ${minutes} min` : `${minutes} min`;
  }

  protected formatPercentage(value: number): string {
    return `${Math.round(value)}%`;
  }
}
