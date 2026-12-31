import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { MapCoordinate } from '../../../../shared/geographic-map/geographic-map';
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';
import { EpisodeDto, EpisodeMoveDirection, StoryDto } from '../../api/games-api-types';
import { CoinIcon } from '../../coins/coin-icon/coin-icon';
import { EpisodeCard } from '../episode-card/episode-card';
import {
  EpisodeFields,
  EpisodeInput,
  emptyEpisode,
  episodeSchema,
  toEpisodeContentDto,
  toEpisodeInput,
} from '../episode-fields/episode-fields';
import { StoryAuthoring } from '../story-authoring';
import {
  EMPTY_STORY_DETAILS,
  StoryDetailsFields,
  StoryDetailsInput,
  storyDetailsSchema,
  toStoryDetailsDto,
} from '../story-details-fields/story-details-fields';
import { ConfirmedStoryAction, StoryAction, StoryOverview } from '../story-overview/story-overview';

// The section open on the page: the basic data or one episode. At most one is open at a time.
type OpenSection = 'details' | 'episode' | null;

// One story with its episodes. While the story is a draft, its basic data and episodes are changed
// here, one section at a time; the actions on its status are here in every status.
@Component({
  imports: [
    CoinIcon,
    EpisodeCard,
    EpisodeFields,
    ListState,
    RouterLink,
    StoryDetailsFields,
    StoryOverview,
  ],
  selector: 'app-story-detail',
  styleUrl: './story-detail.scss',
  templateUrl: './story-detail.html',
})
export class StoryDetail {
  private readonly storyAuthoring = inject(StoryAuthoring);
  private readonly router = inject(Router);

  readonly id = input.required<string>();

  protected readonly story = httpResource<StoryDto>(() => `/api/games/stories/${this.id()}`);
  protected readonly loadError = computed(() =>
    this.story.error() && !this.story.isLoading()
      ? serverMessage(this.story.error(), 'The story could not be loaded.')
      : null,
  );
  protected readonly editable = computed(
    () => this.story.hasValue() && this.story.value().status === 'Draft',
  );

  // A section closes by itself when the story turns out to be published in the meantime.
  private readonly requestedSection = signal<OpenSection>(null);
  protected readonly section = computed(() => (this.editable() ? this.requestedSection() : null));
  // The episode being edited; null while a new episode is entered.
  protected readonly editingEpisodeId = signal<string | null>(null);
  // The first episode is free, so its form has no price.
  protected readonly enteringFirstEpisode = computed(() => {
    const episodes = this.story.hasValue() ? this.story.value().episodes : [];
    const editingId = this.editingEpisodeId();
    return editingId === null ? episodes.length === 0 : episodes[0]?.id === editingId;
  });

  // At most one confirmation is open: for the story or for deleting one episode.
  protected readonly confirmingAction = signal<ConfirmedStoryAction | null>(null);
  protected readonly removingEpisodeId = signal<string | null>(null);
  protected readonly confirmationError = signal<string | null>(null);

  protected readonly pending = signal(false);
  // The server's refusal of saving the open section, shown in its form.
  protected readonly formError = signal<string | null>(null);
  // The refusal of an action without a form or a confirmation.
  private readonly actionError = signal<string | null>(null);
  // When the section has closed by itself, the refusal of its saving is shown on the page.
  protected readonly pageError = computed(
    () => this.actionError() ?? (this.section() === null ? this.formError() : null),
  );
  // The buttons wait while a command runs, the story is read again or a section is open.
  protected readonly busy = computed(
    () => this.pending() || this.story.isLoading() || this.section() !== null,
  );

  protected readonly detailsForm = form(
    signal<StoryDetailsInput>({ ...EMPTY_STORY_DETAILS }),
    storyDetailsSchema,
  );
  protected readonly episodeForm = form(signal<EpisodeInput>(emptyEpisode()), episodeSchema);

  protected tryAgain(): void {
    this.story.reload();
  }

  protected openDetails(story: StoryDto): void {
    this.closeAll();
    this.detailsForm().reset({
      name: story.name,
      xp: story.xp,
      releaseGapInDays: story.releaseGapInDays,
      finalText: story.finalText ?? '',
    });
    this.requestedSection.set('details');
  }

  // A new episode when episode is null; otherwise the form is filled with the saved episode.
  protected openEpisode(episode: EpisodeDto | null): void {
    this.closeAll();
    this.editingEpisodeId.set(episode?.id ?? null);
    this.episodeForm().reset(episode === null ? emptyEpisode() : toEpisodeInput(episode));
    this.requestedSection.set('episode');
  }

  protected cancelSection(): void {
    this.closeAll();
  }

