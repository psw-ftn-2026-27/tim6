import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { MyTripDto, ReceivedTripInvitationDto, TripScheduleDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { ReceivedTripInvitations } from '../received-trip-invitations/received-trip-invitations';
import { TripAuthoring } from '../trip-authoring';

const MAX_TRIP_DAYS = 30;

@Component({
  imports: [DatePipe, FormField, ReceivedTripInvitations, RouterLink, SocialMenu],
  selector: 'app-my-trips',
  styleUrl: './my-trips.scss',
  templateUrl: './my-trips.html',
})
export class MyTrips {
  private readonly tripAuthoring = inject(TripAuthoring);
  protected readonly auth = inject(Auth);

  protected readonly trips = httpResource<MyTripDto[]>(() => '/api/social/trips/mine');
  protected readonly invitations = httpResource<ReceivedTripInvitationDto[]>(
    () => '/api/social/trips/invitations',
  );

  protected readonly editingTripId = signal<string | null>(null);
  protected readonly confirmingTripId = signal<string | null>(null);
  protected readonly pending = signal(false);
  protected readonly invitationError = signal<string | null>(null);
  // Errors are shown in the card of the trip they belong to.
  protected readonly editError = signal<string | null>(null);
  protected readonly deleteError = signal<string | null>(null);

  protected readonly today = localDate(new Date());

  // Once a trip has started, its start date can no longer change (P11), so the page shows it
  // without letting it be edited. Before that, a new start cannot be in the past (P9). The end
  // cannot be before the start, before today, or beyond the longest trip (P3, P10, P12). The
  // calendars offer only such dates; the server still checks the rules.
  protected readonly originalStartDate = signal('');
  protected readonly started = computed(
    () => this.originalStartDate() !== '' && this.originalStartDate() <= this.today,
  );

  // The destination does not change after creation, so the edit form has no destination.
  // A typed date that breaks a rule is shown under its field at once.
  protected readonly editForm = form(signal({ name: '', startDate: '', endDate: '' }), (path) => {
    required(path.startDate, { message: 'Start date is required.' });
    required(path.endDate, { message: 'End date is required.' });
    validate(path.startDate, ({ value }) => {
      if (value() === '' || this.started() || value() >= this.today) {
        return null;
      }
      return { kind: 'startInPast', message: 'A new start date cannot be in the past.' };
    });
    validate(path.endDate, ({ value, valueOf }) => {
      const start = valueOf(path.startDate);
      if (value() === '') {
        return null;
      }
      if (value() < this.today) {
        return { kind: 'endInPast', message: 'End date cannot be in the past.' };
      }
      if (start !== '' && value() < start) {
        return { kind: 'endBeforeStart', message: 'End date cannot be before the start date.' };
      }
      const latest = latestEndDate(start);
      if (latest !== '' && value() > latest) {
        return { kind: 'tripTooLong', message: `A trip can last at most ${MAX_TRIP_DAYS} days.` };
      }
      return null;
    });
  });

  protected readonly earliestEndDate = computed(() => {
    const start = this.editForm.startDate().value();
    return start > this.today ? start : this.today;
  });
  protected readonly latestEndDate = computed(() =>
    latestEndDate(this.editForm.startDate().value()),
  );

  // Saving new dates removes the activities outside them from the schedule, so the form lists
  // those activities before the save. The schedule is read only while a trip is being edited.
  protected readonly schedule = httpResource<TripScheduleDto>(() => {
    const tripId = this.editingTripId();
    return tripId === null ? undefined : `/api/social/trips/${tripId}/schedule`;
  });
  protected readonly activitiesOutsideDates = computed(() => {
    const { startDate, endDate } = this.editForm().value();
    if (!this.schedule.hasValue() || !this.editForm().valid()) {
      return [];
    }
    return this.schedule
      .value()
      .scheduledActivities.filter(
        (activity) => activity.date < startDate || activity.date > endDate,
      );
  });

  protected async acceptInvitation(tripId: string): Promise<void> {
    this.pending.set(true);
    this.invitationError.set(null);
    try {
      await this.tripAuthoring.acceptInvitation(tripId);
      this.trips.reload();
    } catch (failure) {
      this.invitationError.set(serverMessage(failure, 'Could not accept the invitation.'));
    } finally {
      // After a failure the invitation may be gone (a deleted trip), so the list is re-read either way.
      this.invitations.reload();
      this.pending.set(false);
    }
  }

  protected async declineInvitation(tripId: string): Promise<void> {
    this.pending.set(true);
    this.invitationError.set(null);
    try {
      await this.tripAuthoring.declineInvitation(tripId);
    } catch (failure) {
      this.invitationError.set(serverMessage(failure, 'Could not decline the invitation.'));
    } finally {
      this.invitations.reload();
      this.pending.set(false);
    }
  }

  protected startEdit(trip: MyTripDto): void {
    this.cancelDelete();
    this.editError.set(null);
    this.editingTripId.set(trip.id);
    this.originalStartDate.set(trip.startDate);
    this.editForm().reset({
      name: trip.name ?? '',
      startDate: trip.startDate,
      endDate: trip.endDate,
    });
  }

  protected cancelEdit(): void {
    this.editingTripId.set(null);
    this.editError.set(null);
  }

  protected async save(event: Event, trip: MyTripDto): Promise<void> {
    event.preventDefault();
    if (!this.editForm().valid()) {
      this.editForm().markAsTouched();
      return;
    }
    this.pending.set(true);
    this.editError.set(null);
    try {
      await this.tripAuthoring.update(trip.id, this.editForm().value());
      this.cancelEdit();
      this.trips.reload();
    } catch (failure) {
      // The form stays open with the entered values.
      this.editError.set(serverMessage(failure, 'Could not update the trip.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected startDelete(tripId: string): void {
    this.cancelEdit();
    this.deleteError.set(null);
    this.confirmingTripId.set(tripId);
  }

  protected cancelDelete(): void {
    this.confirmingTripId.set(null);
    this.deleteError.set(null);
  }

  protected async remove(trip: MyTripDto): Promise<void> {
    this.pending.set(true);
    this.deleteError.set(null);
    try {
      await this.tripAuthoring.delete(trip.id);
      this.confirmingTripId.set(null);
      this.trips.reload();
    } catch (failure) {
      this.deleteError.set(serverMessage(failure, 'Could not delete the trip.'));
    } finally {
      this.pending.set(false);
    }
  }
}

function localDate(value: Date): string {
  const year = value.getFullYear();
  const month = String(value.getMonth() + 1).padStart(2, '0');
  const day = String(value.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

// The last end date a trip with this start can have (P12): both days belong to the trip. Empty
// without a valid start. Counted in UTC, so a change of the clocks cannot shift the day.
function latestEndDate(startDate: string): string {
  const day = new Date(`${startDate}T00:00:00Z`);
  if (Number.isNaN(day.getTime())) {
    return '';
  }
  day.setUTCDate(day.getUTCDate() + MAX_TRIP_DAYS - 1);
  return day.toISOString().slice(0, 10);
}
