import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { apply, form } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { ProductGroupPricesDto } from '../../api/payment-api-types';
import { GroupPriceAuthoring } from '../group-price-authoring';
import { GroupPriceCard } from '../group-price-card/group-price-card';
import {
  GroupPriceFields,
  GroupPriceTierInput,
  groupPriceTiersSchema,
  toGroupPriceTierDtos,
} from '../group-price-fields/group-price-fields';

@Component({
  imports: [GroupPriceCard, GroupPriceFields, RouterLink],
  selector: 'app-group-price-list',
  styleUrl: './group-price-list.scss',
  templateUrl: './group-price-list.html',
})
export class GroupPriceList {
  private readonly groupPriceAuthoring = inject(GroupPriceAuthoring);

  protected readonly products = httpResource<ProductGroupPricesDto[]>(
    () => '/api/payment/products/group-prices',
  );

  protected readonly pending = signal(false);
  // A refused removal is shown above the list; a refused save, on the form.
  protected readonly error = signal<string | null>(null);
  protected readonly formError = signal<string | null>(null);

  // The tour whose scale is being edited, or null while the form section is closed.
  protected readonly editing = signal<ProductGroupPricesDto | null>(null);

  protected readonly form = form(
    signal({ tiers: [] as GroupPriceTierInput[] }),
    (path) => {
      apply(path.tiers, groupPriceTiersSchema);
    },
  );

  // Fills the form with the scale of the clicked tour.
  protected startEdit(product: ProductGroupPricesDto): void {
    this.error.set(null);
    this.formError.set(null);
    this.editing.set(product);
    this.form().reset({ tiers: product.tiers.map((tier) => ({ ...tier })) });
  }

  protected cancelEdit(): void {
    this.editing.set(null);
    this.formError.set(null);
  }

  protected async save(event: Event): Promise<void> {
    event.preventDefault();
    const product = this.editing();
    if (product === null) {
      return;
    }
    if (!this.form().valid()) {
      this.form().markAsTouched();
      return;
    }

    this.pending.set(true);
    this.formError.set(null);
    try {
      await this.groupPriceAuthoring.setScale(product.productId, {
        tiers: toGroupPriceTierDtos(this.form.tiers().value()),
      });
      this.editing.set(null);
      this.products.reload();
    } catch (failure) {
      this.formError.set(serverMessage(failure, 'Grupnu cenu nije moguće izmeniti.'));
    } finally {
      this.pending.set(false);
    }
  }

  protected async remove(productId: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await this.groupPriceAuthoring.removeScale(productId);
      // Saving the form of a removed scale would create it again.
      if (this.editing()?.productId === productId) {
        this.cancelEdit();
      }
      this.products.reload();
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Grupnu cenu nije moguće ukloniti.'));
    } finally {
      this.pending.set(false);
    }
  }
}
