import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormField, form, pattern, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { CoordinatesDto } from '../../../../shared/api/coordinates-dto';
import { ExplorerPositioning } from '../../../../shared/explorer-positioning/explorer-positioning';
import {
  GeographicMap,
  MapCircle,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import {
  ImageUploadError,
  UploadedImage,
  fileKey,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ImageUploading } from '../../../../shared/image-uploading/image-uploading';
import { serverMessage } from '../../../../shared/util/server-message';
import { ClueDto, SpotCategory } from '../../api/games-api-types';
import {
  ClueEntry,
  SpotContentFields,
  cluesIncomplete,
} from '../spot-content-fields/spot-content-fields';
import { SpotSuggesting } from '../spot-suggesting';

// The circle around the explorer is only a help; the server checks the 50 m rule.
const PRESENCE_RADIUS_METERS = 50;

// The map has one click mode at a time: moving the explorer or picking the spot.
type MapMode = 'move' | 'pick';

@Component({
  host: { '(window:pagehide)': 'onPageHide()' },
  imports: [FormField, GeographicMap, RouterLink, SpotContentFields],
  selector: 'app-suggest-spot',
  styleUrl: './suggest-spot.scss',
  templateUrl: './suggest-spot.html',
})
export class SuggestSpot {
  private readonly spotSuggesting = inject(SpotSuggesting);
  private readonly imageUploading = inject(ImageUploading);
  private readonly explorerPositioning = inject(ExplorerPositioning);
  private readonly router = inject(Router);

  // The server answers 204 with no body when the explorer has no position yet; the value is then null.
  protected readonly position = httpResource<CoordinatesDto | null>(
    () => '/api/shared/positions/mine',
  );
  // While the read is pending or failed, there is no marker.
  protected readonly explorerPosition = computed(() =>
    this.position.hasValue() ? this.position.value() : null,
  );
  protected readonly loadError = computed(() =>
    this.position.error()
      ? serverMessage(this.position.error(), 'Your position could not be loaded.')
      : null,
  );
  protected readonly moving = signal(false);
  protected readonly moveError = signal<string | null>(null);

  protected readonly mapMode = signal<MapMode>('move');
  // The spot is where the explorer stands until they pick another place on the map.
  protected readonly pickedLocation = signal<MapCoordinate | null>(null);
  protected readonly spotLocation = computed(
    () => this.pickedLocation() ?? this.explorerPosition(),
  );
  protected readonly spotPins = computed<MapPin[]>(() => {
    const location = this.spotLocation();
    return location === null ? [] : [location];
  });
  protected readonly circle = computed<MapCircle | null>(() => {
    const center = this.explorerPosition();
    return center === null ? null : { center, radiusMeters: PRESENCE_RADIUS_METERS };
  });

  protected readonly spotForm = form(
    signal<{ name: string; description: string; category: SpotCategory | ''; clues: ClueEntry[] }>({
      name: '',
      description: '',
      category: '',
      clues: [],
    }),
    (path) => {
      // required rejects only an empty value; pattern also rejects one made of spaces only,
      // as the server does. pattern skips an empty value, so only one message shows.
      required(path.name, { message: 'Name is required.' });
      pattern(path.name, /\S/, { message: 'Name is required.' });
      required(path.description, { message: 'Description is required.' });
      pattern(path.description, /\S/, { message: 'Description is required.' });
      required(path.category, { message: 'Category is required.' });
    },
  );

  // Keys are never reused, so an upload that finishes after its clue is gone finds nothing.
  private nextKey = 0;

  protected readonly cluesIncomplete = computed(() =>
    cluesIncomplete(this.spotForm.clues().value()),
  );

  // The spot's photo section. On a create form every photo in the list was uploaded from it.
  protected readonly photos = signal<UploadedImage[]>([]);
  protected readonly pendingPhotos = signal<File[]>([]);
  protected readonly photoErrors = signal<ImageUploadError[]>([]);

  protected readonly uploadPending = computed(
    () =>
      this.pendingPhotos().length > 0 ||
      this.spotForm
        .clues()
        .value()
        .some((clue) => clue.pendingFiles.length > 0),
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // References uploaded from this form and not saved yet: the spot's photos and the clues' photos.
  private uploaded: string[] = [];

  constructor() {
    // Photos uploaded but never saved are deleted when the page is left.
    inject(DestroyRef).onDestroy(() => this.imageUploading.deleteAll(this.uploaded, false));
  }

  protected onPageHide(): void {
    this.imageUploading.deleteAll(this.uploaded, true);
  }

  protected async onExplorerMoved(coordinates: MapCoordinate): Promise<void> {
    // A click while saving is ignored, so two saves are never sent at once.
    if (this.moving()) {
      return;
    }

    this.moving.set(true);
    this.moveError.set(null);
    try {
      await this.explorerPositioning.move(coordinates);
      this.position.reload();
    } catch (failure) {
      this.moveError.set(serverMessage(failure, 'Your position could not be saved.'));
    } finally {
      this.moving.set(false);
    }
  }

  protected async uploadPhotos(files: File[]): Promise<void> {
    this.photoErrors.set([]);
    for (const file of files) {
      this.pendingPhotos.update((list) => [...list, file]);
      try {
        const reference = await this.imageUploading.upload(file);
        this.uploaded.push(reference);
        this.photos.update((list) => [...list, { reference, fileKey: fileKey(file) }]);
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not upload the photo.');
        this.photoErrors.update((list) => [...list, { fileName: file.name, reason }]);
      } finally {
        this.pendingPhotos.update((list) => list.filter((pendingFile) => pendingFile !== file));
      }
    }
  }

  protected async removePhoto(reference: string): Promise<void> {
    this.photoErrors.set([]);
    try {
      await this.imageUploading.delete(reference);
      this.uploaded = this.uploaded.filter((uploaded) => uploaded !== reference);
      this.photos.update((list) => list.filter((image) => image.reference !== reference));
    } catch (failure) {
      const reason = serverMessage(failure, 'Could not delete the photo.');
      this.photoErrors.set([{ fileName: 'Photo', reason }]);
    }
  }

  protected addClue(): void {
    this.spotForm.clues().value.update((clues) => [
      ...clues,
      {
        key: this.nextKey++,
        kind: 'text',
        text: '',
        images: [],
        pendingFiles: [],
        imageErrors: [],
      },
    ]);
  }

  // The clue's photo uploaded in this form is deleted at once.
  protected removeClue(key: number): void {
    const clue = this.spotForm
      .clues()
      .value()
      .find((candidate) => candidate.key === key);
    if (clue === undefined) {
      return;
    }
    const references = clue.images.map((image) => image.reference);
    this.imageUploading.deleteAll(references, false);
    this.uploaded = this.uploaded.filter((reference) => !references.includes(reference));
    this.spotForm
      .clues()
      .value.update((clues) => clues.filter((candidate) => candidate.key !== key));
  }

  protected async uploadCluePhoto(key: number, files: File[]): Promise<void> {
    this.updateClue(key, (clue) => ({ ...clue, imageErrors: [] }));
    for (const file of files) {
      this.updateClue(key, (clue) => ({ ...clue, pendingFiles: [...clue.pendingFiles, file] }));
      try {
        const reference = await this.imageUploading.upload(file);
        // The clue was removed while its photo uploaded, so nothing will save it.
        if (
          !this.spotForm
            .clues()
            .value()
            .some((clue) => clue.key === key)
        ) {
          this.imageUploading.deleteAll([reference], false);
          continue;
        }
        this.uploaded.push(reference);
        this.updateClue(key, (clue) => ({
          ...clue,
          images: [...clue.images, { reference, fileKey: fileKey(file) }],
        }));
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not upload the photo.');
        this.updateClue(key, (clue) => ({
          ...clue,
          imageErrors: [...clue.imageErrors, { fileName: file.name, reason }],
        }));
      } finally {
        this.updateClue(key, (clue) => ({
          ...clue,
          pendingFiles: clue.pendingFiles.filter((pendingFile) => pendingFile !== file),
        }));
      }
    }
  }

  protected async removeCluePhoto(key: number, reference: string): Promise<void> {
    this.updateClue(key, (clue) => ({ ...clue, imageErrors: [] }));
    try {
      await this.imageUploading.delete(reference);
      this.uploaded = this.uploaded.filter((uploaded) => uploaded !== reference);
      this.updateClue(key, (clue) => ({
        ...clue,
        images: clue.images.filter((image) => image.reference !== reference),
      }));
    } catch (failure) {
      const reason = serverMessage(failure, 'Could not delete the photo.');
      this.updateClue(key, (clue) => ({ ...clue, imageErrors: [{ fileName: 'Photo', reason }] }));
    }
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const position = this.explorerPosition();
    const location = this.spotLocation();
    const value = this.spotForm().value();
    if (position === null || location === null || value.category === '') {
      return;
    }
    const clues: ClueDto[] = value.clues.map((clue) =>
      clue.kind === 'text'
        ? { text: clue.text, photo: null }
        : { text: null, photo: clue.images[0]?.reference ?? null },
    );

    this.pending.set(true);
    this.error.set(null);
    try {
      await this.spotSuggesting.suggest({
        name: value.name,
        description: value.description,
        category: value.category,
        location: { latitude: location.latitude, longitude: location.longitude },
        photos: this.photos().map((image) => image.reference),
        clues,
        position: { latitude: position.latitude, longitude: position.longitude },
      });
      // The photos are saved now, so leaving the page must not delete them. A photo of a clue
      // switched to text is not saved, so it is deleted.
      const saved = [
        ...this.photos().map((image) => image.reference),
        ...clues.map((clue) => clue.photo).filter((photo) => photo !== null),
      ];
      this.imageUploading.deleteAll(
        this.uploaded.filter((reference) => !saved.includes(reference)),
        false,
      );
      this.uploaded = [];
      await this.router.navigate(['/games/hidden-spots']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The spot could not be suggested.'));
    } finally {
      this.pending.set(false);
    }
  }

  private updateClue(key: number, change: (clue: ClueEntry) => ClueEntry): void {
    this.spotForm
      .clues()
      .value.update((clues) => clues.map((clue) => (clue.key === key ? change(clue) : clue)));
  }
}
