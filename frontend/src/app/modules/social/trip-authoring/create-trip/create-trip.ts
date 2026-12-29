import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { GeographicMap, MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowerDto } from '../../api/social-api-types';
import { FriendPicker } from '../friend-picker/friend-picker';
import { TripAuthoring } from '../trip-authoring';

@Component({
  imports: [FormField, FriendPicker, GeographicMap, RouterLink],
  selector: 'app-create-trip',
  styleUrl: './create-trip.scss',
  templateUrl: './create-trip.html',
})
export class CreateTrip {
  private readonly tripAuthoring = inject(TripAuthoring);
  private readonly router = inject(Router);

  // The calendar offers no start before today and no end before the start; the server still
  // checks both rules (P3, P4).
  protected readonly today = localDate(new Date());

  // The name is optional. A typed date that breaks a rule is shown under its field at once.
  protected readonly form = form(
    signal({ name: '', destinationName: '', startDate: '', endDate: '' }),
    (path) => {
      required(path.destinationName, { message: 'Destination name is required.' });
      required(path.startDate, { message: 'Start date is required.' });
      required(path.endDate, { message: 'End date is required.' });
      validate(path.startDate, ({ value }) => {
        if (value() === '' || value() >= this.today) {
          return null;
        }
        return { kind: 'startInPast', message: 'Start date cannot be in the past.' };
      });
      validate(path.endDate, ({ value, valueOf }) => {
        const start = valueOf(path.startDate);
        if (value() === '' || start === '' || value() >= start) {
          return null;
        }
        return { kind: 'endBeforeStart', message: 'End date cannot be before the start date.' };
      });
    },
  );

  // The point clicked on the map is the destination's location; its name is typed by hand.
  protected readonly location = signal<MapCoordinate | null>(null);
  protected readonly locationMissing = signal(false);

  // Inviting friends is optional; the trip and its invitations are saved together.
  protected readonly followers = httpResource<FollowerDto[]>(() => '/api/social/follows/followers');
  protected readonly inviteeIds = signal<string[]>([]);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const location = this.location();
    this.locationMissing.set(location === null);
    if (!this.form().valid() || location === null) {
      this.form().markAsTouched();
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      const value = this.form().value();
      await this.tripAuthoring.create({
        name: value.name,
        destination: {
          name: value.destinationName,
          latitude: location.latitude,
          longitude: location.longitude,
        },
        startDate: value.startDate,
        endDate: value.endDate,
        inviteeIds: this.inviteeIds(),
      });
      await this.router.navigate(['/social/trips']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Could not create the trip.'));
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
