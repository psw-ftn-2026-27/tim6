import { httpResource } from '@angular/common/http';
import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { StoryInsightsDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-story-insights',
  styleUrl: './story-insights.scss',
  templateUrl: './story-insights.html',
})
export class StoryInsights {
  readonly storyId = input.required<string>();

  // The server lists every user once: first those who liked the story, then the others
  // who viewed it, the newest first in both parts. Another author's story answers 404.
  protected readonly insights = httpResource<StoryInsightsDto>(
    () => `/api/social/stories/mine/${this.storyId()}/insights`,
  );

  protected readonly errorMessage = computed(() =>
    serverMessage(this.insights.error(), 'Could not load the insights. Log in and try again.'),
  );
}
