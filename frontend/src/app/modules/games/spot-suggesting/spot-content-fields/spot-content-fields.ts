import { Component, computed, input, output } from '@angular/core';
import { FieldTree, FormField } from '@angular/forms/signals';
import {
  ImageUpload,
  ImageUploadError,
  UploadedImage,
} from '../../../../shared/image-uploading/image-upload/image-upload';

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
