import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form } from '@angular/forms/signals';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { CollectionTag, CollectionTourDto, PublicCollectionDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { collectionTags } from '../../travel-collection-authoring/collection-card/collection-card';
import { PublicCollectionCard } from '../public-collection-card/public-collection-card';

const PAGE_SIZE = 20;

@Component({
  imports: [FormField, PublicCollectionCard, SocialMenu],
  selector: 'app-collection-list',
  styleUrl: './collection-list.scss',
  templateUrl: './collection-list.html',
})
export class CollectionList {
  protected readonly auth = inject(Auth);

  protected readonly collectionTags = collectionTags;

  // The tours that have at least one published collection, for the tour filter.
  protected readonly tours = httpResource<CollectionTourDto[]>(
    () => '/api/social/collections/tours',
  );

  // An empty tour id means "All tours"; no checked tag means no tag filter.
  private readonly model = signal({ tourId: '', tags: [] as CollectionTag[] });
  protected readonly form = form(this.model);

  protected readonly page = signal(1);

  // The address is computed from the filter and the page, so every change reloads the list.
  protected readonly collections = httpResource<PageResult<PublicCollectionDto>>(() => {
    const { tourId, tags } = this.model();
    const tourFilter = tourId === '' ? '' : `&tourId=${tourId}`;
    const tagFilter = tags.map((tag) => `&tags=${tag}`).join('');
    return `/api/social/collections?page=${this.page()}&pageSize=${PAGE_SIZE}${tourFilter}${tagFilter}`;
  });

  protected readonly pageCount = computed(() => {
    const totalCount = this.collections.value()?.totalCount ?? 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  // A new filter shows its results from the first page.
  protected firstPage(): void {
    this.page.set(1);
  }

  // A checkbox is not typed text: the page reads "checked" from the event's target and
  // puts the tag into the form's list or takes it out.
  protected toggleTag(tag: CollectionTag, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.form
      .tags()
      .value.update((tags) => (checked ? [...tags, tag] : tags.filter((chosen) => chosen !== tag)));
    this.firstPage();
  }

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }
}
