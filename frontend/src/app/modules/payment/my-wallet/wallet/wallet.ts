import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormField, form, min, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { TransactionType, WalletDto } from '../../api/payment-api-types';
import { MyWallet } from '../my-wallet';

@Component({
  imports: [FormField, RouterLink],
  selector: 'app-wallet',
  styleUrl: './wallet.scss',
  templateUrl: './wallet.html',
})
export class Wallet {
  private readonly myWallet = inject(MyWallet);

  protected readonly wallet = httpResource<WalletDto>(() => '/api/payment/wallets/mine');

  // The server answers 404 when the user opens this page before opening the wallet on /payment.
  protected readonly notFound = computed(() => {
    const error = this.wallet.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });

  // True while the top-up section is open below the balance card.
  protected readonly toppingUp = signal(false);

  protected readonly pending = signal(false);

  // The amount is a positive whole number (P1), with the same rules and messages as the
  // administrator's deposit form, so the form never sends zero, a negative or a decimal amount.
  protected readonly topUpForm = form(signal({ amount: null as number | null }), (path) => {
    required(path.amount, { message: 'Iznos je obavezan.' });
    min(path.amount, 1, { message: 'Iznos mora biti najmanje 1.' });
    validate(path.amount, ({ value }) => {
      const amount = value();
      if (amount === null || Number.isInteger(amount)) {
        return null;
      }
      return { kind: 'wholeNumber', message: 'Iznos mora biti ceo broj.' };
    });
  });

  protected readonly topUpError = signal<string | null>(null);

  protected startTopUp(): void {
    this.toppingUp.set(true);
    this.topUpError.set(null);
    this.topUpForm().reset({ amount: null });
  }

  protected stopTopUp(): void {
    this.toppingUp.set(false);
    this.topUpError.set(null);
  }

  protected async topUp(event: Event): Promise<void> {
    event.preventDefault();
    const amount = this.topUpForm.amount().value();
    if (amount === null) {
      return;
    }
    this.pending.set(true);
    this.topUpError.set(null);
    try {
      await this.myWallet.topUp({ amount });
      this.toppingUp.set(false);
      this.wallet.reload();
    } catch (failure) {
      // The section stays open, so the server's reason is shown above the amount field.
      this.topUpError.set(serverMessage(failure, 'Dopunu nije moguće izvršiti.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Every transaction shows its type (P5).
  protected typeLabel(type: TransactionType): string {
    switch (type) {
      case 'TopUp':
        return 'dopuna';
      case 'AdministratorDeposit':
        return 'uplata administratora';
      case 'Spending':
        return 'trošenje';
    }
  }

  // The server sends UTC time as "2026-11-12T09:30:00..."; the page shows "2026-11-12 09:30".
  protected time(value: string): string {
    return value.slice(0, 16).replace('T', ' ');
  }
}
