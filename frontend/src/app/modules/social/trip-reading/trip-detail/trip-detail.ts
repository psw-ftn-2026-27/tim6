import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowerDto, TripDto, TripInvitationDto } from '../../api/social-api-types';
import { FriendPicker } from '../../trip-authoring/friend-picker/friend-picker';
import { PendingTripInvitations } from '../pending-trip-invitations/pending-trip-invitations';
import { TripMembers } from '../trip-members/trip-members';
import { TripReading } from '../trip-reading';

@Component({
  imports: [DatePipe, FriendPicker, GeographicMap, PendingTripInvitations, RouterLink, TripMembers],
  selector: 'app-trip-detail',
  styleUrl: './trip-detail.scss',
  templateUrl: './trip-detail.html',
})
export class TripDetail {
  private readonly tripReading = inject(TripReading);
  private readonly router = inject(Router);
  private readonly user = inject(Auth).user;

  readonly id = input.required<string>();

  // The server answers "not found" for a trip the user is not a member of, too.
  protected readonly trip = httpResource<TripDto>(() => `/api/social/trips/${this.id()}`);

  protected readonly pins = computed<MapPin[]>(() =>
    this.trip.hasValue()
      ? [
          {
            latitude: this.trip.value().destination.latitude,
            longitude: this.trip.value().destination.longitude,
          },
        ]
      : [],
  );

  protected readonly isCreator = computed(
    () => this.trip.hasValue() && this.trip.value().ownerId === this.user()?.id,
  );
  // The server refuses invitations to a trip that has ended; the end date still belongs to it.
  protected readonly canInvite = computed(
    () =>
      this.isCreator() &&
      this.trip.hasValue() &&
      this.trip.value().endDate >= localDate(new Date()),
  );

  // Without an address nothing is requested: only the creator may read the pending invitations,
  // and friends are needed only for the invite form.
  protected readonly invitations = httpResource<TripInvitationDto[]>(() =>
    this.isCreator() ? `/api/social/trips/${this.id()}/invitations` : undefined,
  );
  protected readonly followers = httpResource<FollowerDto[]>(() =>
    this.canInvite() ? '/api/social/follows/followers' : undefined,
  );

  // Members and users with a pending invitation cannot be invited (P3).
  protected readonly excludedIds = computed(() => {
    const members = this.trip.hasValue() ? this.trip.value().members : [];
    const invitations = this.invitations.hasValue() ? this.invitations.value() : [];
    return [...members, ...invitations].map((person) => person.userId);
  });

  protected readonly selectedIds = signal<string[]>([]);
  protected readonly confirmingLeave = signal(false);
  protected readonly pending = signal(false);
  protected readonly inviteError = signal<string | null>(null);
  protected readonly leaveError = signal<string | null>(null);

  protected async invite(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.inviteError.set(null);
    try {
      await this.tripReading.invite(this.id(), { inviteeIds: this.selectedIds() });
      this.selectedIds.set([]);
      this.invitations.reload();
    } catch (failure) {
      // The selection stays, so the creator can correct it and try again.
      this.inviteError.set(serverMessage(failure, 'Could not send the invitations.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected cancelLeave(): void {
    this.confirmingLeave.set(false);
    this.leaveError.set(null);
  }

  protected async leave(): Promise<void> {
    this.pending.set(true);
    this.leaveError.set(null);
    try {
      await this.tripReading.leave(this.id());
      await this.router.navigate(['/social/trips']);
    } catch (failure) {
      this.leaveError.set(serverMessage(failure, 'Could not leave the trip.'));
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
