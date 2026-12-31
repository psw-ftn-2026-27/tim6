import { DatePipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Confirmation } from '../../../../shared/confirmation/confirmation';
import { StoryDto } from '../../api/games-api-types';

// An action on the story's status. "republish" and "publish" call the same server command; they
// differ only in the button and the question.
export type StoryAction = 'publish' | 'republish' | 'retire' | 'archive' | 'delete';

// "retire" can be undone by republishing, so it is the only action without a confirmation.
export type ConfirmedStoryAction = Exclude<StoryAction, 'retire'>;

interface ConfirmationTexts {
  verb: string;
  consequence: string;
  pendingLabel: string;
  irreversible: boolean;
}

const CONFIRMATIONS: Record<ConfirmedStoryAction, ConfirmationTexts> = {
  publish: {
    verb: 'Publish',
    consequence: 'After publishing, the story and its episodes can no longer be changed.',
    pendingLabel: 'Publishing...',
    irreversible: true,
  },
  republish: {
    verb: 'Republish',
    consequence: 'The story is published again. Its release schedule does not move.',
    pendingLabel: 'Republishing...',
    irreversible: false,
  },
  archive: {
    verb: 'Archive',
    consequence: 'An archived story cannot be published again, only deleted.',
    pendingLabel: 'Archiving...',
    irreversible: true,
  },
  delete: {
    verb: 'Delete',
    consequence: 'The story and its episodes will be permanently deleted.',
    pendingLabel: 'Deleting...',
    irreversible: true,
  },
};

// The basic data of a story on its page, with the actions its status allows.
@Component({
  imports: [Confirmation, DatePipe, RouterLink],
  selector: 'app-story-overview',
  styleUrl: './story-overview.scss',
  templateUrl: './story-overview.html',
})
export class StoryOverview {
  readonly story = input.required<StoryDto>();
  readonly confirming = input<ConfirmedStoryAction | null>(null);
  // The confirmed command is running.
  readonly pending = input(false);
  readonly disabled = input(false);
  // The server's refusal of the confirmed action, shown inside the confirmation.
  readonly confirmationError = input<string | null>(null);

  readonly editDetails = output<void>();
  readonly startAction = output<StoryAction>();
  readonly confirmAction = output<ConfirmedStoryAction>();
  readonly cancelAction = output<void>();

  protected readonly confirmation = computed(() => {
    const action = this.confirming();
    return action === null ? null : { action, ...CONFIRMATIONS[action] };
  });
}
