import { httpResource } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, input, signal } from '@angular/core';
import { FormField, form, max, min, pattern, required } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import {
  ImageUpload,
  ImageUploadError,
  UploadedImage,
  fileKey,
} from '../../../../shared/image-uploading/image-upload/image-upload';
import { ImageUploading } from '../../../../shared/image-uploading/image-uploading';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  MyReviewStateDto,
  PublicTourReviewDto,
  TourPreviewDto,
  TourReviewDto,
  TourReviewSort,
  TourReviewSummaryDto,
} from '../../api/exploration-api-types';
import { TourBrowsing } from '../tour-browsing';
import { TourReviewItem } from '../tour-review-item/tour-review-item';
import { TourReviewSummary } from '../tour-review-summary/tour-review-summary';

const REVIEW_PAGE_SIZE = 10;

@Component({
  host: { '(window:pagehide)': 'onPageHide()' },
  imports: [FormField, GeographicMap, ImageUpload, RouterLink, TourReviewItem, TourReviewSummary],
  selector: 'app-tour-preview',
  styleUrl: './tour-preview.scss',
  templateUrl: './tour-preview.html',
})
export class TourPreview {
  private readonly auth = inject(Auth);
  private readonly tourBrowsing = inject(TourBrowsing);
  private readonly imageUploading = inject(ImageUploading);

  // The tour id from the route /exploration/tours/:id.
  readonly id = input.required<string>();

  protected readonly tour = httpResource<TourPreviewDto>(
    () => `/api/exploration/tours/${this.id()}/preview`,
  );

  // Only the key points visible without purchase, as pins without a line between them.
  protected readonly pins = computed<MapPin[]>(() =>
    this.tour.hasValue() ? this.tour.value().keyPoints.map((point) => point.location) : [],
  );

  // The summary of everyone's reviews; sorting and paging do not change it.
  protected readonly reviewSummary = httpResource<TourReviewSummaryDto>(
    () => `/api/exploration/tours/${this.id()}/reviews/summary`,
  );

  // The chosen sort order and page of the review list. Both start over on every visit.
  protected readonly reviewSortForm = form(signal<{ sort: TourReviewSort }>({ sort: 'Newest' }));
  protected readonly reviewPage = signal(1);

  protected readonly reviews = httpResource<PageResult<PublicTourReviewDto>>(
    () =>
      `/api/exploration/tours/${this.id()}/reviews?sort=${this.reviewSortForm.sort().value()}` +
      `&page=${this.reviewPage()}&pageSize=${REVIEW_PAGE_SIZE}`,
  );

  protected readonly reviewPageCount = computed(() => {
    const totalCount = this.reviews.value()?.totalCount ?? 0;
    return Math.max(1, Math.ceil(totalCount / REVIEW_PAGE_SIZE));
  });

  private readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  // The signed-in explorer's latest execution of this tour. Anyone else sends no request. The
  // server answers 204 with no body when there is none; the value is then null.
  private readonly latestExecution = httpResource<string | null>(() =>
    this.isExplorer() ? `/api/exploration/tour-executions/latest/${this.id()}` : undefined,
  );
  protected readonly latestExecutionId = computed(() =>
    this.latestExecution.hasValue() ? this.latestExecution.value() : null,
  );

  // The signed-in explorer's own review of this tour. Anyone else sends no request.
  protected readonly reviewState = httpResource<MyReviewStateDto>(() =>
    this.isExplorer() ? `/api/exploration/tour-reviews/mine/${this.id()}` : undefined,
  );

  protected readonly reviewLoadError = computed(() =>
    this.reviewState.error()
      ? serverMessage(this.reviewState.error(), 'Could not load your review.')
      : null,
  );

  // True while the explorer edits the review they already have.
  protected readonly editing = signal(false);

