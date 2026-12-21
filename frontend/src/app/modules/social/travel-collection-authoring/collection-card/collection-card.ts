import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CollectionTag, TravelCollectionGroupDto } from '../../api/social-api-types';

// The fixed set of tags, in the order the forms offer them, with the label the user sees.
export const collectionTags: { tag: CollectionTag; label: string }[] = [
  { tag: 'Nature', label: 'Nature' },
  { tag: 'Adventure', label: 'Adventure' },
  { tag: 'Gastronomy', label: 'Gastronomy' },
  { tag: 'Culture', label: 'Culture' },
  { tag: 'SoloTravel', label: 'Solo travel' },
  { tag: 'BudgetTravel', label: 'Budget travel' },
  { tag: 'FamilyTravel', label: 'Family travel' },
  { tag: 'TravelWithFriends', label: 'Travel with friends' },
  { tag: 'Relaxation', label: 'Relaxation' },
];

export function tagLabel(tag: CollectionTag): string {
  return collectionTags.find((option) => option.tag === tag)?.label ?? tag;
}

@Component({
  imports: [RouterLink],
  selector: 'app-collection-card',
  styleUrl: './collection-card.scss',
  templateUrl: './collection-card.html',
})
export class CollectionCard {
  readonly group = input.required<TravelCollectionGroupDto>();
  readonly confirmingUnpublish = input(false);
  readonly pending = input(false);
  readonly error = input<string | null>(null);

  readonly startEdit = output<void>();
  readonly startUnpublish = output<void>();
  readonly confirmUnpublish = output<void>();
  readonly cancelUnpublish = output<void>();
  readonly republish = output<void>();

  // An unpublished group shows the name of its tour; a collection shows its own name.
  protected readonly name = computed(() => this.group().collection?.name ?? this.group().tourName);
  protected readonly tags = computed(() => (this.group().collection?.tags ?? []).map(tagLabel));
}
