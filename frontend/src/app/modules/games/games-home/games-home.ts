import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth/auth';
import { CompletedChallengeDto } from '../api/games-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-games-home',
  template: `
    <div class="stack">
      <h1>Games</h1>
      @if (isAdministrator()) {
        <div class="actions">
          <a class="button" routerLink="/games/challenges">Upravljanje izazovima</a>
          <a class="button" routerLink="/games/quizzes">Manage quizzes</a>
          <a class="button" routerLink="/games/location-challenges">Manage location challenges</a>
        </div>
      }
      @if (isExplorer()) {
        <div class="actions">
          <a class="button" routerLink="/games/challenge-map">Challenges</a>
          <a class="button" routerLink="/games/location-challenges/available">Location challenges</a>
        </div>

        @if (recentlyFinished().length > 0) {
          <section class="card stack">
            <h2>Recently finished</h2>
            <ul>
              @for (challenge of recentlyFinished(); track challenge.challengeId) {
                <li>
                  {{ challenge.name }} ·
                  @switch (challenge.kind) {
                    @case ('SocialChallenge') {
                      Social
                    }
                    @case ('LocationChallenge') {
                      Location
                    }
                    @case ('Quiz') {
                      Quiz
                    }
                  }
                  · {{ challenge.earnedXp }} XP
                </li>
              }
            </ul>
            <a routerLink="/games/completed-challenges">See all</a>
          </section>
        }
      }
    </div>
  `,
})
export class GamesHome {
  private readonly auth = inject(Auth);

  protected readonly isAdministrator = computed(
    () => this.auth.user()?.roles.includes('administrator') ?? false,
  );

  protected readonly isExplorer = computed(
    () => this.auth.user()?.roles.includes('explorer') ?? false,
  );

  // The same list as /games/completed-challenges, newest first. Only explorers send the request.
  protected readonly completed = httpResource<CompletedChallengeDto[]>(() =>
    this.isExplorer() ? '/api/games/completed-challenges' : undefined,
  );

  // A failed request shows no section, like an empty list, and the rest of the page stays.
  protected readonly recentlyFinished = computed<CompletedChallengeDto[]>(() =>
    this.completed.hasValue() ? this.completed.value().slice(0, 3) : [],
  );
}