  // The form is shown to write a first review, or while editing the existing one.
  protected readonly showForm = computed(() => {
    if (!this.reviewState.hasValue()) {
      return false;
    }
    const state = this.reviewState.value();
    return state.canWriteOrEdit && (state.review === null || this.editing());
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = form(signal({ rating: 5, comment: '' }), (path) => {
    required(path.rating, { message: 'Rating is required.' });
    min(path.rating, 1, { message: 'Rating must be at least 1.' });
    max(path.rating, 5, { message: 'Rating must be at most 5.' });
    // required rejects only an empty value; pattern also rejects one made of spaces only.
    required(path.comment, { message: 'Comment is required.' });
    pattern(path.comment, /\S/, { message: 'Comment is required.' });
  });

  // The image section of the form, with at most five images.
  protected readonly images = signal<UploadedImage[]>([]);
  protected readonly pendingFiles = signal<File[]>([]);
  protected readonly imageErrors = signal<ImageUploadError[]>([]);

  // References uploaded in the form and not saved yet. An image of the saved review is
  // never in this list, so it is never deleted from the server here.
  private uploaded: string[] = [];

  constructor() {
    // Images uploaded but never saved are deleted when the page is left.
    inject(DestroyRef).onDestroy(() => this.imageUploading.deleteAll(this.uploaded, false));
  }

  protected onPageHide(): void {
    this.imageUploading.deleteAll(this.uploaded, true);
  }

  protected formatTime(value: string): string {
    return new Date(value).toLocaleString('en-GB');
  }

  // A new sort order shows the list from its first page.
  protected sortChanged(): void {
    this.reviewPage.set(1);
  }

  protected previousReviewPage(): void {
    this.reviewPage.update((page) => page - 1);
  }

  protected nextReviewPage(): void {
    this.reviewPage.update((page) => page + 1);
  }

  // Fills the form with the saved review; saving it then edits that review.
  protected startEdit(review: TourReviewDto): void {
    this.error.set(null);
    this.imageErrors.set([]);
    this.form().reset({ rating: review.rating, comment: review.comment });
    this.images.set(review.images.map((reference) => ({ reference, fileKey: null })));
    this.editing.set(true);
  }

  // Back to showing the saved review, without asking the server.
  protected cancelEdit(): void {
    this.discardUploads();
    this.error.set(null);
    this.resetForm();
  }

  protected async uploadFiles(files: File[]): Promise<void> {
    this.imageErrors.set([]);
    for (const file of files) {
      this.pendingFiles.update((list) => [...list, file]);
      try {
        const reference = await this.imageUploading.upload(file);
        this.uploaded.push(reference);
        this.images.update((list) => [...list, { reference, fileKey: fileKey(file) }]);
      } catch (failure) {
        const reason = serverMessage(failure, 'Could not upload the image.');
        this.imageErrors.update((list) => [...list, { fileName: file.name, reason }]);
      } finally {
        this.pendingFiles.update((list) => list.filter((pendingFile) => pendingFile !== file));
      }
    }
  }

  protected async removeImage(reference: string): Promise<void> {
    this.imageErrors.set([]);
    // A saved image of the review is only removed from the list; saving the edit drops it.
    if (!this.uploaded.includes(reference)) {
      this.images.update((list) => list.filter((image) => image.reference !== reference));
      return;
    }
    try {
      await this.imageUploading.delete(reference);
      this.uploaded = this.uploaded.filter((uploaded) => uploaded !== reference);
      this.images.update((list) => list.filter((image) => image.reference !== reference));
    } catch (failure) {
      const reason = serverMessage(failure, 'Could not delete the image.');
      this.imageErrors.set([{ fileName: reference, reason }]);
    }
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const dto = {
      rating: this.form.rating().value(),
      comment: this.form.comment().value(),
      images: this.images().map((image) => image.reference),
    };
    this.pending.set(true);
    this.error.set(null);
    try {
      if (this.editing()) {
        await this.tourBrowsing.editReview(this.id(), dto);
      } else {
        await this.tourBrowsing.writeReview(this.id(), dto);
      }
      // The uploaded images are saved now, so resetting the form must not delete them.
      this.uploaded = [];
      this.resetForm();
      this.reviewState.reload();
      // The saved review changes the summary and the list: both start over from page 1,
      // with the sort order the explorer chose.
      this.reviewPage.set(1);
      this.reviewSummary.reload();
      this.reviews.reload();
    } catch (failure) {
      // The form stays filled, so the explorer can try again.
      this.error.set(serverMessage(failure, 'Could not save the review.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Back to an empty form; while a review exists, the section shows the review instead.
  private resetForm(): void {
    this.editing.set(false);
    this.form().reset({ rating: 5, comment: '' });
    this.images.set([]);
    this.imageErrors.set([]);
  }

  // Deletes the images uploaded in the form; the saved review keeps its images.
  private discardUploads(): void {
    this.imageUploading.deleteAll(this.uploaded, false);
    this.uploaded = [];
  }
}
