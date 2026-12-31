import { httpResource } from '@angular/common/http';
import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Auth } from '../../../core/auth/auth';
import { PageResult } from '../../../shared/api/page-result';
import {
  AvailableLocationChallengeDto,
  AvailableStoryDto,
  CoinBalanceDto,
  CompletedChallengeDto,
  ExplorerLevelDto,
  PartiallySolvedQuizDto,
} from '../api/games-api-types';
import { LevelSummary } from '../explorer-experiences/level-summary/level-summary';
import { ContinueChallenges } from './continue-challenges/continue-challenges';
import { TryAgainQuizzes } from './try-again-quizzes/try-again-quizzes';

const SPOT_SUGGESTING_LEVEL = 10;

@Component({
  imports: [ContinueChallenges, LevelSummary, RouterLink, TryAgainQuizzes],
  selector: 'app-games-home',
  styleUrl: './games-home.scss',
  templateUrl: './games-home.html',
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

  // The explorer's Game coins. Only explorers send the request.
  protected readonly coins = httpResource<CoinBalanceDto>(() =>
    this.isExplorer() ? '/api/games/coins/balance' : undefined,
  );

  // A failed request shows no balance, and the rest of the page stays.
  protected readonly coinBalance = computed(() =>
    this.coins.hasValue() ? this.coins.value().balance : null,
  );

  // The "Hidden spots" card opens only from this level; the server still checks it on suggesting.
  // While the level is loading or failed, the card stays locked.
  protected readonly canSuggestSpots = computed(
    () => this.level.hasValue() && this.level.value().level >= SPOT_SUGGESTING_LEVEL,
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

  // The published stories and the ones the explorer started. Only explorers send the request.
  protected readonly stories = httpResource<AvailableStoryDto[]>(() =>
    this.isExplorer() ? '/api/games/stories/available' : undefined,
  );

  // A failed request shows no stories, like an empty list, and the rest of the page stays.
  protected readonly startedStories = computed<AvailableStoryDto[]>(() =>
    this.stories.hasValue()
      ? this.stories.value().filter((story) => story.state === 'Started')
      : [],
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
