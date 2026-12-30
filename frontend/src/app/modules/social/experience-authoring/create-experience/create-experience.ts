import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormField, form, max, min, pattern, required, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import {
  ImageUpload,
  ImageUploadError,
  UploadedImage,
  fileKey,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ImageUploading } from '../../../../shared/image-uploading/image-uploading';
import { serverMessage } from '../../../../shared/util/server-message';
import { ExperienceMomentDto, TourOpenForWritingDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { ExperienceAuthoring } from '../experience-authoring';

@Component({
  host: { '(window:pagehide)': 'onPageHide()' },
  imports: [FormField, ImageUpload, RouterLink, SocialMenu],
  selector: 'app-create-experience',
  styleUrl: './create-experience.scss',
  templateUrl: './create-experience.html',
})
export class CreateExperience {
  private readonly experienceAuthoring = inject(ExperienceAuthoring);
  private readonly imageUploading = inject(ImageUploading);
  private readonly router = inject(Router);
  protected readonly auth = inject(Auth);

  protected readonly tours = httpResource<TourOpenForWritingDto[]>(
    () => '/api/social/experiences/tours-open-for-writing',
  );
  protected readonly hasTours = computed(() => (this.tours.value()?.length ?? 0) > 0);

  protected readonly form = form(
    signal({ tourId: '', story: '', rating: null as number | null }),
    (path) => {
      required(path.tourId, { message: 'Choose a tour.' });
      // required rejects only an empty value; pattern also rejects one made of spaces only,
      // as the server does. pattern skips an empty value, so only one message shows.
      required(path.story, { message: 'Story is required.' });
      pattern(path.story, /\S/, { message: 'Story is required.' });
      required(path.rating, { message: 'Rating is required.' });
      min(path.rating, 1, { message: 'Rating must be from 1 to 5.' });
      max(path.rating, 5, { message: 'Rating must be from 1 to 5.' });
      validate(path.rating, ({ value }) => {
        const rating = value();
        if (rating === null || Number.isInteger(rating)) {
          return null;
        }
        return { kind: 'wholeNumber', message: 'Rating must be a whole number.' };
      });
    },
  );

  // The moments already added: each one has its image and its description.
  protected readonly moments = signal<ExperienceMomentDto[]>([]);
  protected readonly momentError = signal<string | null>(null);

  // The small form for the next moment: one image and a description.
  private readonly momentModel = signal({ description: '' });
  protected readonly momentForm = form(this.momentModel, (path) => {
    required(path.description, { message: 'Description is required.' });
    pattern(path.description, /\S/, { message: 'Description is required.' });
  });
  protected readonly momentImages = signal<UploadedImage[]>([]);
  protected readonly momentPendingFiles = signal<File[]>([]);
  protected readonly momentImageErrors = signal<ImageUploadError[]>([]);

  // Messages under the new moment show once the author has started it.
  protected readonly momentStarted = computed(
    () => this.momentImages().length > 0 || this.momentModel().description !== '',
  );
  protected readonly canAddMoment = computed(
    () => this.momentImages().length === 1 && this.momentForm().valid(),
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // Images uploaded but never saved are deleted when the page is left.
    inject(DestroyRef).onDestroy(() => this.imageUploading.deleteAll(this.uploaded(), false));
  }

  protected onPageHide(): void {
    this.imageUploading.deleteAll(this.uploaded(), true);
  }

  protected async uploadMomentImage(files: File[]): Promise<void> {
    this.momentImageErrors.set([]);
    this.momentPendingFiles.update((pending) => [...pending, ...files]);
    for (const file of files) {
      try {
        const reference = await this.imageUploading.upload(file);
        this.momentImages.update((images) => [...images, { reference, fileKey: fileKey(file) }]);
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not upload the image.');
        this.momentImageErrors.update((errors) => [...errors, { fileName: file.name, reason }]);
      } finally {
        this.momentPendingFiles.update((pending) => pending.filter((pendingFile) => pendingFile !== file));
      }
    }
  }

  protected async removeMomentImage(reference: string): Promise<void> {
    this.momentImageErrors.set([]);
    try {
      await this.imageUploading.delete(reference);
      this.momentImages.update((images) => images.filter((image) => image.reference !== reference));
    } catch (failure) {
      const reason = serverMessage(failure, 'Could not remove the image.');
      this.momentImageErrors.set([{ fileName: 'Image', reason }]);
    }
  }

  protected addMoment(): void {
    if (!this.canAddMoment()) {
      return;
    }
    const moment = {
      image: this.momentImages()[0].reference,
      description: this.momentModel().description,
    };
    this.moments.update((moments) => [...moments, moment]);
    this.momentImages.set([]);
    this.momentModel.set({ description: '' });
  }

  // The image of a removed moment is deleted from the server; on failure the moment stays.
  protected async removeMoment(moment: ExperienceMomentDto): Promise<void> {
    this.momentError.set(null);
    try {
      await this.imageUploading.delete(moment.image);
      this.moments.update((moments) => moments.filter((other) => other !== moment));
    } catch (failure) {
      this.momentError.set(serverMessage(failure, 'Could not remove the moment.'));
    }
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const rating = this.form.rating().value();
    if (!this.hasTours() || !this.form().valid() || rating === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      const id = await this.experienceAuthoring.publish({
        tourId: this.form.tourId().value(),
        story: this.form.story().value(),
        rating,
        // Always sent, as an empty list when there are no moments.
        moments: this.moments(),
      });
      // The experience now owns these images, so leaving the page must not delete them.
      // An image in the new-moment form was not published, so it is still deleted.
      this.moments.set([]);
      await this.router.navigate(['/social/experiences', id]);
    } catch (failure) {
      // The form stays filled, so the author can try again.
      this.error.set(serverMessage(failure, 'Could not publish the experience.'));
    } finally {
      this.pending.set(false);
    }
  }

  // The references uploaded from this page: the added moments and the new moment's image.
  private uploaded(): string[] {
    return [
      ...this.moments().map((moment) => moment.image),
      ...this.momentImages().map((image) => image.reference),
    ];
  }
}
