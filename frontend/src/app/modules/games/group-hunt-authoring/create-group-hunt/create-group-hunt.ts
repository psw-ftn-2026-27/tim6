import { Component, inject, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  EMPTY_GROUP_HUNT_DETAILS,
  GroupHuntDetailsFields,
  GroupHuntDetailsInput,
  groupHuntDetailsSchema,
  toGroupHuntDetailsDto,
} from '../group-hunt-details-fields/group-hunt-details-fields';
import { GroupHuntAuthoring } from '../group-hunt-authoring';

// The basic data of a new hunt. After saving, the hunt's own page opens, where its stations are added.
@Component({
  imports: [GroupHuntDetailsFields, RouterLink],
  selector: 'app-create-group-hunt',
  styleUrl: './create-group-hunt.scss',
  templateUrl: './create-group-hunt.html',
})
export class CreateGroupHunt {
  private readonly groupHuntAuthoring = inject(GroupHuntAuthoring);
  private readonly router = inject(Router);

  protected readonly detailsForm = form(
    signal<GroupHuntDetailsInput>({ ...EMPTY_GROUP_HUNT_DETAILS }),
    groupHuntDetailsSchema,
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected selectMeetingPoint(coordinate: MapCoordinate): void {
    this.detailsForm
      .meetingPoint()
      .value.set({ latitude: coordinate.latitude, longitude: coordinate.longitude });
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.detailsForm().valid()) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      const id = await this.groupHuntAuthoring.create(
        toGroupHuntDetailsDto(this.detailsForm().value()),
      );
      await this.router.navigate(['/games/group-hunts', id]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The group hunt was not saved.'));
    } finally {
      this.pending.set(false);
    }
  }
}
