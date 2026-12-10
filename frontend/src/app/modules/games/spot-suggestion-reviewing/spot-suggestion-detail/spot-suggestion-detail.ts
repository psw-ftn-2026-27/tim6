import { httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { FormField, form, pattern, required } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { GeographicMap, MapCircle, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { serverMessage } from '../../../../shared/util/server-message';
import { SpotSuggestionDetailDto } from '../../api/games-api-types';
import { SpotSuggestionReviewing } from '../spot-suggestion-reviewing';
import { SuggestionContent } from '../suggestion-content/suggestion-content';

// The server returns the spot bank entries and challenges within this distance.
const SURROUNDINGS_METERS = 200;

// One suggestion with its surroundings. A pending one is approved or rejected here; after a
// decision the administrator goes back to the list, and a refused decision stays on this page
// with the server's message.
@Component({
  imports: [FormField, GeographicMap, RouterLink, SuggestionContent],
  selector: 'app-spot-suggestion-detail',
  styleUrl: './spot-suggestion-detail.scss',
  templateUrl: './spot-suggestion-detail.html',
})
export class SpotSuggestionDetail {
  private readonly reviewing = inject(SpotSuggestionReviewing);
  private readonly router = inject(Router);

  // The suggestion id from the route /games/spot-suggestions/:id.
  readonly id = input.required<string>();

  protected readonly suggestion = httpResource<SpotSuggestionDetailDto>(
    () => `/api/games/spot-suggestions/${this.id()}`,
  );
  protected readonly loadError = computed(() =>
    this.suggestion.error()
      ? serverMessage(this.suggestion.error(), 'The suggestion could not be loaded.')
      : null,
  );

  // The suggestion, then the spot bank entries and the challenges around it.
  protected readonly pins = computed<MapPin[]>(() => {
    if (!this.suggestion.hasValue()) {
      return [];
    }
    const suggestion = this.suggestion.value();
    return [
      suggestion.location,
      ...suggestion.nearbySpotBankEntries.map((entry) => entry.location),
      ...suggestion.nearbyChallenges.map((challenge) => challenge.location),
    ];
  });

  // The surroundings the server searched, with the suggestion in the center.
  protected readonly circle = computed<MapCircle | null>(() =>
    this.suggestion.hasValue()
      ? { center: this.suggestion.value().location, radiusMeters: SURROUNDINGS_METERS }
      : null,
  );

  protected readonly pending = signal(false);
  // A refused approval, shown above the buttons.
  protected readonly decisionError = signal<string | null>(null);
  protected readonly rejectOpen = signal(false);
  // A refused rejection, shown above the reason field.
  protected readonly rejectError = signal<string | null>(null);

  protected readonly rejectForm = form(signal({ reason: '' }), (path) => {
    // required rejects only an empty value; pattern also rejects one made of spaces only, as
    // the server does. pattern skips an empty value, so only one message shows.
    required(path.reason, { message: 'A reason is required.' });
    pattern(path.reason, /\S/, { message: 'A reason is required.' });
  });

  protected async approve(): Promise<void> {
    this.pending.set(true);
    this.decisionError.set(null);
    try {
      await this.reviewing.approve(this.id());
    } catch (failure) {
      this.decisionError.set(serverMessage(failure, 'The suggestion could not be approved.'));
      // A refusal usually means the suggestion changed meanwhile, so the page shows its new state.
      this.suggestion.reload();
      return;
    } finally {
      this.pending.set(false);
    }
    await this.router.navigate(['/games/spot-suggestions']);
  }

  protected openReject(): void {
    this.decisionError.set(null);
    this.rejectOpen.set(true);
  }

  // Closes the section and forgets the reason typed so far.
  protected cancelReject(): void {
    this.rejectOpen.set(false);
    this.rejectError.set(null);
    this.rejectForm().reset({ reason: '' });
  }

  protected async confirmReject(event: Event): Promise<void> {
    event.preventDefault();
    this.pending.set(true);
    this.rejectError.set(null);
    try {
      await this.reviewing.reject(this.id(), { reason: this.rejectForm.reason().value() });
    } catch (failure) {
      this.rejectError.set(serverMessage(failure, 'The suggestion could not be rejected.'));
      this.suggestion.reload();
      return;
    } finally {
      this.pending.set(false);
    }
    await this.router.navigate(['/games/spot-suggestions']);
  }
}
