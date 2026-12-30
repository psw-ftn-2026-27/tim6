import { Component, computed, input, output } from '@angular/core';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { ChallengeStatus, QuizDto, ThemeAndDurationDto } from '../../api/games-api-types';
import { ThemeAndDurationForm } from '../../challenge-themes/theme-and-duration-form/theme-and-duration-form';

// What the administrator can and cannot change once a quiz has been published. Written after
// "The" or "the", so that it fits both a sentence of its own and the end of one.
const LOCKED_PARTS =
  'name, instructions, XP, questions and location are permanently locked; ' +
  'the theme and duration can still be changed.';

// What each status means. The card shows the text of its quiz's status, and the quiz list shows
// all four in "About quiz statuses".
export const QUIZ_STATUS_DESCRIPTIONS: Record<ChallengeStatus, string> = {
  Draft:
    'Explorers do not see it. It can be edited, deleted and published; publishing needs a location.',
  Published: `Explorers see it. The ${LOCKED_PARTS} It can be retired.`,
  Retired: `Explorers do not see it. The ${LOCKED_PARTS} It can be republished or archived.`,
  Archived: 'Explorers do not see it. It can only be deleted.',
};

// An action on the card that asks for confirmation first. "republish" and "publish" call
// the same server command; they differ only in the button and the question.
export type QuizAction = 'publish' | 'republish' | 'retire' | 'archive' | 'delete';

@Component({
  imports: [GeographicMap, ThemeAndDurationForm],
  selector: 'app-quiz-card',
  styleUrl: './quiz-card.scss',
  templateUrl: './quiz-card.html',
})
export class QuizCard {
  readonly quiz = input.required<QuizDto>();
  readonly confirming = input<QuizAction | null>(null);
  readonly pending = input(false);
  readonly themeFormOpen = input(false);

  readonly edit = output<void>();
  readonly startAction = output<QuizAction>();
  readonly confirmAction = output<QuizAction>();
  readonly cancelAction = output<void>();
  readonly openThemeForm = output<void>();
  readonly saveThemeAndDuration = output<ThemeAndDurationDto>();
  readonly cancelThemeForm = output<void>();

  protected readonly lockedParts = LOCKED_PARTS;
  protected readonly statusDescription = computed(
    () => QUIZ_STATUS_DESCRIPTIONS[this.quiz().status],
  );

  protected readonly pins = computed<MapPin[]>(() => {
    const location = this.quiz().location;
    return location === null ? [] : [location];
  });

  protected confirm(): void {
    const action = this.confirming();
    if (action !== null) {
      this.confirmAction.emit(action);
    }
  }
}
