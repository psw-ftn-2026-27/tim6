import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, validate } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  CollectionTag,
  MyCollectionDto,
  TravelCollectionGroupDto,
} from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { CollectionCard, collectionTags } from '../collection-card/collection-card';
import { TravelCollectionAuthoring } from '../travel-collection-authoring';

@Component({
  imports: [CollectionCard, FormField, SocialMenu],
  selector: 'app-my-collections',
  styleUrl: './my-collections.scss',
  templateUrl: './my-collections.html',
})
export class MyCollections {
  private readonly travelCollectionAuthoring = inject(TravelCollectionAuthoring);
  protected readonly auth = inject(Auth);

  protected readonly groups = httpResource<TravelCollectionGroupDto[]>(
    () => '/api/social/collections/mine',
  );

  // The three lists come from one resource: a group without a collection is not published yet.
  protected readonly available = computed(() =>
    (this.groups.value() ?? []).filter((group) => group.collection === null),
  );
  protected readonly published = computed(() =>
    (this.groups.value() ?? []).filter((group) => group.collection?.status === 'Published'),
  );
  protected readonly withdrawn = computed(() =>
    (this.groups.value() ?? []).filter((group) => group.collection?.status === 'Withdrawn'),
  );

  protected readonly confirmingCollectionId = signal<string | null>(null);
  protected readonly pending = signal(false);
  // The failed command's message is shown in the card of the collection it was run on.
  protected readonly errorCollectionId = signal<string | null>(null);
  protected readonly error = signal<string | null>(null);

  protected readonly collectionTags = collectionTags;

  // One collection is edited at a time, inline in its card; the form is filled on the click
  // from the list this page already has.
  protected readonly editingCollectionId = signal<string | null>(null);
  protected readonly editError = signal<string | null>(null);
  protected readonly editForm = form(signal({ name: '', tags: [] as CollectionTag[] }), (path) => {
    validate(path.name, ({ value }) =>
      value().trim() === '' ? { kind: 'emptyName', message: 'Enter a name.' } : null,
    );
  });

  protected startEdit(collection: MyCollectionDto): void {
    this.clearError();
    this.cancelUnpublish();
    this.editError.set(null);
    this.editingCollectionId.set(collection.id);
    this.editForm().reset({ name: collection.name, tags: [...collection.tags] });
  }

  protected cancelEdit(): void {
    this.editingCollectionId.set(null);
    this.editError.set(null);
  }

  // A checkbox is not typed text: the page reads "checked" from the event's target and
  // puts the tag into the form's list or takes it out.
  protected toggleEditTag(tag: CollectionTag, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.editForm
      .tags()
      .value.update((tags) => (checked ? [...tags, tag] : tags.filter((chosen) => chosen !== tag)));
  }

  protected async saveEdit(event: Event, collectionId: string): Promise<void> {
    event.preventDefault();
    if (!this.editForm().valid()) {
      this.editForm.name().markAsTouched();
      return;
    }
    this.pending.set(true);
    this.editError.set(null);
    try {
      await this.travelCollectionAuthoring.edit(collectionId, {
        name: this.editForm.name().value(),
        tags: this.editForm.tags().value(),
      });
      this.editingCollectionId.set(null);
      this.groups.reload();
    } catch (failure) {
      // The form stays open and filled, so the author can correct it and save again.
      this.editError.set(serverMessage(failure, 'Could not save the collection.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected startUnpublish(collectionId: string): void {
    this.cancelEdit();
    this.clearError();
    this.confirmingCollectionId.set(collectionId);
  }

  protected cancelUnpublish(): void {
    this.confirmingCollectionId.set(null);
  }

  protected async confirmUnpublish(collectionId: string): Promise<void> {
    await this.run(
      collectionId,
      () => this.travelCollectionAuthoring.unpublish(collectionId),
      'Could not unpublish the collection.',
    );
    this.cancelUnpublish();
  }

  protected async republish(collectionId: string): Promise<void> {
    this.cancelEdit();
    this.cancelUnpublish();
    await this.run(
      collectionId,
      () => this.travelCollectionAuthoring.republish(collectionId),
      'Could not publish the collection again.',
    );
  }

  private async run(
    collectionId: string,
    command: () => Promise<void>,
    fallback: string,
  ): Promise<void> {
    this.pending.set(true);
    this.clearError();
    try {
      await command();
      this.groups.reload();
    } catch (failure) {
      this.errorCollectionId.set(collectionId);
      this.error.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
    }
  }

  private clearError(): void {
    this.errorCollectionId.set(null);
    this.error.set(null);
  }
}
