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
  // The point clicked on the page's map; it is optional, so null means a location with a name only.
  readonly point = input<MapCoordinate | null>(null);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly propose = output<ProposeLocationDto>();
  readonly pointRemoved = output<void>();
  readonly closed = output<void>();

  protected readonly form = form(signal({ name: '' }), (path) => {
    required(path.name, { message: 'Name is required.' });
  });

  // The page closes the form once the server accepts the location; after a refusal it stays
  // open with everything the user entered.
  protected submit(event: Event): void {
    event.preventDefault();
    if (!this.form().valid()) {
      this.form().markAsTouched();
      return;
    }
    const point = this.point();
    this.propose.emit({
      name: this.form.name().value(),
      latitude: point?.latitude ?? null,
      longitude: point?.longitude ?? null,
    });
  }
}
