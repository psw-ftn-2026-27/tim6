import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormField, form, pattern, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import {
  ImageUploadError,
  UploadedImage,
  fileKey,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ImageUploading } from '../../../../shared/image-uploading/image-uploading';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  ClueDto,
  MySpotSuggestionsDto,
  SpotCategory,
  SpotSuggestionDto,
} from '../../api/games-api-types';
import { SpotSuggestionCard } from '../spot-suggestion-card/spot-suggestion-card';
import { SpotSuggesting } from '../spot-suggesting';
import {
  ClueEntry,
  SpotContentFields,
  cluesIncomplete,
} from '../spot-content-fields/spot-content-fields';

// The explorer's own spot suggestions, newest first, as the server returns them. "Edit" on a
// pending one opens the form above the list, filled with its data and without the map, because
// the location cannot be edited.
@Component({
  host: { '(window:pagehide)': 'onPageHide()' },
  imports: [FormField, RouterLink, SpotContentFields, SpotSuggestionCard],
  selector: 'app-my-spot-suggestions',
  styleUrl: './my-spot-suggestions.scss',
  templateUrl: './my-spot-suggestions.html',
})
export class MySpotSuggestions {
  private readonly spotSuggesting = inject(SpotSuggesting);
  private readonly imageUploading = inject(ImageUploading);

  protected readonly mine = httpResource<MySpotSuggestionsDto>(
    () => '/api/games/spot-suggestions/mine',
  );

  // The counter and the disabled button come from the list; the server still checks the limit.
  protected readonly pendingCount = computed(() =>
    this.mine.hasValue()
      ? this.mine.value().suggestions.filter((suggestion) => suggestion.status === 'Pending').length
      : 0,
  );
  protected readonly canSuggest = computed(
    () => this.mine.hasValue() && this.pendingCount() < this.mine.value().maxPending,
  );

  protected readonly withdrawing = signal(false);
  protected readonly error = signal<string | null>(null);

  // The suggestion being edited, or null while the form is closed.
  protected readonly editingId = signal<string | null>(null);
  protected readonly saving = signal(false);
  protected readonly formError = signal<string | null>(null);

  protected readonly editForm = form(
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
    cluesIncomplete(this.editForm.clues().value()),
  );

  protected readonly photos = signal<UploadedImage[]>([]);
  protected readonly pendingPhotos = signal<File[]>([]);
  protected readonly photoErrors = signal<ImageUploadError[]>([]);

  protected readonly uploadPending = computed(
    () =>
      this.pendingPhotos().length > 0 ||
      this.editForm
        .clues()
        .value()
        .some((clue) => clue.pendingFiles.length > 0),
  );

  // References uploaded in the open form and not saved yet. A saved photo of the suggestion is
  // never in this list, so it is never deleted from the server here.
  private uploaded: string[] = [];

  constructor() {
    // Photos uploaded but never saved are deleted when the page is left.
    inject(DestroyRef).onDestroy(() => this.imageUploading.deleteAll(this.uploaded, false));
  }

  protected onPageHide(): void {
    this.imageUploading.deleteAll(this.uploaded, true);
  }

  protected async withdraw(id: string): Promise<void> {
    this.withdrawing.set(true);
    this.error.set(null);
    try {
      await this.spotSuggesting.withdraw(id);
      if (this.editingId() === id) {
        this.closeForm();
      }
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The suggestion could not be withdrawn.'));
    } finally {
      this.withdrawing.set(false);
      // Reloaded after a failure too, so the list shows the suggestion's current state.
      this.mine.reload();
    }
  }

  protected startEdit(suggestion: SpotSuggestionDto): void {
    this.discardUploads();
    this.error.set(null);
    this.formError.set(null);
    this.editForm().reset({
      name: suggestion.name,
      description: suggestion.description,
      category: suggestion.category,
      clues: suggestion.clues.map((clue) => this.savedClue(clue)),
    });
    this.photos.set(suggestion.photos.map((reference) => ({ reference, fileKey: null })));
    this.pendingPhotos.set([]);
    this.photoErrors.set([]);
    this.editingId.set(suggestion.id);
  }

  protected cancelEdit(): void {
    this.discardUploads();
    this.closeForm();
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

  // A saved photo is only removed from the list; saving the edit replaces the photos.
  protected async removePhoto(reference: string): Promise<void> {
    this.photoErrors.set([]);
    if (!this.uploaded.includes(reference)) {
      this.photos.update((list) => list.filter((image) => image.reference !== reference));
      return;
    }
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
    this.editForm.clues().value.update((clues) => [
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

  // The clue's photo uploaded in this form is deleted at once; a saved photo stays.
  protected removeClue(key: number): void {
    const clue = this.editForm
      .clues()
      .value()
      .find((candidate) => candidate.key === key);
    if (clue === undefined) {
      return;
    }
    const references = clue.images
      .map((image) => image.reference)
      .filter((reference) => this.uploaded.includes(reference));
    this.imageUploading.deleteAll(references, false);
    this.uploaded = this.uploaded.filter((reference) => !references.includes(reference));
    this.editForm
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
          !this.editForm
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

  // A saved photo of the clue is only removed from the list; saving the edit replaces it.
  protected async removeCluePhoto(key: number, reference: string): Promise<void> {
    this.updateClue(key, (clue) => ({ ...clue, imageErrors: [] }));
    if (!this.uploaded.includes(reference)) {
      this.updateClue(key, (clue) => ({
        ...clue,
        images: clue.images.filter((image) => image.reference !== reference),
      }));
      return;
    }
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

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const id = this.editingId();
    const value = this.editForm().value();
    if (id === null || value.category === '') {
      return;
    }
    const clues: ClueDto[] = value.clues.map((clue) =>
      clue.kind === 'text'
        ? { text: clue.text, photo: null }
        : { text: null, photo: clue.images[0]?.reference ?? null },
    );

    this.saving.set(true);
    this.formError.set(null);
    try {
      await this.spotSuggesting.edit(id, {
        name: value.name,
        description: value.description,
        category: value.category,
        photos: this.photos().map((image) => image.reference),
        clues,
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
      this.closeForm();
      this.mine.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'The suggestion could not be saved.'));
    } finally {
      this.saving.set(false);
    }
  }

  private savedClue(clue: ClueDto): ClueEntry {
    return {
      key: this.nextKey++,
      kind: clue.photo === null ? 'text' : 'photo',
      text: clue.text ?? '',
      images: clue.photo === null ? [] : [{ reference: clue.photo, fileKey: null }],
      pendingFiles: [],
      imageErrors: [],
    };
  }

  private updateClue(key: number, change: (clue: ClueEntry) => ClueEntry): void {
    this.editForm
      .clues()
      .value.update((clues) => clues.map((clue) => (clue.key === key ? change(clue) : clue)));
  }

  private discardUploads(): void {
    this.imageUploading.deleteAll(this.uploaded, false);
    this.uploaded = [];
  }

  private closeForm(): void {
    this.editingId.set(null);
    this.formError.set(null);
    this.photos.set([]);
    this.pendingPhotos.set([]);
    this.photoErrors.set([]);
    this.editForm().reset({ name: '', description: '', category: '', clues: [] });
  }
}
