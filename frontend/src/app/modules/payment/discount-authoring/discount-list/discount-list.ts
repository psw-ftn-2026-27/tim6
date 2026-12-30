import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, apply, form, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import { DiscountDto, ProductDto } from '../../api/payment-api-types';
import { DiscountAuthoring } from '../discount-authoring';
import { DiscountCard } from '../discount-card/discount-card';
import {
  DiscountValueFields,
  discountValueSchema,
  emptyDiscountValue,
  toDiscountTiersDto,
  toDiscountValueInput,
} from '../discount-value-fields/discount-value-fields';

const PAGE_SIZE = 20;

@Component({
  imports: [DiscountCard, DiscountValueFields, FormField, RouterLink],
  selector: 'app-discount-list',
  styleUrl: './discount-list.scss',
  templateUrl: './discount-list.html',
})
export class DiscountList {
  private readonly discountAuthoring = inject(DiscountAuthoring);

  protected readonly page = signal(1);
  protected readonly discounts = httpResource<PageResult<DiscountDto>>(
    () => `/api/payment/discounts?page=${this.page()}&pageSize=${PAGE_SIZE}`,
  );
  // The owner's products in offer, offered as checkboxes in the edit form.
  protected readonly products = httpResource<ProductDto[]>(
    () => '/api/payment/discounts/products',
  );

  protected readonly pageCount = computed(() => {
    const totalCount = this.discounts.value()?.totalCount ?? 0;
    return Math.max(1, Math.ceil(totalCount / PAGE_SIZE));
  });

  protected readonly pending = signal(false);
  // A refused command from the list is shown above the list; a refused save, on the form.
  protected readonly error = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);

  // The calendar does not offer a start before today; the server still checks it.
  protected readonly today = localDate(new Date());

  // The scheduled discount being edited, or null while the form section is closed.
  protected readonly editingId = signal<string | null>(null);

  // The same rules as on the create page: the simple ones under the fields before sending,
  // the rest from the server's message on the form.
  protected readonly form = form(
    signal({
      productIds: [] as string[],
      discountValue: emptyDiscountValue(),
      start: '',
      end: '',
    }),
    (path) => {
      validate(path.productIds, ({ value }) =>
        value().length > 0
          ? null
          : { kind: 'noProducts', message: 'Izaberite bar jedan proizvod.' },
      );
      apply(path.discountValue, discountValueSchema);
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

  protected previousPage(): void {
    this.page.update((page) => page - 1);
  }

  protected nextPage(): void {
    this.page.update((page) => page + 1);
  }

  // Fills the form with the clicked discount; its products are already checked.
  protected startEdit(discount: DiscountDto): void {
    this.error.set(null);
    this.formError.set(null);
    this.editingId.set(discount.id);
    this.form().reset({
      productIds: discount.products.map((product) => product.id),
      discountValue: toDiscountValueInput(discount.percentage, discount.tiers),
      start: discount.start,
      end: discount.end,
    });
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.formError.set(null);
  }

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

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const discountId = this.editingId();
    if (discountId === null) {
      return;
    }
    if (!this.form().valid()) {
      this.form.productIds().markAsTouched();
      this.form.discountValue().markAsTouched();
      this.form.start().markAsTouched();
      this.form.end().markAsTouched();
      return;
    }

    const discountValue = this.form.discountValue().value();
    const productsAndPeriod = {
      productIds: this.form.productIds().value(),
      start: this.form.start().value(),
      end: this.form.end().value(),
    };

    this.pending.set(true);
    this.formError.set(null);
    try {
      if (discountValue.kind === 'tiered') {
        await this.discountAuthoring.changeTiered(discountId, {
          ...productsAndPeriod,
          tiers: toDiscountTiersDto(discountValue),
        });
      } else {
        // The form is valid, so the percentage is entered.
        await this.discountAuthoring.change(discountId, {
          ...productsAndPeriod,
          percentage: discountValue.percentage as number,
        });
      }
      this.editingId.set(null);
      this.discounts.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Popust nije moguće izmeniti.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async delete(discountId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.discountAuthoring.delete(discountId);
      this.discounts.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Popust nije moguće obrisati.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async endEarly(discountId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.discountAuthoring.endEarly(discountId);
      this.discounts.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Popust nije moguće prevremeno završiti.'));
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
