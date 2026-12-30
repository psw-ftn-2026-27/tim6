import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { ScheduleActivityDto, TripScheduleDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { ActivityRemoveError, ScheduleCalendar } from '../schedule-calendar/schedule-calendar';
import { TripScheduling } from '../trip-scheduling';
import { UnscheduledProposals } from '../unscheduled-proposals/unscheduled-proposals';

@Component({
  imports: [
    DatePipe,
    GeographicMap,
    RouterLink,
    ScheduleCalendar,
    SocialMenu,
    UnscheduledProposals,
  ],
  selector: 'app-trip-schedule',
  styleUrl: './trip-schedule.scss',
  templateUrl: './trip-schedule.html',
})
export class TripSchedule {
  private readonly tripScheduling = inject(TripScheduling);
  protected readonly auth = inject(Auth);

  readonly id = input.required<string>();

  // The server answers "not found" for a trip the user is not a member of, too.
  protected readonly schedule = httpResource<TripScheduleDto>(
    () => `/api/social/trips/${this.id()}/schedule`,
  );

  // The server refuses changes for a trip that has ended; the end date still belongs to it.
  protected readonly canEdit = computed(
    () => this.schedule.hasValue() && this.schedule.value().endDate >= localDate(new Date()),
  );

  // At most one form is open, for a proposal in the list or an activity in the calendar.
  protected readonly openProposalId = signal<string | null>(null);
  protected readonly pending = signal(false);
  protected readonly formError = signal<string | null>(null);
  protected readonly removeError = signal<ActivityRemoveError | null>(null);

  // The map draws every pin the same, so the user chooses which activities it shows.
  protected readonly mapFilter = signal<'all' | 'proposed' | 'scheduled'>('all');
  private readonly scheduledOnMap = computed(() =>
    this.schedule.hasValue() && this.mapFilter() !== 'proposed'
      ? this.schedule.value().scheduledActivities
      : [],
  );
  private readonly proposedOnMap = computed(() =>
    this.schedule.hasValue() && this.mapFilter() !== 'scheduled'
      ? this.schedule.value().unscheduledProposals
      : [],
  );
  // An activity without a point on the map has no pin.
  protected readonly pins = computed(() => {
    const pins: MapPin[] = [];
    for (const activity of [...this.scheduledOnMap(), ...this.proposedOnMap()]) {
      const { proposalId, latitude, longitude } = activity;
      if (latitude !== null && longitude !== null) {
        pins.push({ id: proposalId, latitude, longitude });
      }
    }
    return pins;
  });

  // Without pins the map would show the whole world, so it shows the destination instead. With
  // pins there is no center, and the map fits its view to them.
  protected readonly mapCenter = computed(() =>
    this.schedule.hasValue() && this.pins().length === 0 ? this.schedule.value().destination : null,
  );

  // The activity of the clicked pin is in one of the two lists, or in none while it is hidden.
  protected readonly selectedPinId = signal<string | null>(null);
  protected readonly selectedScheduled = computed(
    () =>
      this.scheduledOnMap().find((activity) => activity.proposalId === this.selectedPinId()) ??
      null,
  );
  protected readonly selectedProposed = computed(
    () =>
      this.proposedOnMap().find((proposal) => proposal.proposalId === this.selectedPinId()) ?? null,
  );

  protected openForm(proposalId: string): void {
    this.openProposalId.set(proposalId);
    this.formError.set(null);
    this.removeError.set(null);
  }

  protected closeForm(): void {
    this.openProposalId.set(null);
    this.formError.set(null);
  }

  protected async scheduleActivity(dto: ScheduleActivityDto): Promise<void> {
    this.pending.set(true);
    this.formError.set(null);
    try {
      await this.tripScheduling.schedule(this.id(), dto);
      this.closeForm();
      this.schedule.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not schedule the activity.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async moveActivity(dto: ScheduleActivityDto): Promise<void> {
    this.pending.set(true);
    this.formError.set(null);
    try {
      const { proposalId, date, startTime } = dto;
      await this.tripScheduling.move(this.id(), proposalId, { date, startTime });
      this.closeForm();
      this.schedule.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Could not move the activity.'));
    } finally {
      this.pending.set(false);
    }
  }

  // An open form is closed first: a removed activity returns to the list of proposals, where
  // its form would otherwise appear open.
  protected async removeActivity(proposalId: string): Promise<void> {
    this.closeForm();
    this.pending.set(true);
    this.removeError.set(null);
    try {
      await this.tripScheduling.remove(this.id(), proposalId);
      this.schedule.reload();
    } catch (failure) {
      const message = serverMessage(failure, 'Could not remove the activity.');
      this.removeError.set({ proposalId, message });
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
