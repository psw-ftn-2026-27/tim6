import { httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../../core/auth/auth';
import { serverMessage } from '../../../../shared/util/server-message';
import { CompanionRecommendationsDto } from '../../api/social-api-types';
import { SocialMenu } from '../../social-home/social-menu/social-menu';
import { Following } from '../following';

@Component({
  imports: [RouterLink, SocialMenu],
  selector: 'app-companion-recommendations',
  styleUrl: './companion-recommendations.scss',
  templateUrl: './companion-recommendations.html',
})
export class CompanionRecommendations {
  private readonly following = inject(Following);
  protected readonly auth = inject(Auth);

  protected readonly recommendations = httpResource<CompanionRecommendationsDto>(
    () => '/api/social/companion-recommendations',
  );

  // One position per star of the 1–5 rating; positions up to the rating are filled.
  protected readonly starPositions = [1, 2, 3, 4, 5];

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
