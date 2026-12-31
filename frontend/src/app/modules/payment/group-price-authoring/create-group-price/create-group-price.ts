import { httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, apply, form, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { ProductDto } from '../../api/payment-api-types';
import { GroupPriceAuthoring } from '../group-price-authoring';
import {
  GroupPriceFields,
  emptyGroupPriceTier,
  groupPriceTiersSchema,
  toGroupPriceTierDtos,
} from '../group-price-fields/group-price-fields';

@Component({
  imports: [FormField, GroupPriceFields, RouterLink],
  selector: 'app-create-group-price',
  styleUrl: './create-group-price.scss',
  templateUrl: './create-group-price.html',
})
export class CreateGroupPrice {
  private readonly groupPriceAuthoring = inject(GroupPriceAuthoring);
  private readonly router = inject(Router);

  // Only the author's tours in offer that do not have a scale yet.
  protected readonly products = httpResource<ProductDto[]>(
    () => '/api/payment/products/without-group-price',
  );
  protected readonly hasProducts = computed(
    () => this.products.hasValue() && this.products.value().length > 0,
  );

  protected readonly form = form(
    signal({ productId: '', tiers: [emptyGroupPriceTier()] }),
    (path) => {
      required(path.productId, { message: 'Izaberite turu.' });
      apply(path.tiers, groupPriceTiersSchema);
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.form().valid()) {
      this.form().markAsTouched();
      return;
    }

    this.pending.set(true);
    this.error.set(null);
    try {
      await this.groupPriceAuthoring.setScale(this.form.productId().value(), {
        tiers: toGroupPriceTierDtos(this.form.tiers().value()),
      });
      await this.router.navigate(['/payment/group-prices']);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Grupnu cenu nije moguće napraviti.'));
    } finally {
      this.pending.set(false);
    }
  }
}
