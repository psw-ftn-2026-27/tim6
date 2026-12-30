import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, required, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { GeographicMap, MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { FollowerDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { FriendPicker } from '../friend-picker/friend-picker';
import { TripAuthoring } from '../trip-authoring';

const MAX_TRIP_DAYS = 30;

@Component({
  imports: [FormField, FriendPicker, GeographicMap, RouterLink, SocialMenu],
  selector: 'app-create-trip',
  styleUrl: './create-trip.scss',
  templateUrl: './create-trip.html',
})
export class CreateTrip {
  private readonly tripAuthoring = inject(TripAuthoring);
  private readonly router = inject(Router);
  protected readonly auth = inject(Auth);

  // The calendar offers no start before today and no end before the start or beyond the
  // longest trip; the server still checks the rules (P3, P4, P12).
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
        if (value() === '' || start === '') {
          return null;
        }
        if (value() < start) {
          return { kind: 'endBeforeStart', message: 'End date cannot be before the start date.' };
        }
        const latest = latestEndDate(start);
        if (latest !== '' && value() > latest) {
          return { kind: 'tripTooLong', message: `A trip can last at most ${MAX_TRIP_DAYS} days.` };
        }
        return null;
      });
    },
  );

  protected readonly latestEndDate = computed(() => latestEndDate(this.form.startDate().value()));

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

// The last end date a trip with this start can have (P12): both days belong to the trip. Empty
// without a valid start. Counted in UTC, so a change of the clocks cannot shift the day.
function latestEndDate(startDate: string): string {
  const day = new Date(`${startDate}T00:00:00Z`);
  if (Number.isNaN(day.getTime())) {
    return '';
  }
  day.setUTCDate(day.getUTCDate() + MAX_TRIP_DAYS - 1);
  return day.toISOString().slice(0, 10);
}
