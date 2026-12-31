import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EmptyState } from '../../../../shared/empty-state/empty-state';
import { ListState } from '../../../../shared/list-state/list-state';
import { serverMessage } from '../../../../shared/util/server-message';
import { AvailableStoryDto } from '../../api/games-api-types';

// The explorer's list of stories: the published ones and the ones they started.
@Component({
  imports: [EmptyState, ListState, RouterLink],
  selector: 'app-available-stories',
  styleUrl: './available-stories.scss',
  templateUrl: './available-stories.html',
})
export class AvailableStories {
  protected readonly stories = httpResource<AvailableStoryDto[]>(
    () => '/api/games/stories/available',
  );

  protected readonly loadError = computed(() =>
    this.stories.error() && !this.stories.isLoading()
      ? serverMessage(this.stories.error(), 'The stories could not be loaded.')
      : null,
  );

  protected tryAgain(): void {
    this.stories.reload();
  }
}
