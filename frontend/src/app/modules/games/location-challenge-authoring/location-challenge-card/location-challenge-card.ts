import { DatePipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { LocationChallengeDto, ThemeAndDurationDto } from '../../api/games-api-types';
import { ThemeAndDurationForm } from '../../challenge-themes/theme-and-duration-form/theme-and-duration-form';

// An action on the card that asks for confirmation first. "republish" and "publish" call
// the same server command; they differ only in the button and the question.
export type LocationChallengeAction = 'publish' | 'republish' | 'retire' | 'archive' | 'delete';

@Component({
  imports: [DatePipe, GeographicMap, ThemeAndDurationForm],
  selector: 'app-location-challenge-card',
  styleUrl: './location-challenge-card.scss',
  templateUrl: './location-challenge-card.html',
})
export class LocationChallengeCard {
  readonly challenge = input.required<LocationChallengeDto>();
  readonly confirming = input<LocationChallengeAction | null>(null);
  readonly pending = input(false);
  readonly themeFormOpen = input(false);

  readonly edit = output<void>();
  readonly startAction = output<LocationChallengeAction>();
  readonly confirmAction = output<LocationChallengeAction>();
  readonly cancelAction = output<void>();
  readonly openThemeForm = output<void>();
  readonly saveThemeAndDuration = output<ThemeAndDurationDto>();
  readonly cancelThemeForm = output<void>();

  // The start location, when it is set, and every hidden point.
  protected readonly pins = computed<MapPin[]>(() => {
    const challenge = this.challenge();
    const hiddenPoints = challenge.hiddenPoints.map((point) => point.location);
    return challenge.location === null ? hiddenPoints : [challenge.location, ...hiddenPoints];
  });

  protected confirm(): void {
    const action = this.confirming();
    if (action !== null) {
      this.confirmAction.emit(action);
    }
  }
}
