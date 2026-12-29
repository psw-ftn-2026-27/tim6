import { Component, computed, input, output } from '@angular/core';
import { FollowerDto } from '../../api/social-api-types';

@Component({
  selector: 'app-friend-picker',
  styleUrl: './friend-picker.scss',
  templateUrl: './friend-picker.html',
})
export class FriendPicker {
  readonly legend = input.required<string>();
  readonly followers = input.required<FollowerDto[]>();
  readonly selectedIds = input.required<string[]>();
  // Friends who are not offered, for example the members of the trip.
  readonly excludedIds = input<string[]>([]);
  readonly loading = input(false);
  readonly failed = input(false);

  readonly selectionChanged = output<string[]>();

  // A friend is a follower whom the user follows back.
  protected readonly friends = computed(() =>
    this.followers().filter((follower) => follower.isFollowedBack),
  );
  protected readonly availableFriends = computed(() =>
    this.friends().filter((friend) => !this.excludedIds().includes(friend.userId)),
  );

  // A checkbox is not typed text: the component reads "checked" from the event's target.
  protected toggle(friendId: string, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    const otherIds = this.selectedIds().filter((id) => id !== friendId);
    this.selectionChanged.emit(checked ? [...otherIds, friendId] : otherIds);
  }
}
