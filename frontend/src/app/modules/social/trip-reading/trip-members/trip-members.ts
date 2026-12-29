import { Component, input } from '@angular/core';
import { TripMemberDto } from '../../api/social-api-types';

@Component({
  selector: 'app-trip-members',
  styleUrl: './trip-members.scss',
  templateUrl: './trip-members.html',
})
export class TripMembers {
  readonly members = input.required<TripMemberDto[]>();
  readonly ownerId = input.required<string>();
}
