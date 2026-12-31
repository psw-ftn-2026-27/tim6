import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormField, form, required } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import {
  ImageUpload,
  ImageUploadError,
  UploadedImage,
  fileKey,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ImageUploading } from '../../../../shared/image-uploading/image-uploading';
import { serverMessage } from '../../../../shared/util/server-message';
import { StoryReferenceOptionsDto, StoryReferenceType } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { StoryAuthoring } from '../story-authoring';

@Component({
  host: { '(window:pagehide)': 'onPageHide()' },
  imports: [FormField, ImageUpload, SocialMenu],
  selector: 'app-create-story',
  styleUrl: './create-story.scss',
  templateUrl: './create-story.html',
})
export class CreateStory {
  private readonly storyAuthoring = inject(StoryAuthoring);
  private readonly imageUploading = inject(ImageUploading);
  private readonly router = inject(Router);
  protected readonly auth = inject(Auth);

  protected readonly options = httpResource<StoryReferenceOptionsDto>(
    () => '/api/social/stories/reference-options',
  );

  // The author first chooses the kind of reference, then one item of that kind,
  // so a story always has exactly one reference.
  protected readonly form = form(
    signal({ referenceType: '' as StoryReferenceType | '', referenceId: '' }),
    (path) => {
      required(path.referenceType, { message: 'Choose what the story is about.' });
      required(path.referenceId, { message: 'Choose one item.' });
    },
  );

  // The items the author can choose for the chosen kind of reference.
  protected readonly items = computed(() => {
    const options = this.options.value();
    switch (this.form.referenceType().value()) {
      case 'Tour':
        return options?.tours ?? [];
      case 'Challenge':
        return options?.challenges ?? [];
      case 'Blog':
        return options?.blogs ?? [];
      default:
        return [];
    }
  });

  // On a create form, the uploaded images are the images of the form.
  protected readonly images = signal<UploadedImage[]>([]);
  protected readonly pendingFiles = signal<File[]>([]);
  protected readonly imageErrors = signal<ImageUploadError[]>([]);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // An image uploaded but never saved is deleted when the page is left.
    inject(DestroyRef).onDestroy(() => this.imageUploading.deleteAll(this.uploaded(), false));
  }

  protected onPageHide(): void {
    this.imageUploading.deleteAll(this.uploaded(), true);
  }

  // An item chosen for the previous kind does not belong to the new one.
  protected clearReferenceId(): void {
    this.form.referenceId().value.set('');
  }

  protected async uploadImages(files: File[]): Promise<void> {
    this.imageErrors.set([]);
    this.pendingFiles.update((pending) => [...pending, ...files]);
    for (const file of files) {
      try {
        const reference = await this.imageUploading.upload(file);
        this.images.update((images) => [...images, { reference, fileKey: fileKey(file) }]);
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not upload the image.');
        this.imageErrors.update((errors) => [...errors, { fileName: file.name, reason }]);
      } finally {
        this.pendingFiles.update((pending) =>
          pending.filter((pendingFile) => pendingFile !== file),
        );
      }
    }
  }

  protected async removeImage(reference: string): Promise<void> {
    this.imageErrors.set([]);
    try {
      await this.imageUploading.delete(reference);
      this.images.update((images) => images.filter((image) => image.reference !== reference));
    } catch (failure) {
      const reason = serverMessage(failure, 'Could not remove the image.');
      this.imageErrors.set([{ fileName: 'Image', reason }]);
    }
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const referenceType = this.form.referenceType().value();
    if (!this.form().valid() || referenceType === '' || this.images().length !== 1) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.storyAuthoring.publish({
        image: this.images()[0].reference,
        referenceType,
        referenceId: this.form.referenceId().value(),
      });
      // The story now owns the image, so leaving the page must not delete it.
      this.images.set([]);
      await this.router.navigate(['/social/stories/mine']);
    } catch (failure) {
      // The form stays filled, so the author can try again.
      this.error.set(serverMessage(failure, 'Could not publish the story.'));
    } finally {
      this.pending.set(false);
    }
  }

  private uploaded(): string[] {
    return this.images().map((image) => image.reference);
  }
}
