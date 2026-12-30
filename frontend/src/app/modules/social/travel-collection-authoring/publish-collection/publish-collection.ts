import { Component, inject, input, signal } from '@angular/core';
import { FormField, form, validate } from '@angular/forms/signals';
import { Router } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { CollectionTag } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { collectionTags } from '../collection-card/collection-card';
import { TravelCollectionAuthoring } from '../travel-collection-authoring';

@Component({
  imports: [FormField, SocialMenu],
  selector: 'app-publish-collection',
  styleUrl: './publish-collection.scss',
  templateUrl: './publish-collection.html',
})
export class PublishCollection {
  // The group to publish is the author's highlights of this tour.
  readonly tourId = input.required<string>();

  private readonly travelCollectionAuthoring = inject(TravelCollectionAuthoring);
  private readonly router = inject(Router);
  protected readonly auth = inject(Auth);

  protected readonly collectionTags = collectionTags;

  // The name is required and may not be only spaces; the tags are optional.
  protected readonly form = form(signal({ name: '', tags: [] as CollectionTag[] }), (path) => {
    validate(path.name, ({ value }) =>
      value().trim() === '' ? { kind: 'emptyName', message: 'Enter a name.' } : null,
    );
  });

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // A checkbox is not typed text: the page reads "checked" from the event's target and
  // puts the tag into the form's list or takes it out.
  protected toggleTag(tag: CollectionTag, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.form
      .tags()
      .value.update((tags) => (checked ? [...tags, tag] : tags.filter((chosen) => chosen !== tag)));
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.form().valid()) {
      this.form.name().markAsTouched();
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.travelCollectionAuthoring.publish({
        tourId: this.tourId(),
        name: this.form.name().value(),
        tags: this.form.tags().value(),
      });
      await this.router.navigate(['/social/collections/mine']);
    } catch (failure) {
      // The form stays filled, so the author can try again.
      this.error.set(serverMessage(failure, 'Could not publish the collection.'));
    } finally {
      this.pending.set(false);
    }
  }
}
