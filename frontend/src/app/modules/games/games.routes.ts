import { Routes } from '@angular/router';
import { ChallengeMap } from './challenge-map/challenge-map/challenge-map';
import { GamesHome } from './games-home/games-home';
import { LocationChallengeList } from './location-challenge-authoring/location-challenge-list/location-challenge-list';
import { AvailableChallenges } from './location-challenge-solving/available-challenges/available-challenges';
import { QuizList } from './quiz-authoring/quiz-list/quiz-list';
import { SolveQuiz } from './quiz-solving/solve-quiz/solve-quiz';
import { ChallengeList } from './social-challenge-authoring/challenge-list/challenge-list';
import { CreateChallenge } from './social-challenge-authoring/create-challenge/create-challenge';
import { SolveSocialChallenge } from './social-challenge-solving/solve-social-challenge/solve-social-challenge';
import { roleGuard } from '../../core/auth/role-guard';

export const gamesRoutes: Routes = [
  { path: '', component: GamesHome },
  { path: 'challenges', component: ChallengeList, canActivate: [roleGuard('administrator')] },
  { path: 'challenges/create', component: CreateChallenge, canActivate: [roleGuard('administrator')] },
  { path: 'challenge-map', component: ChallengeMap, canActivate: [roleGuard('explorer')] },
  { path: 'quizzes', component: QuizList, canActivate: [roleGuard('administrator')] },
  { path: 'quizzes/:id/solve', component: SolveQuiz, canActivate: [roleGuard('explorer')] },
  { path: 'location-challenges', component: LocationChallengeList, canActivate: [roleGuard('administrator')] },
  { path: 'social-challenges/:id/solve', component: SolveSocialChallenge, canActivate: [roleGuard('explorer')] },
  { path: 'location-challenges/available', component: AvailableChallenges, canActivate: [roleGuard('explorer')] },
];
