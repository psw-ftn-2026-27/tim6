import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, max, min, required, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { ProductDto } from '../../api/payment-api-types';
import { DiscountAuthoring } from '../discount-authoring';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-create-discount',
  styleUrl: './create-discount.scss',
  templateUrl: './create-discount.html',
})
export class CreateDiscount {
  private readonly discountAuthoring = inject(DiscountAuthoring);
  private readonly router = inject(Router);

  // Only the owner's products that are currently in offer can be in a discount.
  protected readonly products = httpResource<ProductDto[]>(
    () => '/api/payment/discounts/products',
  );
  protected readonly hasProducts = computed(() => (this.products.value()?.length ?? 0) > 0);

  // The calendar does not offer a start before today; the server still checks it.
  protected readonly today = localDate(new Date());

  // The simple rules are shown under the fields before sending; the rules that need today's
  // date or other discounts (start in the past, at most 14 days, overlap) are the server's,
  // and its message is shown on the form.
  protected readonly form = form(
    signal({
      productIds: [] as string[],
      percentage: null as number | null,
      start: '',
      end: '',
    }),
    (path) => {
      validate(path.productIds, ({ value }) =>
        value().length > 0
          ? null
          : { kind: 'noProducts', message: 'Izaberite bar jedan proizvod.' },
      );
      required(path.percentage, { message: 'Procenat je obavezan.' });
      min(path.percentage, 1, { message: 'Procenat mora biti najmanje 1.' });
      max(path.percentage, 100, { message: 'Procenat može biti najviše 100.' });
      validate(path.percentage, ({ value }) => {
        const percentage = value();
        if (percentage === null || Number.isInteger(percentage)) {
          return null;
        }
        return { kind: 'wholeNumber', message: 'Procenat mora biti ceo broj.' };
      });
      required(path.start, { message: 'Datum početka je obavezan.' });
      required(path.end, { message: 'Datum završetka je obavezan.' });
      validate(path.end, ({ value, valueOf }) => {
        const start = valueOf(path.start);
        if (value() === '' || start === '' || value() >= start) {
          return null;
        }
        return { kind: 'endBeforeStart', message: 'Kraj ne može biti pre početka.' };
      });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  // A checkbox is not typed text: the page reads "checked" from the event's target and
  // puts the product into the form's list or takes it out.
  protected toggleProduct(productId: string, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    this.form
      .productIds()
      .value.update((ids) =>
        checked ? [...ids, productId] : ids.filter((id) => id !== productId),
      );
    this.form.productIds().markAsTouched();
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.form().valid()) {
      this.form.productIds().markAsTouched();
      this.form.percentage().markAsTouched();
      this.form.start().markAsTouched();
      this.form.end().markAsTouched();
      return;
    }

    const percentage = this.form.percentage().value();
    if (percentage === null) {
      return;
    }

    this.pending.set(true);
    this.error.set(null);
    try {
      await this.discountAuthoring.create({
        productIds: this.form.productIds().value(),
        percentage,
        start: this.form.start().value(),
        end: this.form.end().value(),
      });
      await this.router.navigate(['/payment/discounts']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Popust nije moguće napraviti.'));
    } finally {
      this.pending.set(false);
    }
  }
}

function localDate(value: Date): string {
  const year = value.getFullYear();
  const month = String(value.getMonth() + 1).padStart(2, '0');
  const day = String(value.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}
