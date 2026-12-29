import { DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { ReceivedTripInvitationDto } from '../../api/social-api-types';

@Component({
  imports: [DatePipe],
  selector: 'app-received-trip-invitations',
  styleUrl: './received-trip-invitations.scss',
  templateUrl: './received-trip-invitations.html',
})
export class ReceivedTripInvitations {
  readonly invitations = input.required<ReceivedTripInvitationDto[]>();
  readonly loading = input(false);
  readonly failed = input(false);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  // Both carry the id of the trip.
  readonly accept = output<string>();
  readonly decline = output<string>();
}
