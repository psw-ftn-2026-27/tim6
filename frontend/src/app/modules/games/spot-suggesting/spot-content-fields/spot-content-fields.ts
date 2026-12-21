import { Component, computed, input, output } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';
import {
  ImageUpload,
  ImageUploadError,
  UploadedImage,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ClueDto } from '../../api/games-api-types';

// The limits only disable buttons and show hints; the server checks the rules.
export const MAX_SPOT_PHOTOS = 3;
const MAX_CLUES = 6;

// One clue in the form: its text, or its photo with the photo's own upload section. The key
// tells the clues apart while one is removed or its photo is still uploading.
export interface ClueEntry {
  key: number;
  kind: 'text' | 'photo';
  text: string;
  images: UploadedImage[];
  pendingFiles: File[];
  imageErrors: ImageUploadError[];
}

export interface CluePhotosSelected {
  key: number;
  files: File[];
}

export interface CluePhotoRemoved {
  key: number;
  reference: string;
}

// True while a clue has no text or no photo, so the page keeps its save button disabled.
export function cluesIncomplete(clues: ClueEntry[]): boolean {
  return clues.some((clue) =>
    clue.kind === 'text' ? clue.text.trim() === '' : clue.images.length === 0,
  );
}

// An empty text clue, added by "Add clue".
export function newClue(key: number): ClueEntry {
  return { key, kind: 'text', text: '', images: [], pendingFiles: [], imageErrors: [] };
}

// A clue saved on the server, as the edit form shows it. Its photo was not uploaded in the form.
export function savedClue(key: number, clue: ClueDto): ClueEntry {
  return {
    key,
    kind: clue.photo === null ? 'text' : 'photo',
    text: clue.text ?? '',
    images: clue.photo === null ? [] : [{ reference: clue.photo, fileKey: null }],
    pendingFiles: [],
    imageErrors: [],
  };
}

// The clues with the one under the key changed and the others as they were.
export function replaceClue(
  clues: ClueEntry[],
  key: number,
  change: (clue: ClueEntry) => ClueEntry,
): ClueEntry[] {
  return clues.map((clue) => (clue.key === key ? change(clue) : clue));
}

// The clues as the server takes them: a text clue keeps only its text, a photo clue only its photo.
export function clueDtos(clues: ClueEntry[]): ClueDto[] {
  return clues.map((clue) =>
    clue.kind === 'text'
      ? { text: clue.text, photo: null }
      : { text: null, photo: clue.images[0]?.reference ?? null },
  );
}

// The references saved with the spot: its photos and the photos of its clues. An uploaded photo
// outside this list, such as one of a clue switched to text, is not saved.
export function savedReferences(photos: UploadedImage[], clues: ClueDto[]): string[] {
  return [
    ...photos.map((image) => image.reference),
    ...clues.map((clue) => clue.photo).filter((photo) => photo !== null),
  ];
}

// The photos and clues of a spot, shared by the form that suggests a spot and the form that
// edits one. The page keeps the form and passes its clues field tree here, so the clue's kind
// and text stay in the page's Signal Form; uploading and deleting photos also stay in the page,
// and this component only reports what the explorer did.
@Component({
  host: { class: 'stack' },
  imports: [FormField, ImageUpload],
  selector: 'app-spot-content-fields',
  styleUrl: './spot-content-fields.scss',
  templateUrl: './spot-content-fields.html',
})
export class SpotContentFields {
  readonly photos = input.required<UploadedImage[]>();
  readonly pendingPhotos = input.required<File[]>();
  readonly photoErrors = input.required<ImageUploadError[]>();
  readonly clues = input.required<FieldTree<ClueEntry[]>>();
  readonly disabled = input(false);

  readonly photosSelected = output<File[]>();
  readonly photoRemoved = output<string>();
  readonly clueAdded = output();
  readonly clueRemoved = output<number>();
  readonly cluePhotosSelected = output<CluePhotosSelected>();
  readonly cluePhotoRemoved = output<CluePhotoRemoved>();

  protected readonly maxPhotos = MAX_SPOT_PHOTOS;
  protected readonly canAddClue = computed(() => this.clues()().value().length < MAX_CLUES);
}
