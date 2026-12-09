import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth/auth';
import { CompletedChallengeDto, ExplorerLevelDto } from '../api/games-api-types';
import { LevelSummary } from './level-summary/level-summary';

@Component({
  imports: [LevelSummary, RouterLink],
  selector: 'app-games-home',
  template: `
    <div class="stack">
      <h1>Games</h1>
      @if (isAdministrator()) {
        <p>Create and manage the challenges explorers solve in the city.</p>
        <div class="grid">
          <section class="card stack">
            <h2>Social challenges</h2>
            <p>Explorers gather at a place during a time of day to solve it together.</p>
            <a class="button" routerLink="/games/challenges">Manage</a>
          </section>
          <section class="card stack">
            <h2>Location challenges</h2>
            <p>Explorers find hidden places from their photos, starting from a location.</p>
            <a class="button" routerLink="/games/location-challenges">Manage</a>
          </section>
          <section class="card stack">
            <h2>Quizzes</h2>
            <p>Explorers answer questions at a place to earn XP.</p>
            <a class="button" routerLink="/games/quizzes">Manage</a>
          </section>
        </div>
      }
      @if (isExplorer()) {
        <div class="actions">
          <a class="button" routerLink="/games/challenge-map">Challenges</a>
          <a class="button" routerLink="/games/location-challenges/available">Location challenges</a>
        </div>

        @if (level.hasValue()) {
          <app-level-summary [level]="level.value()" />
        }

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
            <a class="button" routerLink="/games/completed-challenges">See all</a>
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

  // The explorer's level. Only explorers send the request; a failed request shows no section,
  // and the rest of the page stays.
  protected readonly level = httpResource<ExplorerLevelDto>(() =>
    this.isExplorer() ? '/api/games/explorer-experiences/mine' : undefined,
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
