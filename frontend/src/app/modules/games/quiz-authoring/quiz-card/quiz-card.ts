import { Component, computed, input, output } from '@angular/core';
import { GeographicMap, MapPin } from '../../../../shared/geographic-map/geographic-map';
import { ChallengeStatus, QuizDto } from '../../api/games-api-types';

// What each status means for explorers and which actions remain. The card shows its quiz's
// line under the status, and the quiz list shows all four in its "About quiz statuses" section.
export const quizStatusDescriptions: Record<ChallengeStatus, string> = {
  Draft:
    'Explorers do not see it. It can be edited, deleted and published; publishing needs a location.',
  Published: 'Explorers see it. It can no longer be edited; it can only be retired.',
  Retired: 'Explorers do not see it. It cannot be edited; it can be republished or archived.',
  Archived: 'Explorers do not see it. It can only be deleted.',
};

// An action on the card that asks for confirmation first. "republish" and "publish" call
// the same server command; they differ only in the button and the question.
export type QuizAction = 'publish' | 'republish' | 'retire' | 'archive' | 'delete';

@Component({
  imports: [GeographicMap],
  selector: 'app-quiz-card',
  styleUrl: './quiz-card.scss',
  templateUrl: './quiz-card.html',
})
export class QuizCard {
  readonly quiz = input.required<QuizDto>();
  readonly confirming = input<QuizAction | null>(null);
  readonly pending = input(false);

  readonly edit = output<void>();
  readonly startAction = output<QuizAction>();
  readonly confirmAction = output<QuizAction>();
  readonly cancelAction = output<void>();

  protected readonly statusDescription = computed(() => quizStatusDescriptions[this.quiz().status]);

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
