import { DatePipe } from '@angular/common';
import { httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { TripDto } from '../../api/social-api-types';

@Component({
  imports: [DatePipe, GeographicMap, RouterLink],
  selector: 'app-trip-detail',
  styleUrl: './trip-detail.scss',
  templateUrl: './trip-detail.html',
})
export class TripDetail {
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
}
