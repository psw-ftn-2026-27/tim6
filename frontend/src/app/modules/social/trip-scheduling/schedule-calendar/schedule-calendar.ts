import { DatePipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { ScheduleActivityDto, ScheduledActivityDto } from '../../api/social-api-types';
import { ScheduleForm } from '../schedule-form/schedule-form';

// The server's message for the last refused removal, shown next to the activity it is about.
export interface ActivityRemoveError {
  proposalId: string;
  message: string;
}

@Component({
  imports: [DatePipe, ScheduleForm],
  selector: 'app-schedule-calendar',
  styleUrl: './schedule-calendar.scss',
  templateUrl: './schedule-calendar.html',
})
export class ScheduleCalendar {
  readonly startDate = input.required<string>();
  readonly endDate = input.required<string>();
  // The server returns them ordered by day and start time.
  readonly activities = input.required<ScheduledActivityDto[]>();
  // False once the trip has ended: the calendar is shown without the buttons.
  readonly canEdit = input.required<boolean>();
  // The activity whose form is open, on the whole page at most one.
  readonly openProposalId = input<string | null>(null);
  readonly pending = input(false);
  readonly formError = input<string | null>(null);
  readonly removeError = input<ActivityRemoveError | null>(null);

  readonly openForm = output<string>();
  readonly move = output<ScheduleActivityDto>();
  readonly cancelForm = output<void>();
  readonly remove = output<string>();

  // Every day of the trip has its field, also a day without activities.
  protected readonly days = computed(() =>
    datesBetween(this.startDate(), this.endDate()).map((date) => ({
      date,
      activities: this.activities().filter((activity) => activity.date === date),
    })),
  );
}

// All dates from the first to the last, both included, as "yyyy-MM-dd". Counted in UTC, so a
// change to or from daylight saving time cannot skip or repeat a day.
function datesBetween(first: string, last: string): string[] {
  const dates: string[] = [];
  const day = new Date(`${first}T00:00:00Z`);
  const end = new Date(`${last}T00:00:00Z`);
  while (day <= end) {
    dates.push(day.toISOString().slice(0, 10));
    day.setUTCDate(day.getUTCDate() + 1);
  }
  return dates;
}
