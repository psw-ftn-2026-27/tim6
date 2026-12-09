import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth/auth';
import { PageResult } from '../../../shared/api/page-result';
import {
  AvailableLocationChallengeDto,
  CompletedChallengeDto,
  ExplorerLevelDto,
  PartiallySolvedQuizDto,
} from '../api/games-api-types';
import { LevelSummary } from '../explorer-experiences/level-summary/level-summary';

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
        <p>Solve challenges around the city, earn XP and level up.</p>

        @if (level.hasValue()) {
          <app-level-summary [level]="level.value()" />
        }

        @if (inProgress().length > 0) {
          <section class="stack">
            <h2>Continue where you left off</h2>
            <div class="grid">
              @for (challenge of inProgress(); track challenge.id) {
                <article class="card stack">
                  <h3>{{ challenge.name }}</h3>
                  <p>
                    {{ challenge.foundHiddenPointCount }}/{{ challenge.hiddenPointCount }} places
                    found
                  </p>
                  <a
                    class="button button--primary"
                    [routerLink]="['/games/location-challenges', challenge.id, 'solve']"
                  >
                    Continue
                  </a>
                </article>
              }
            </div>
          </section>
        }

        @if (partiallySolved().length > 0) {
          <section class="stack">
            <h2>Try again</h2>
            <div class="grid">
              @for (quiz of partiallySolved(); track quiz.id) {
                <article class="card stack">
                  <h3>{{ quiz.name }}</h3>
                  <p>{{ quiz.earnedXp }}/{{ quiz.quizXp }} XP</p>
                  <p class="meta">Go to the quiz location to try again</p>
                  <a class="button button--primary" [routerLink]="['/games/quizzes', quiz.id, 'solve']">
                    Try again
                  </a>
                </article>
              }
            </div>
          </section>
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

        <div class="grid">
          <section class="card stack">
            <h2>Location challenges</h2>
            <p>Find the places in the photos.</p>
            <a class="button" routerLink="/games/location-challenges/available">Open</a>
          </section>
          <section class="card stack">
            <h2>Challenge map</h2>
            <p>Find quizzes and social challenges near you on the map.</p>
            <a class="button" routerLink="/games/challenge-map">Open</a>
          </section>
        </div>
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

  // The first page of the location challenge list with the In progress state. Only explorers
  // send the request.
  protected readonly inProgressPage = httpResource<PageResult<AvailableLocationChallengeDto>>(() =>
    this.isExplorer()
      ? '/api/games/location-challenges/available?state=InProgress&page=1&pageSize=20'
      : undefined,
  );

  // A failed request shows no section, like an empty list, and the rest of the page stays.
  protected readonly inProgress = computed<AvailableLocationChallengeDto[]>(() =>
    this.inProgressPage.hasValue() ? this.inProgressPage.value().items : [],
  );

  // Quizzes the explorer submitted but has not solved. Only explorers send the request.
  protected readonly partiallySolvedQuizzes = httpResource<PartiallySolvedQuizDto[]>(() =>
    this.isExplorer() ? '/api/games/quizzes/partially-solved' : undefined,
  );

  // A failed request shows no section, like an empty list, and the rest of the page stays.
  protected readonly partiallySolved = computed<PartiallySolvedQuizDto[]>(() =>
    this.partiallySolvedQuizzes.hasValue() ? this.partiallySolvedQuizzes.value() : [],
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
