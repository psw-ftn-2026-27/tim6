import { Component, computed, input, output } from '@angular/core';
import { GeographicMap, MapCircle, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { StationDto, StationMoveDirection } from '../../api/games-api-types';

// One station of a hunt, in the order of its number. The actions are shown only while the hunt
// is a draft.
@Component({
  imports: [GeographicMap],
  selector: 'app-station-card',
  styleUrl: './station-card.scss',
  templateUrl: './station-card.html',
})
export class StationCard {
  readonly station = input.required<StationDto>();
  readonly editable = input(false);
  readonly isFirst = input(false);
  readonly isLast = input(false);
  readonly disabled = input(false);
  // The server's refusal of the last action clicked on this card.
  readonly error = input<string | null>(null);

  readonly edit = output<void>();
  readonly remove = output<void>();
  readonly move = output<StationMoveDirection>();

  protected readonly pins = computed<MapPin[]>(() => {
    const location = this.station().location;
    return location === null ? [] : [location];
  });

  protected readonly circle = computed<MapCircle | null>(() => {
    const { location, radiusInMeters } = this.station();
    return location === null || radiusInMeters === null
      ? null
      : { center: location, radiusMeters: radiusInMeters };
  });
}
