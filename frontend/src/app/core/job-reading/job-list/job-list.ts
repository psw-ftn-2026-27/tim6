import { httpResource } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { ScheduledJobDto, ScheduledJobStatus } from '../../../shared/api/job-api-types';
import { PageResult } from '../../../shared/api/page-result';
import { serverMessage } from '../../../shared/util/server-message';
import { JobReading } from '../job-reading';

const PAGE_SIZE = 20;

@Component({
  imports: [DatePipe],
  selector: 'app-job-list',
  templateUrl: './job-list.html',
  styleUrl: './job-list.scss',
})
export class JobList {
  private readonly reading = inject(JobReading);

  protected readonly statuses: ScheduledJobStatus[] = ['Scheduled', 'Succeeded', 'Failed'];
  protected readonly status = signal<ScheduledJobStatus>('Scheduled');
  protected readonly page = signal(1);
  protected readonly selectedId = signal<string | null>(null);
  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // The resource reads the state and the page, so choosing either loads the list again.
  protected readonly jobs = httpResource<PageResult<ScheduledJobDto>>(
    () => `/api/shared/jobs?status=${this.status()}&page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );

  protected readonly selectedJob = computed(() => {
    const id = this.selectedId();
    if (id === null || !this.jobs.hasValue()) return null;
    return this.jobs.value().items.find((job) => job.id === id) ?? null;
  });

  protected readonly pageCount = computed(() => {
    const totalCount = this.jobs.hasValue() ? this.jobs.value().totalCount : 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  protected choose(status: ScheduledJobStatus): void {
    this.status.set(status);
    this.page.set(1);
    this.selectedId.set(null);
    this.error.set(null);
  }

  protected select(job: ScheduledJobDto): void {
    this.selectedId.set(job.id);
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
    this.selectedId.set(null);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
    this.selectedId.set(null);
  }

  protected async retry(job: ScheduledJobDto): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.reading.retry(job.id);
      this.selectedId.set(null);
      this.jobs.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The job could not be run again.'));
    } finally {
      this.pending.set(false);
    }
  }
}
