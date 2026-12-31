import { Component, input, output } from '@angular/core';
import { FieldTree } from '@angular/forms/signals';
import { MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import {
  SlotFilesSelected,
  SlotImageRemoved,
  StationFields,
  StationInput,
} from '../station-fields/station-fields';

// The form of one station with its heading, the server's refusal and the Save and Cancel buttons.
// The page shows it below "Add station" for a new station and in place of the card of the station
// being edited; it keeps the Signal Form and runs the commands, and this component only reports
// what the administrator did.
@Component({
  imports: [StationFields],
  selector: 'app-station-form',
  templateUrl: './station-form.html',
})
export class StationForm {
  readonly fields = input.required<FieldTree<StationInput>>();
  readonly maxGroupSize = input.required<number>();
  // True while a new station is entered, false while a saved one is edited.
  readonly isNew = input.required<boolean>();
  readonly error = input<string | null>(null);
  readonly pending = input(false);
  readonly saveDisabled = input(false);

  readonly save = output<Event>();
  readonly cancelStation = output<void>();
  readonly locationSelected = output<MapCoordinate>();
  readonly filesSelected = output<SlotFilesSelected>();
  readonly imageRemoved = output<SlotImageRemoved>();
  readonly clueAdded = output();
  readonly clueRemoved = output<number>();
}
