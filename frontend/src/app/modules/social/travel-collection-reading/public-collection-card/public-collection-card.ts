import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PublicCollectionDto } from '../../api/social-api-types';
import { tagLabel } from '../../travel-collection-authoring/collection-card/collection-card';

@Component({
  imports: [RouterLink],
  selector: 'app-public-collection-card',
  styleUrl: './public-collection-card.scss',
  templateUrl: './public-collection-card.html',
})
export class PublicCollectionCard {
  readonly collection = input.required<PublicCollectionDto>();

  protected readonly tags = computed(() => this.collection().tags.map(tagLabel));
}
