import { DatePipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { GroupHuntDto } from '../../api/games-api-types';

// The basic data of a hunt on its page. A draft also offers "Edit details" and "Publish", which
// asks for confirmation first.
@Component({
  imports: [DatePipe, GeographicMap],
  selector: 'app-group-hunt-overview',
  styleUrl: './group-hunt-overview.scss',
  templateUrl: './group-hunt-overview.html',
})
export class GroupHuntOverview {
  readonly hunt = input.required<GroupHuntDto>();
  readonly confirmingPublish = input(false);
  readonly disabled = input(false);
  // The server's refusal of "Publish", which says what is missing.
  readonly error = input<string | null>(null);

  readonly editDetails = output<void>();
  readonly startPublish = output<void>();
  readonly confirmPublish = output<void>();
  readonly cancelPublish = output<void>();

  protected readonly pins = computed<MapPin[]>(() => {
    const meetingPoint = this.hunt().meetingPoint;
    return meetingPoint === null ? [] : [meetingPoint];
  });
}
