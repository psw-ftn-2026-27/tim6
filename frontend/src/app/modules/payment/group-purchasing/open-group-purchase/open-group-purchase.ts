import { Component, inject, input, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { GroupPurchasing } from '../group-purchasing';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-open-group-purchase',
  styleUrl: './open-group-purchase.scss',
  templateUrl: './open-group-purchase.html',
})
export class OpenGroupPurchase {
  private readonly groupPurchasing = inject(GroupPurchasing);
  private readonly router = inject(Router);

  // The product id from the route /payment/group-purchases/new/:productId.
  readonly productId = input.required<string>();

  // Only the simple rules are checked here; a deadline in the past, the smallest share and the
  // available money are the server's rules, and its message is shown on the form.
  protected readonly form = form(
    signal({ deadline: '', amount: null as number | null }),
    (path) => {
      required(path.deadline, { message: 'Rok je obavezan.' });
      required(path.amount, { message: 'Udeo je obavezan.' });
      min(path.amount, 1, { message: 'Udeo mora biti najmanje 1.' });
      validate(path.amount, ({ value }) => {
        const amount = value();
        if (amount === null || Number.isInteger(amount)) {
          return null;
        }
        return { kind: 'wholeNumber', message: 'Udeo mora biti ceo broj.' };
      });
    },
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const amount = this.form.amount().value();
    if (amount === null) {
      return;
    }

    this.pending.set(true);
    this.error.set(null);
    try {
      // The field holds the organizer's local time; the server expects UTC. A gift card is chosen
      // later, in "Moj udeo" on the details page.
      const id = await this.groupPurchasing.open({
        productId: this.productId(),
        deadline: new Date(this.form.deadline().value()).toISOString(),
        amount,
        giftCardId: null,
      });
      await this.router.navigate(['/payment/group-purchases', id]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'Zajedničku kupovinu nije moguće otvoriti.'));
    } finally {
      this.pending.set(false);
    }
  }
}
