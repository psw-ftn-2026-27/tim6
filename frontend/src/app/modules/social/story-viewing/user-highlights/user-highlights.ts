import { httpResource } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { StoryDto } from '../../api/social-api-types';
import { StoryViewer } from '../story-viewer/story-viewer';
import { StoryViewing } from '../story-viewing';

@Component({
  imports: [RouterLink, StoryViewer],
  selector: 'app-user-highlights',
  styleUrl: './user-highlights.scss',
  templateUrl: './user-highlights.html',
})
export class UserHighlights {
  readonly userId = input.required<string>();

  private readonly storyViewing = inject(StoryViewing);

  // The server returns every highlight, expired ones included, from the oldest to the newest.
  protected readonly highlights = httpResource<StoryDto[]>(
    () => `/api/social/stories/users/${this.userId()}/highlights`,
  );

  // The current highlight is page state, not part of the address. Highlights make no
  // difference between viewed and unviewed ones, so the page starts from the oldest.
  private readonly chosenIndex = signal(0);
  protected readonly index = computed(() => {
    const highlights = this.highlights.hasValue() ? this.highlights.value() : [];
    return Math.min(this.chosenIndex(), highlights.length - 1);
  });
  protected readonly highlight = computed(() => {
    const highlights = this.highlights.hasValue() ? this.highlights.value() : [];
    return highlights[this.index()] ?? null;
  });
  private readonly highlightId = computed(() => this.highlight()?.id ?? null);

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  constructor() {
    // The highlight on screen drives a write to the server: it becomes viewed when it is
    // shown. The effect runs again only when another highlight is shown, not after a reload.
    effect(() => {
      const highlightId = this.highlightId();
      if (highlightId !== null) {
        void this.recordView(highlightId);
      }
    });
  }

  protected previous(): void {
    this.error.set(null);
    this.chosenIndex.set(this.index() - 1);
  }

  protected next(): void {
    this.error.set(null);
    this.chosenIndex.set(this.index() + 1);
  }

  protected async toggleLike(): Promise<void> {
    const highlight = this.highlight();
    if (highlight === null) {
      return;
    }
    this.pending.set(true);
    this.error.set(null);
    try {
      if (highlight.isLiked) {
        await this.storyViewing.removeLike(highlight.id);
      } else {
        await this.storyViewing.like(highlight.id);
      }
      this.highlights.reload();
    } catch (failure) {
      this.error.set(
        serverMessage(
          failure,
          highlight.isLiked ? 'Could not remove the like.' : 'Could not like the highlight.',
        ),
      );
    } finally {
      this.pending.set(false);
    }
  }

  // A failed view shows no message, because the follower clicked nothing;
  // the view is sent again the next time the highlight is shown.
  private async recordView(highlightId: string): Promise<void> {
    try {
      await this.storyViewing.recordView(highlightId);
    } catch {
      // Nothing to show.
    }
  }
}