  protected async saveDetails(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.detailsForm().valid() || this.pending()) {
      return;
    }
    await this.runSave('The details were not saved.', () =>
      this.storyAuthoring.editDetails(this.id(), toStoryDetailsDto(this.detailsForm().value())),
    );
  }

  protected async saveEpisode(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.episodeForm().valid() || this.pending()) {
      return;
    }
    const dto = toEpisodeContentDto(this.episodeForm().value(), this.enteringFirstEpisode());
    const episodeId = this.editingEpisodeId();
    await this.runSave('The episode was not saved.', async () => {
      if (episodeId === null) {
        await this.storyAuthoring.addEpisode(this.id(), dto);
      } else {
        await this.storyAuthoring.editEpisode(this.id(), episodeId, dto);
      }
    });
  }

  // A map click is not typed text, so the page stores the chosen location in the form.
  protected selectLocation(coordinate: MapCoordinate): void {
    this.episodeForm
      .location()
      .value.set({ latitude: coordinate.latitude, longitude: coordinate.longitude });
  }

  protected addOption(): void {
    this.episodeForm.question
      .options()
      .value.update((options) => [...options, { text: '', isCorrect: false }]);
  }

  // Removing the correct answer marks the first remaining one, so one stays marked.
  protected removeOption(optionIndex: number): void {
    this.episodeForm.question.options().value.update((options) => {
      const remaining = options.filter((_, index) => index !== optionIndex);
      if (remaining.some((option) => option.isCorrect)) {
        return remaining;
      }
      return remaining.map((option, index) => ({ text: option.text, isCorrect: index === 0 }));
    });
  }

  protected markCorrect(optionIndex: number): void {
    this.episodeForm.question
      .options()
      .value.update((options) =>
        options.map((option, index) => ({ text: option.text, isCorrect: index === optionIndex })),
      );
  }

  protected async moveEpisode(episodeId: string, direction: EpisodeMoveDirection): Promise<void> {
    await this.runAction('The episode was not moved.', () =>
      this.storyAuthoring.moveEpisode(this.id(), episodeId, direction),
    );
  }

  protected startRemove(episodeId: string): void {
    this.closeAll();
    this.removingEpisodeId.set(episodeId);
  }

  protected async removeEpisode(episodeId: string): Promise<void> {
    this.pending.set(true);
    this.confirmationError.set(null);
    try {
      await this.storyAuthoring.removeEpisode(this.id(), episodeId);
      this.closeAll();
      this.story.reload();
    } catch (failure) {
      this.showConfirmationFailure(failure, 'The episode was not deleted.');
    } finally {
      this.pending.set(false);
    }
  }

  // Retiring can be undone, so it runs at once; every other action asks first.
  protected async startAction(action: StoryAction): Promise<void> {
    if (action === 'retire') {
      await this.runAction('The story was not retired.', () =>
        this.storyAuthoring.retire(this.id()),
      );
      return;
    }
    this.closeAll();
    this.confirmingAction.set(action);
  }

  protected async confirmAction(action: ConfirmedStoryAction): Promise<void> {
    this.pending.set(true);
    this.confirmationError.set(null);
    try {
      switch (action) {
        case 'publish':
        case 'republish':
          await this.storyAuthoring.publish(this.id());
          break;
        case 'archive':
          await this.storyAuthoring.archive(this.id());
          break;
        case 'delete':
          await this.storyAuthoring.delete(this.id());
          // The story is gone, so there is nothing to read again here.
          await this.router.navigate(['/games/stories']);
          return;
      }
      this.closeAll();
      this.story.reload();
    } catch (failure) {
      this.showConfirmationFailure(failure, 'The action was not completed.');
    } finally {
      this.pending.set(false);
    }
  }

  // After a refusal the page does not know whether the shown story is still current.
  protected cancelConfirmation(): void {
    const failed = this.confirmationError() !== null;
    this.closeAll();
    if (failed) {
      this.story.reload();
    }
  }

  // Saves the open section. On a refusal the administrator stays in the form with what they
  // entered, and the story is read again, because it may have been published in the meantime.
  private async runSave(fallback: string, save: () => Promise<void>): Promise<void> {
    this.pending.set(true);
    this.formError.set(null);
    try {
      await save();
      this.closeAll();
    } catch (failure) {
      this.formError.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
      this.story.reload();
    }
  }

  // Runs an action that needs no confirmation and reads the story again, after a refusal too.
  private async runAction(fallback: string, action: () => Promise<void>): Promise<void> {
    this.closeAll();
    this.pending.set(true);
    try {
      await action();
    } catch (failure) {
      this.actionError.set(serverMessage(failure, fallback));
    } finally {
      this.pending.set(false);
      this.story.reload();
    }
  }

  // The refusal stays in the confirmation, unless what it asks about no longer exists.
  private showConfirmationFailure(failure: unknown, fallback: string): void {
    const message = serverMessage(failure, fallback);
    if (failure instanceof HttpErrorResponse && failure.status === 404) {
      this.closeAll();
      this.actionError.set(message);
      this.story.reload();
    } else {
      this.confirmationError.set(message);
    }
  }

  // Closes the open section or confirmation and removes the messages of the previous action.
  private closeAll(): void {
    this.requestedSection.set(null);
    this.editingEpisodeId.set(null);
    this.confirmingAction.set(null);
    this.removingEpisodeId.set(null);
    this.formError.set(null);
    this.confirmationError.set(null);
    this.actionError.set(null);
  }
}
