import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { serverMessage } from '../../../../shared/util/server-message';
import { CompanionRecommendationDto } from '../../api/social-api-types';
import { FollowTabs } from '../follow-tabs/follow-tabs';
import { Following } from '../following';

@Component({
  imports: [FollowTabs],
  selector: 'app-companion-recommendations',
  styleUrl: './companion-recommendations.scss',
  templateUrl: './companion-recommendations.html',
})
export class CompanionRecommendations {
  private readonly following = inject(Following);

  protected readonly recommendations = httpResource<CompanionRecommendationDto[]>(
    () => '/api/social/companion-recommendations',
  );

  protected readonly pending = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async accept(userId: string): Promise<void> {
    await this.run(() => this.following.sendFollowRequest(userId), 'Could not send the follow request.');
  }

  protected async decline(userId: string): Promise<void> {
    await this.run(
      () => this.following.dismissRecommendation(userId),
      'Could not decline the recommendation.',
    );
  }

  private async run(action: () => Promise<void>, errorMessage: string): Promise<void> {
    this.pending.set(true);
    this.error.set(null);
    try {
      await action();
    } catch (failure) {
      this.error.set(serverMessage(failure, errorMessage));
    } finally {
      // A failed command may still have changed the server state, so the list is re-read either way.
      this.recommendations.reload();
      this.pending.set(false);
    }
  }
}
