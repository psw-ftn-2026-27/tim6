import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  ActivityProposalDto,
  AvailableTourDto,
  FollowerDto,
  ProposeLocationDto,
  TripDto,
  TripInvitationDto,
} from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { FriendPicker } from '../../trip-authoring/friend-picker/friend-picker';
import { ActivityProposals, ProposalVoteError } from '../activity-proposals/activity-proposals';
import { LocationForm } from '../location-form/location-form';
import { PendingTripInvitations } from '../pending-trip-invitations/pending-trip-invitations';
import { TourPicker } from '../tour-picker/tour-picker';
import { TripMembers } from '../trip-members/trip-members';
import { TripReading } from '../trip-reading';

@Component({
  imports: [
    ActivityProposals,
    DatePipe,
    FriendPicker,
    GeographicMap,
    LocationForm,
    PendingTripInvitations,
    RouterLink,
    SocialMenu,
    TourPicker,
    TripMembers,
  ],
  selector: 'app-trip-detail',
  styleUrl: './trip-detail.scss',
  templateUrl: './trip-detail.html',
})
export class TripDetail {
  private readonly tripReading = inject(TripReading);
  private readonly router = inject(Router);
  protected readonly user = inject(Auth).user;

  readonly id = input.required<string>();

  // The server answers "not found" for a trip the user is not a member of, too.
  protected readonly trip = httpResource<TripDto>(() => `/api/social/trips/${this.id()}`);

  // At most one part for proposing is open; both use the map of the page.
  protected readonly openPart = signal<'tour' | 'location' | null>(null);
  protected readonly selectedTourId = signal<string | null>(null);
  protected readonly proposedPoint = signal<MapCoordinate | null>(null);

  protected readonly proposals = httpResource<ActivityProposalDto[]>(
    () => `/api/social/trips/${this.id()}/proposals`,
  );
  // Without an address nothing is requested: the tours are needed only while one is chosen.
  protected readonly availableTours = httpResource<AvailableTourDto[]>(() =>
    this.openPart() === 'tour' ? `/api/social/trips/${this.id()}/available-tours` : undefined,
  );
  protected readonly selectedTour = computed(() =>
    this.availableTours.hasValue()
      ? (this.availableTours.value().find((tour) => tour.tourId === this.selectedTourId()) ?? null)
      : null,
  );

  // The destination, the public key points of the tour chosen in the tour picker, and the point
  // chosen for a proposed location. The point is a pin of the page, so the page can remove it.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.trip.hasValue()) {
      return [];
    }
    const { latitude, longitude } = this.trip.value().destination;
    const keyPoints = this.selectedTour()?.keyPoints ?? [];
    const point = this.proposedPoint();
    return [{ latitude, longitude }, ...keyPoints, ...(point === null ? [] : [point])];
  });

  protected readonly isCreator = computed(
    () => this.trip.hasValue() && this.trip.value().ownerId === this.user()?.id,
  );
  // The server refuses invitations, proposals and votes for a trip that has ended; the end
  // date still belongs to it.
  protected readonly canPlan = computed(
    () => this.trip.hasValue() && this.trip.value().endDate >= localDate(new Date()),
  );
  protected readonly canInvite = computed(() => this.isCreator() && this.canPlan());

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

  protected readonly inviteOpen = signal(false);
  protected readonly selectedIds = signal<string[]>([]);
  protected readonly confirmingLeave = signal(false);
  protected readonly pending = signal(false);
  protected readonly inviteError = signal<string | null>(null);
  protected readonly leaveError = signal<string | null>(null);
  protected readonly proposeError = signal<string | null>(null);
  protected readonly voteError = signal<ProposalVoteError | null>(null);

  protected closePart(): void {
    this.openPart.set(null);
    this.selectedTourId.set(null);
    this.proposedPoint.set(null);
    this.proposeError.set(null);
  }

  protected selectTour(tourId: string): void {
    this.selectedTourId.set(tourId);
    this.proposeError.set(null);
  }

  protected async proposeTour(tourId: string): Promise<void> {
    this.pending.set(true);
    this.proposeError.set(null);
    try {
      await this.tripReading.proposeTour(this.id(), { tourId });
      this.closePart();
      this.proposals.reload();
    } catch (failure) {
      this.proposeError.set(serverMessage(failure, 'Could not propose the tour.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async proposeLocation(dto: ProposeLocationDto): Promise<void> {
    this.pending.set(true);
    this.proposeError.set(null);
    try {
      await this.tripReading.proposeLocation(this.id(), dto);
      this.closePart();
      this.proposals.reload();
    } catch (failure) {
      this.proposeError.set(serverMessage(failure, 'Could not propose the location.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async vote(proposalId: string): Promise<void> {
    this.pending.set(true);
    this.voteError.set(null);
    try {
      await this.tripReading.vote(this.id(), proposalId);
      this.proposals.reload();
    } catch (failure) {
      const message = serverMessage(failure, 'Could not save your vote.');
      this.voteError.set({ proposalId, message });
    } finally {
      this.pending.set(false);
    }
  }

  protected async withdrawVote(proposalId: string): Promise<void> {
    this.pending.set(true);
    this.voteError.set(null);
    try {
      await this.tripReading.withdrawVote(this.id(), proposalId);
      this.proposals.reload();
    } catch (failure) {
      const message = serverMessage(failure, 'Could not withdraw your vote.');
      this.voteError.set({ proposalId, message });
    } finally {
      this.pending.set(false);
    }
  }

  protected toggleInvite(): void {
    this.inviteOpen.update((open) => !open);
    this.inviteError.set(null);
  }

  protected async invite(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.inviteError.set(null);
    try {
      await this.tripReading.invite(this.id(), { inviteeIds: this.selectedIds() });
      this.selectedIds.set([]);
      this.inviteOpen.set(false);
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
