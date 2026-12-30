import { DatePipe } from '@angular/common';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, min, pattern, required, validate } from '@angular/forms/signals';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { PageResult } from '../../../../shared/api/page-result';
import { serverMessage } from '../../../../shared/util/server-message';
import {
  GiftCardDto,
  GroupPurchaseDetailsDto,
  GroupPurchaseStatus,
} from '../../api/payment-api-types';
import { GroupPurchasing } from '../group-purchasing';

// The largest page the server sends, so the select offers the cards without paging.
const GIFT_CARD_PAGE_SIZE = 100;

// The organizer and the invited friends use the same page; the organizer has more actions.
@Component({
  imports: [DatePipe, FormField, RouterLink],
  selector: 'app-group-purchase-details',
  styleUrl: './group-purchase-details.scss',
  templateUrl: './group-purchase-details.html',
})
export class GroupPurchaseDetails {
  private readonly groupPurchasing = inject(GroupPurchasing);
  private readonly auth = inject(Auth);

  // The group purchase id from the route /payment/group-purchases/:id.
  readonly id = input.required<string>();

  protected readonly groupPurchase = httpResource<GroupPurchaseDetailsDto>(
    () => `/api/payment/group-purchases/${this.id()}`,
  );
  // The server answers 404 also to a user who is not a participant.
  protected readonly notFound = computed(() => {
    const error = this.groupPurchase.error();
    return error instanceof HttpErrorResponse && error.status === 404;
  });

  protected readonly receivedGiftCards = httpResource<PageResult<GiftCardDto>>(
    () => `/api/payment/gift-cards/received?page=1&pageSize=${GIFT_CARD_PAGE_SIZE}`,
  );
  protected readonly validGiftCards = computed(() =>
    this.receivedGiftCards.hasValue()
      ? this.receivedGiftCards.value().items.filter((giftCard) => giftCard.status === 'Valid')
      : [],
  );

  // The share the current user already gave, or null before joining.
  protected readonly myShareAmount = computed(() => {
    if (!this.groupPurchase.hasValue()) {
      return null;
    }
    const userId = this.auth.user()?.id;
    const me = this.groupPurchase.value().participants.find((one) => one.userId === userId);
    return me?.shareAmount ?? null;
  });

  // The saved gift card when it is not among the valid ones (it expired or was used), so that
  // the select still shows it and changing only the amount does not silently drop it.
  protected readonly otherSavedGiftCardId = computed(() => {
    if (!this.groupPurchase.hasValue()) {
      return null;
    }
    const savedId = this.groupPurchase.value().myGiftCardId;
    return this.validGiftCards().some((giftCard) => giftCard.id === savedId) ? null : savedId;
  });

  protected readonly pending = signal(false);

  protected readonly friendForm = form(signal({ email: '' }), (path) => {
    required(path.email, { message: 'Imejl je obavezan.' });
    pattern(path.email, /^[^\s@]+@[^\s@]+\.[^\s@]+$/, { message: 'Unesite ispravan imejl.' });
  });
  protected readonly friendError = signal<string | null>(null);

  // An existing share is changed after "Promeni udeo"; before joining the form is always open.
  protected readonly editingShare = signal(false);
  protected readonly shareForm = form(
    signal({ amount: null as number | null, giftCardId: '' }),
    (path) => {
      required(path.amount, { message: 'Iznos je obavezan.' });
      min(path.amount, 1, { message: 'Iznos mora biti najmanje 1.' });
      validate(path.amount, ({ value }) => {
        const amount = value();
        if (amount === null || Number.isInteger(amount)) {
          return null;
        }
        return { kind: 'wholeNumber', message: 'Iznos mora biti ceo broj.' };
      });
    },
  );
  protected readonly shareError = signal<string | null>(null);

  protected readonly completeError = signal<string | null>(null);

  protected async addFriend(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.friendError.set(null);
    this.completeError.set(null);
    try {
      await this.groupPurchasing.addParticipant(this.id(), {
        email: this.friendForm.email().value(),
      });
      this.friendForm().reset({ email: '' });
      this.groupPurchase.reload();
    } catch (failure) {
      this.friendError.set(serverMessage(failure, 'Prijatelja nije moguće dodati.'));
    } finally {
      this.pending.set(false);
    }
  }

  // Fills the form with the saved share.
  protected startEditingShare(): void {
    this.shareError.set(null);
    this.shareForm().reset({
      amount: this.myShareAmount(),
      giftCardId: this.groupPurchase.value()?.myGiftCardId ?? '',
    });
    this.editingShare.set(true);
  }

  protected async contribute(event: Event): Promise<void> {
    event.preventDefault();
    const amount = this.shareForm.amount().value();
    if (amount === null) {
      return;
    }

    this.pending.set(true);
    this.shareError.set(null);
    this.completeError.set(null);
    try {
      await this.groupPurchasing.contribute(this.id(), {
        amount,
        giftCardId: this.shareForm.giftCardId().value() || null,
      });
      this.editingShare.set(false);
      this.groupPurchase.reload();
    } catch (failure) {
      this.shareError.set(serverMessage(failure, 'Udeo nije moguće sačuvati.'));
    } finally {
      this.pending.set(false);
    }
  }

  // The details are read again after a refusal too, to show who lacks coverage or already owns
  // the tour.
  protected async complete(): Promise<void> {
    this.pending.set(true);
    this.completeError.set(null);
    try {
      await this.groupPurchasing.complete(this.id());
    } catch (failure) {
      this.completeError.set(serverMessage(failure, 'Kupovinu nije moguće završiti.'));
    } finally {
      this.groupPurchase.reload();
      this.pending.set(false);
    }
  }

  protected statusLabel(status: GroupPurchaseStatus): string {
    switch (status) {
      case 'Open':
        return 'otvorena';
      case 'Completed':
        return 'završena';
      case 'Expired':
        return 'istekla';
    }
  }
}
