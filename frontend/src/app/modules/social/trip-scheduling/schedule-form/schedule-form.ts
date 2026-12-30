import { Component, input, output, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { ScheduleActivityDto } from '../../api/social-api-types';

// The button and the small form for the day and the start time of one activity. Used by the
// calendar to move an activity and by the list of proposals to schedule one.
@Component({
  imports: [FormField],
  selector: 'app-schedule-form',
  styleUrl: './schedule-form.scss',
  templateUrl: './schedule-form.html',
})
export class ScheduleForm {
  readonly proposalId = input.required<string>();
  readonly buttonText = input.required<string>();
  // The first and the last day of the trip.
  readonly startDate = input.required<string>();
  readonly endDate = input.required<string>();
  // The current day and start time; empty for a proposal that is not scheduled yet.
  readonly currentDate = input('');
  readonly currentStartTime = input('');
  // A small button, for a narrow day of the calendar.
  readonly compact = input(false);
  readonly open = input(false);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly openForm = output<void>();
  readonly save = output<ScheduleActivityDto>();
  readonly cancelForm = output<void>();

  // Without a start time the server would save midnight, so the form requires it.
  protected readonly form = form(signal({ date: '', startTime: '' }), (path) => {
    required(path.date, { message: 'Day is required.' });
    required(path.startTime, { message: 'Start time is required.' });
  });

  // The form starts from the current day and time each time it is opened. The server sends the
  // time with seconds ("09:30:00"); the field shows hours and minutes.
  protected start(): void {
    this.form().reset({
      date: this.currentDate(),
      startTime: this.currentStartTime().slice(0, 5),
    });
    this.openForm.emit();
  }

  // The page closes the form once the server accepts the change; after a refusal it stays open
  // with everything the user entered.
  protected submit(event: Event): void {
    event.preventDefault();
    if (!this.form().valid()) {
      this.form().markAsTouched();
      return;
    }
    const { date, startTime } = this.form().value();
    this.save.emit({ proposalId: this.proposalId(), date, startTime });
  }
}
