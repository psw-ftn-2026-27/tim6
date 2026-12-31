import { httpResource } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { ScheduledJobDto, ScheduledJobStatus } from '../../../shared/api/job-api-types';
import { PageResult } from '../../../shared/api/page-result';
import { EmptyState } from '../../../shared/empty-state/empty-state';
import { FilterBar, FilterDropdown } from '../../../shared/filter-bar/filter-bar';
import { ListState } from '../../../shared/list-state/list-state';
import { Pagination } from '../../../shared/pagination/pagination';
import { serverMessage } from '../../../shared/util/server-message';
import { JobReading } from '../job-reading';

const STATUSES: ScheduledJobStatus[] = ['Scheduled', 'Succeeded', 'Failed'];
const INITIAL_STATUS: ScheduledJobStatus = 'Scheduled';

@Component({
  imports: [DatePipe, EmptyState, FilterBar, ListState, Pagination],
  selector: 'app-job-list',
  templateUrl: './job-list.html',
  styleUrl: './job-list.scss',
})
export class JobList {
  private readonly reading = inject(JobReading);

  protected readonly filterForm = form(
    signal<{ status: ScheduledJobStatus }>({ status: INITIAL_STATUS }),
  );
  protected readonly dropdowns: FilterDropdown[] = [
    {
      label: 'State',
      field: this.filterForm.status,
      options: STATUSES.map((status) => ({ value: status, label: status })),
    },
  ];
  protected readonly filterIsInitial = computed(
    () => this.filterForm.status().value() === INITIAL_STATUS,
  );

  // The state the list is read for. It follows the form only after the page has remembered the
  // shown list: the form changes first, and the resource would have dropped the list by then.
  protected readonly requestedStatus = signal<ScheduledJobStatus>(INITIAL_STATUS);
  protected readonly page = signal(1);
  protected readonly pageSize = 20;
  protected readonly selectedId = signal<string | null>(null);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly jobs = httpResource<PageResult<ScheduledJobDto>>(
    () =>
      `/api/shared/jobs?status=${this.requestedStatus()}&page=${this.page()}&pageSize=${this.pageSize}`,
  );

  // While another page or state loads, the previous list stays on the screen.
  private readonly previousJobs = signal<PageResult<ScheduledJobDto> | null>(null);
  protected readonly displayedJobs = computed(() => {
    if (this.jobs.hasValue()) return this.jobs.value();
    return this.jobs.isLoading() ? this.previousJobs() : null;
  });
  protected readonly loadError = computed(() =>
    this.jobs.error() && !this.jobs.isLoading()
      ? serverMessage(this.jobs.error(), 'Could not load jobs.')
      : null,
  );
  protected readonly busy = computed(() => this.pending() || this.jobs.isLoading());

  protected readonly selectedJob = computed(
    () => this.displayedJobs()?.items.find((job) => job.id === this.selectedId()) ?? null,
  );

  protected changeFilter(): void {
    this.rememberJobs();
    this.requestedStatus.set(this.filterForm.status().value());
    this.page.set(1);
    this.selectedId.set(null);
    this.error.set(null);
  }

  protected resetFilter(): void {
    this.filterForm().reset({ status: INITIAL_STATUS });
    this.changeFilter();
  }

  protected changePage(page: number): void {
    this.rememberJobs();
    this.page.set(page);
    this.selectedId.set(null);
    this.error.set(null);
  }

  protected tryAgain(): void {
    this.previousJobs.set(null);
    this.jobs.reload();
  }

  protected select(job: ScheduledJobDto): void {
    this.selectedId.set(job.id);
  }

  protected async retry(job: ScheduledJobDto): Promise<void> {
    const emptiesPage = this.page() > 1 && this.displayedJobs()?.items.length === 1;
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.reading.retry(job.id);
      if (emptiesPage) {
        this.changePage(this.page() - 1);
      } else {
        this.selectedId.set(null);
        this.jobs.reload();
      }
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The job could not be run again.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Called before the request address changes, because the resource then drops its list. It takes
  // the shown list, so a filter changed again while a list loads keeps the same one. A list
  // without items is not kept: its message would describe the new state or page.
  private rememberJobs(): void {
    const jobs = this.displayedJobs();
    this.previousJobs.set(jobs !== null && jobs.items.length > 0 ? jobs : null);
  }
}
