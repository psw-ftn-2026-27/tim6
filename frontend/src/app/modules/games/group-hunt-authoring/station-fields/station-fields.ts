import { Component, computed, input, output } from '@angular/core';
import { FieldTree, FormField, min, schema, validate } from '@angular/forms/signals';
import {
  GeographicMap,
  MapCircle,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import {
  ImageUpload,
  ImageUploadError,
  UploadedImage,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ClueDto, LocationDto, StationContentDto, StationDto } from '../../api/games-api-types';

// One place in the form that holds a photo: the station's photo or the photo of one clue. The key
// tells them apart while one is removed or its photo is still uploading.
export interface PhotoSlot {
  key: number;
  images: UploadedImage[];
  pendingFiles: File[];
  imageErrors: ImageUploadError[];
}

// One clue in the form: its text, or its photo in its own slot.
export interface StationClueEntry extends PhotoSlot {
  kind: 'text' | 'photo';
  text: string;
}

// A station while it is being entered. A draft station may lack its location, radius, photo and
// help clue; the server checks that they are all there when the hunt is published.
export interface StationInput {
  location: LocationDto | null;
  radiusInMeters: number | null;
  photo: PhotoSlot;
  clues: StationClueEntry[];
  helpClue: string;
}

export interface SlotFilesSelected {
  key: number;
  files: File[];
}

export interface SlotImageRemoved {
  key: number;
  reference: string;
}

export const stationSchema = schema<StationInput>((path) => {
  min(path.radiusInMeters, 1, { message: 'The radius is a positive number of meters.' });
  validate(path.radiusInMeters, ({ value }) => {
    const radius = value();
    return radius === null || Number.isInteger(radius)
      ? undefined
      : { kind: 'integer', message: 'The radius is a whole number of meters.' };
  });
});

export function emptySlot(key: number): PhotoSlot {
  return { key, images: [], pendingFiles: [], imageErrors: [] };
}

export function savedSlot(key: number, photo: string | null): PhotoSlot {
  return { ...emptySlot(key), images: photo === null ? [] : [{ reference: photo, fileKey: null }] };
}

// The form filled with a saved station; nextKey gives every photo slot its own key.
export function toStationInput(station: StationDto, nextKey: () => number): StationInput {
  return {
    location: station.location,
    radiusInMeters: station.radiusInMeters,
    photo: savedSlot(nextKey(), station.photo),
    clues: station.clues.map((clue) => ({
      ...savedSlot(nextKey(), clue.photo),
      kind: clue.photo === null ? 'text' : 'photo',
      text: clue.text ?? '',
    })),
    helpClue: station.helpClue?.text ?? '',
  };
}

export function toStationContentDto(value: StationInput): StationContentDto {
  const clues: ClueDto[] = value.clues.map((clue) =>
    clue.kind === 'text'
      ? { text: clue.text, photo: null }
      : { text: null, photo: clue.images[0]?.reference ?? null },
  );
  const helpClue = value.helpClue.trim();
  return {
    location: value.location,
    radiusInMeters: value.radiusInMeters,
    photo: value.photo.images[0]?.reference ?? null,
    clues,
    helpClue: helpClue === '' ? null : { text: helpClue, photo: null },
  };
}

// True while a clue has no text or no photo, so the page keeps its save button disabled.
export function cluesIncomplete(value: StationInput): boolean {
  return value.clues.some((clue) =>
    clue.kind === 'text' ? clue.text.trim() === '' : clue.images.length === 0,
  );
}

export function uploadPending(value: StationInput): boolean {
  return [value.photo, ...value.clues].some((slot) => slot.pendingFiles.length > 0);
}

// The fields of one station. The page keeps the Signal Form and passes its field tree here;
// uploading and deleting photos and the map click stay in the page, and this component only
// reports what the administrator did.
@Component({
  host: { class: 'stack' },
  imports: [FormField, GeographicMap, ImageUpload],
  selector: 'app-station-fields',
  styleUrl: './station-fields.scss',
  templateUrl: './station-fields.html',
})
export class StationFields {
  readonly fields = input.required<FieldTree<StationInput>>();
  // The hunt's largest group, which is the least number of clues a station needs to be published.
  readonly maxGroupSize = input.required<number>();
  readonly disabled = input(false);

  readonly locationSelected = output<MapCoordinate>();
  readonly filesSelected = output<SlotFilesSelected>();
  readonly imageRemoved = output<SlotImageRemoved>();
  readonly clueAdded = output();
  readonly clueRemoved = output<number>();

  protected readonly pins = computed<MapPin[]>(() => {
    const location = this.fields().location().value();
    return location === null ? [] : [location];
  });

  // The circle is drawn only while the location and a positive radius are both set.
  protected readonly circle = computed<MapCircle | null>(() => {
    const center = this.fields().location().value();
    const radius = this.fields().radiusInMeters().value();
    return center !== null && radius !== null && radius > 0
      ? { center, radiusMeters: radius }
      : null;
  });
}
