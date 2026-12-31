import { Component, computed, input } from '@angular/core';
import { FieldTree, FormField, schema, validate } from '@angular/forms/signals';
import { GroupPriceTierDto } from '../../api/payment-api-types';

export interface GroupPriceTierInput {
  minParticipants: number | null;
  percentage: number | null;
}

// Checks only that every field holds a whole number, because nothing else can be sent. The rules
// of the scale are the server's, and its message is shown on the form.
export const groupPriceTiersSchema = schema<GroupPriceTierInput[]>((path) => {
  validate(path, ({ value }) => {
    const hasInvalidTier = value().some(
      (tier) =>
        minParticipantsError(tier.minParticipants) !== null ||
        percentageError(tier.percentage) !== null,
    );
    return hasInvalidTier ? { kind: 'invalidTier', message: 'Ispravite stavke.' } : null;
  });
});

function minParticipantsError(minParticipants: number | null): string | null {
  if (minParticipants === null) {
    return 'Broj učesnika je obavezan.';
  }
  return Number.isInteger(minParticipants) ? null : 'Broj učesnika mora biti ceo broj.';
}

function percentageError(percentage: number | null): string | null {
  if (percentage === null) {
    return 'Procenat je obavezan.';
  }
  return Number.isInteger(percentage) ? null : 'Procenat mora biti ceo broj.';
}

export function emptyGroupPriceTier(): GroupPriceTierInput {
  return { minParticipants: null, percentage: null };
}

// Called only for a valid form, so every number is entered.
export function toGroupPriceTierDtos(tiers: GroupPriceTierInput[]): GroupPriceTierDto[] {
  return tiers.map((tier) => ({
    minParticipants: tier.minParticipants as number,
    percentage: tier.percentage as number,
  }));
}

// The pairs of group size and percentage, shared by the form for a new scale and the form that
// edits one. The page keeps the Signal Form and passes its field tree here.
@Component({
  host: { class: 'stack' },
  imports: [FormField],
  selector: 'app-group-price-fields',
  styleUrl: './group-price-fields.scss',
  templateUrl: './group-price-fields.html',
})
export class GroupPriceFields {
  readonly tiers = input.required<FieldTree<GroupPriceTierInput[]>>();

  // A scale has at least one tier; a tour without a group price has no scale at all.
  protected readonly canRemoveTier = computed(() => this.tiers()().value().length > 1);

  protected minParticipantsMessage(index: number): string | null {
    return minParticipantsError(this.tiers()().value()[index].minParticipants);
  }

  protected percentageMessage(index: number): string | null {
    return percentageError(this.tiers()().value()[index].percentage);
  }

  protected addTier(): void {
    this.tiers()().value.update((tiers) => [...tiers, emptyGroupPriceTier()]);
  }

  protected removeTier(tierIndex: number): void {
    this.tiers()().value.update((tiers) => tiers.filter((_, index) => index !== tierIndex));
  }
}
