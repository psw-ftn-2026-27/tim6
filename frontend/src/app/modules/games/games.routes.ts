import { Routes } from '@angular/router';
import { ChallengeMap } from './challenge-map/challenge-map/challenge-map';
import { CompletedChallengeList } from './completed-challenges/completed-challenge-list/completed-challenge-list';
import { CoinHistory } from './coins/coin-history/coin-history';
import { ActivePlan } from './game-planning/active-plan/active-plan';
import { GamePlan } from './game-planning/game-plan/game-plan';
import { PlanHistory } from './game-planning/plan-history/plan-history';
import { GamesHome } from './games-home/games-home';
import { CreateGroupHunt } from './group-hunt-authoring/create-group-hunt/create-group-hunt';
import { GroupHuntDetail } from './group-hunt-authoring/group-hunt-detail/group-hunt-detail';
import { GroupHuntList } from './group-hunt-authoring/group-hunt-list/group-hunt-list';
import { GroupHuntRun } from './group-hunt-playing/group-hunt-run/group-hunt-run';
import { WaitingRoom } from './group-hunt-waiting/waiting-room/waiting-room';
import { LocationChallengeList } from './location-challenge-authoring/location-challenge-list/location-challenge-list';
import { AvailableChallenges } from './location-challenge-solving/available-challenges/available-challenges';
import { SolveLocationChallenge } from './location-challenge-solving/solve-location-challenge/solve-location-challenge';
import { QuizList } from './quiz-authoring/quiz-list/quiz-list';
import { SolveQuiz } from './quiz-solving/solve-quiz/solve-quiz';
import { ChallengeList } from './social-challenge-authoring/challenge-list/challenge-list';
import { CreateChallenge } from './social-challenge-authoring/create-challenge/create-challenge';
import { MySpotSuggestions } from './spot-suggesting/my-spot-suggestions/my-spot-suggestions';
import { SuggestSpot } from './spot-suggesting/suggest-spot/suggest-spot';
import { SpotSuggestionDetail } from './spot-suggestion-reviewing/spot-suggestion-detail/spot-suggestion-detail';
import { SpotSuggestionList } from './spot-suggestion-reviewing/spot-suggestion-list/spot-suggestion-list';
import { SolveSocialChallenge } from './social-challenge-solving/solve-social-challenge/solve-social-challenge';
import { CreateStory } from './story-authoring/create-story/create-story';
import { StoryDetail } from './story-authoring/story-detail/story-detail';
import { StoryList } from './story-authoring/story-list/story-list';
import { AvailableStories } from './story-playing/available-stories/available-stories';
import { PlayStory } from './story-playing/play-story/play-story';
import { StoryStatistics } from './story-statistics/story-statistics/story-statistics';
import { TeamDetail } from './team-managing/team-detail/team-detail';
import { TeamList } from './team-managing/team-list/team-list';
import { roleGuard } from '../../core/auth/role-guard';

export const gamesRoutes: Routes = [
  { path: '', component: GamesHome },
  { path: 'challenges', component: ChallengeList, canActivate: [roleGuard('administrator')] },
  { path: 'challenges/create', component: CreateChallenge, canActivate: [roleGuard('administrator')] },
  { path: 'challenge-map', component: ChallengeMap, canActivate: [roleGuard('explorer')] },
  { path: 'game-plan', component: GamePlan, canActivate: [roleGuard('explorer')] },
  { path: 'game-plan/active', component: ActivePlan, canActivate: [roleGuard('explorer')] },
  { path: 'game-plan/history', component: PlanHistory, canActivate: [roleGuard('explorer')] },
  { path: 'coins', component: CoinHistory, canActivate: [roleGuard('explorer')] },
  { path: 'quizzes', component: QuizList, canActivate: [roleGuard('administrator')] },
  { path: 'quizzes/:id/solve', component: SolveQuiz, canActivate: [roleGuard('explorer')] },
  { path: 'location-challenges', component: LocationChallengeList, canActivate: [roleGuard('administrator')] },
  { path: 'social-challenges/:id/solve', component: SolveSocialChallenge, canActivate: [roleGuard('explorer')] },
  { path: 'location-challenges/available', component: AvailableChallenges, canActivate: [roleGuard('explorer')] },
  { path: 'location-challenges/:id/solve', component: SolveLocationChallenge },
  { path: 'completed-challenges', component: CompletedChallengeList },
  { path: 'hidden-spots', component: MySpotSuggestions },
  { path: 'hidden-spots/suggest', component: SuggestSpot },
  { path: 'spot-suggestions', component: SpotSuggestionList, canActivate: [roleGuard('administrator')] },
  { path: 'spot-suggestions/:id', component: SpotSuggestionDetail, canActivate: [roleGuard('administrator')] },
  { path: 'group-hunts', component: GroupHuntList, canActivate: [roleGuard('administrator')] },
  { path: 'group-hunts/create', component: CreateGroupHunt, canActivate: [roleGuard('administrator')] },
  { path: 'group-hunts/:id', component: GroupHuntDetail, canActivate: [roleGuard('administrator')] },
  { path: 'group-hunts/:id/waiting-room', component: WaitingRoom, canActivate: [roleGuard('explorer')] },
  { path: 'group-hunt-runs/:runId', component: GroupHuntRun, canActivate: [roleGuard('explorer')] },
  { path: 'stories', component: StoryList, canActivate: [roleGuard('administrator')] },
  { path: 'stories/create', component: CreateStory, canActivate: [roleGuard('administrator')] },
  { path: 'stories/available', component: AvailableStories, canActivate: [roleGuard('explorer')] },
  { path: 'stories/:id', component: StoryDetail, canActivate: [roleGuard('administrator')] },
  { path: 'stories/:id/statistics', component: StoryStatistics, canActivate: [roleGuard('administrator')] },
  { path: 'stories/:id/play', component: PlayStory, canActivate: [roleGuard('explorer')] },
  { path: 'teams', component: TeamList, canActivate: [roleGuard('explorer')] },
  { path: 'teams/:teamId', component: TeamDetail, canActivate: [roleGuard('explorer')] },
];
