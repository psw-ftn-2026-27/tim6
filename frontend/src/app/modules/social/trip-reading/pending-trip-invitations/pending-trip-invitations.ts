import { DatePipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { TripInvitationDto } from '../../api/social-api-types';

@Component({
  imports: [DatePipe],
  selector: 'app-pending-trip-invitations',
  styleUrl: './pending-trip-invitations.scss',
  templateUrl: './pending-trip-invitations.html',
})
export class PendingTripInvitations {
  readonly invitations = input.required<TripInvitationDto[]>();
  readonly loading = input(false);
  readonly failed = input(false);
}
