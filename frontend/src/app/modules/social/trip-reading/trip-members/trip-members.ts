import { Component, computed, input } from '@angular/core';
import { TripMemberDto } from '../../api/social-api-types';

@Component({
  selector: 'app-trip-members',
  styleUrl: './trip-members.scss',
  templateUrl: './trip-members.html',
})
export class TripMembers {
  readonly members = input.required<TripMemberDto[]>();
  readonly ownerId = input.required<string>();

  // The creator comes first; the others keep the order in which the server returns them.
  protected readonly creatorFirst = computed(() => [
    ...this.members().filter((member) => member.userId === this.ownerId()),
    ...this.members().filter((member) => member.userId !== this.ownerId()),
  ]);
}
