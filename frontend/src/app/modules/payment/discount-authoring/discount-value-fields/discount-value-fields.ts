import { Component, computed, input } from '@angular/core';
import { FieldTree, FormField, max, min, required, schema, validate } from '@angular/forms/signals';
import { DiscountTiersDto } from '../../api/payment-api-types';

// With the percentage for the remaining purchases, a discount has at most four tiers.
const MIN_TIERS = 1;
const MAX_TIERS = 3;

export interface DiscountTierInput {
  buyerCount: number | null;
  percentage: number | null;
}

// What the owner enters: the chosen kind and the fields of both kinds. Only the fields of the
// chosen kind are shown, checked and sent.
export interface DiscountValueInput {
  kind: 'single' | 'tiered';
  percentage: number | null;
  tiers: DiscountTierInput[];
  remainingPercentage: number | null;
}

export const discountValueSchema = schema<DiscountValueInput>((path) => {
  required(path.percentage, {
    message: 'Procenat je obavezan.',
    when: ({ valueOf }) => valueOf(path.kind) === 'single',
  });
  min(path.percentage, 1, {
    message: 'Procenat mora biti najmanje 1.',
    when: ({ valueOf }) => valueOf(path.kind) === 'single',
  });
  max(path.percentage, 100, {
    message: 'Procenat može biti najviše 100.',
    when: ({ valueOf }) => valueOf(path.kind) === 'single',
  });
  validate(path.percentage, ({ value, valueOf }) => {
    const percentage = value();
    if (
      valueOf(path.kind) !== 'single' ||
      percentage === null ||
      Number.isInteger(percentage)
    ) {
      return null;
    }
    return { kind: 'wholeNumber', message: 'Procenat mora biti ceo broj.' };
  });
  // Keeps the form invalid while any tier is; the message for each tier is shown in its row.
  validate(path.tiers, ({ value, valueOf }) => {
    const tiers = value();
    const hasInvalidTier = tiers.some(
      (tier, index) =>
        buyerCountError(tier.buyerCount) !== null || tierPercentageError(tiers, index) !== null,
    );
    if (valueOf(path.kind) !== 'tiered' || !hasInvalidTier) {
      return null;
    }
    return { kind: 'invalidTier', message: 'Ispravite stepenice.' };
  });
  validate(path.remainingPercentage, ({ value, valueOf }) => {
    if (valueOf(path.kind) !== 'tiered') {
      return null;
    }
    const tiers = valueOf(path.tiers);
    const message = percentageError(value(), 0, tiers[tiers.length - 1].percentage);
    return message === null ? null : { kind: 'remainingPercentage', message };
  });
});

function buyerCountError(buyerCount: number | null): string | null {
  if (buyerCount === null) {
    return 'Broj kupaca je obavezan.';
  }
  if (!Number.isInteger(buyerCount)) {
    return 'Broj kupaca mora biti ceo broj.';
  }
  return buyerCount < 1 ? 'Broj kupaca mora biti najmanje 1.' : null;
}

function tierPercentageError(tiers: DiscountTierInput[], index: number): string | null {
  const previous = index === 0 ? null : tiers[index - 1].percentage;
  return percentageError(tiers[index].percentage, 1, previous);
}

function percentageError(
  percentage: number | null,
  minimum: number,
  previous: number | null,
): string | null {
  if (percentage === null) {
    return 'Procenat je obavezan.';
  }
  if (!Number.isInteger(percentage)) {
    return 'Procenat mora biti ceo broj.';
  }
  if (percentage < minimum) {
    return `Procenat mora biti najmanje ${minimum}.`;
  }
  if (percentage > 100) {
    return 'Procenat može biti najviše 100.';
  }
  if (previous !== null && percentage >= previous) {
    return 'Procenat mora biti manji od procenta prethodne stepenice.';
  }
  return null;
}

// The fields of a new discount: one percentage, and one empty tier if the owner picks tiers.
export function emptyDiscountValue(): DiscountValueInput {
  return {
    kind: 'single',
    percentage: null,
    tiers: [{ buyerCount: null, percentage: null }],
    remainingPercentage: null,
  };
}

// The fields filled with a saved discount, which has either a percentage or tiers.
export function toDiscountValueInput(
  percentage: number | null,
  tiers: DiscountTiersDto | null,
): DiscountValueInput {
  if (tiers === null) {
    return { ...emptyDiscountValue(), percentage };
  }
  return {
    kind: 'tiered',
    percentage: null,
    tiers: tiers.items.map((tier) => ({
      buyerCount: tier.buyerCount,
      percentage: tier.percentage,
    })),
    remainingPercentage: tiers.remainingPercentage,
  };
}

// Called only for a valid form, so every number is entered.
export function toDiscountTiersDto(value: DiscountValueInput): DiscountTiersDto {
  return {
    items: value.tiers.map((tier) => ({
      buyerCount: tier.buyerCount as number,
      percentage: tier.percentage as number,
    })),
    remainingPercentage: value.remainingPercentage as number,
  };
}

// The choice between one percentage and tiers, shared by the form for a new discount and the
// form that edits one. The page keeps the Signal Form and passes its field tree here.
@Component({
  host: { class: 'stack' },
  imports: [FormField],
  selector: 'app-discount-value-fields',
  styleUrl: './discount-value-fields.scss',
  templateUrl: './discount-value-fields.html',
})
export class DiscountValueFields {
  readonly fields = input.required<FieldTree<DiscountValueInput>>();

  protected readonly canAddTier = computed(
    () => this.fields().tiers().value().length < MAX_TIERS,
  );
  protected readonly canRemoveTier = computed(
    () => this.fields().tiers().value().length > MIN_TIERS,
  );

  protected buyerCountMessage(index: number): string | null {
    return buyerCountError(this.fields().tiers().value()[index].buyerCount);
  }

  protected percentageMessage(index: number): string | null {
    return tierPercentageError(this.fields().tiers().value(), index);
  }

  protected addTier(): void {
    this.fields()
      .tiers()
      .value.update((tiers) => [...tiers, { buyerCount: null, percentage: null }]);
  }

  protected removeTier(tierIndex: number): void {
    this.fields()
      .tiers()
      .value.update((tiers) => tiers.filter((_, index) => index !== tierIndex));
  }
}
