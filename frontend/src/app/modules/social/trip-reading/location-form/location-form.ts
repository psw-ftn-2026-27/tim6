import { Component, input, output, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { ProposeLocationDto } from '../../api/social-api-types';

@Component({
  imports: [FormField],
  selector: 'app-location-form',
  styleUrl: './location-form.scss',
  templateUrl: './location-form.html',
})
export class LocationForm {
  // The point clicked on the page's map; null until the user chooses one.
  readonly point = input<MapCoordinate | null>(null);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly propose = output<ProposeLocationDto>();
  readonly closed = output<void>();

  protected readonly form = form(signal({ name: '' }), (path) => {
    required(path.name, { message: 'Name is required.' });
  });
  protected readonly pointMissing = signal(false);

  // The page closes the form once the server accepts the location; after a refusal it stays
  // open with everything the user entered.
  protected submit(event: Event): void {
    event.preventDefault();
    const point = this.point();
    this.pointMissing.set(point === null);
    if (!this.form().valid() || point === null) {
      this.form().markAsTouched();
      return;
    }
    this.propose.emit({
      name: this.form.name().value(),
      latitude: point.latitude,
      longitude: point.longitude,
    });
  }
}
