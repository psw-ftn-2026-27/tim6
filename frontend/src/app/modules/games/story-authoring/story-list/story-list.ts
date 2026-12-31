import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmptyState } from '../../../../shared/empty-state/empty-state';
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';
import { StorySummaryDto } from '../../api/games-api-types';

// The administrator's list of stories, the newest first. Everything is changed on a story's page.
@Component({
  imports: [EmptyState, ListState, RouterLink],
  selector: 'app-story-list',
  styleUrl: './story-list.scss',
  templateUrl: './story-list.html',
})
export class StoryList {
  protected readonly stories = httpResource<StorySummaryDto[]>(() => '/api/games/stories');

  protected readonly loadError = computed(() =>
    this.stories.error() && !this.stories.isLoading()
      ? serverMessage(this.stories.error(), 'The stories could not be loaded.')
      : null,
  );

  protected tryAgain(): void {
    this.stories.reload();
  }
}
