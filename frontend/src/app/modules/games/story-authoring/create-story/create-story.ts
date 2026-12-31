import { Component, inject, signal } from '@angular/core';
import { form } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { StoryAuthoring } from '../story-authoring';
import {
  EMPTY_STORY_DETAILS,
  StoryDetailsFields,
  StoryDetailsInput,
  storyDetailsSchema,
  toStoryDetailsDto,
} from '../story-details-fields/story-details-fields';

// The basic data of a new story. After saving, the story's own page opens, where its episodes are
// added.
@Component({
  imports: [RouterLink, StoryDetailsFields],
  selector: 'app-create-story',
  styleUrl: './create-story.scss',
  templateUrl: './create-story.html',
})
export class CreateStory {
  private readonly storyAuthoring = inject(StoryAuthoring);
  private readonly router = inject(Router);

  protected readonly detailsForm = form(
    signal<StoryDetailsInput>({ ...EMPTY_STORY_DETAILS }),
    storyDetailsSchema,
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.detailsForm().valid() || this.pending()) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      const id = await this.storyAuthoring.create(toStoryDetailsDto(this.detailsForm().value()));
      await this.router.navigate(['/games/stories', id]);
    } catch (failure) {
      this.error.set(serverMessage(failure, 'The story was not saved.'));
    } finally {
      this.pending.set(false);
    }
  }
}
