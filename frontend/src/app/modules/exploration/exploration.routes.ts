import { Routes } from '@angular/router';
import { CreateTour } from './tour-authoring/create-tour/create-tour';
import { MyTours } from './tour-authoring/my-tours/my-tours';
import { TourKeyPoints } from './tour-authoring/tour-key-points/tour-key-points';
import { TourList } from './tour-browsing/tour-list/tour-list';
import { TourPreview } from './tour-browsing/tour-preview/tour-preview';
import { TourExecution } from './tour-executing/tour-execution/tour-execution';
import { MyPreferences } from './tour-preference-editing/my-preferences/my-preferences';
import { TourConversation } from './tour-conversation-messaging/tour-conversation/tour-conversation';
import { roleGuard } from '../../core/auth/role-guard';

export const explorationRoutes: Routes = [
  { path: '', component: TourList },
  { path: 'mine', component: MyTours, canActivate: [roleGuard('explorer')] },
  { path: 'mine/:id/key-points', component: TourKeyPoints, canActivate: [roleGuard('explorer')] },
  { path: 'create', component: CreateTour, canActivate: [roleGuard('explorer')] },
  { path: 'preferences', component: MyPreferences },
  { path: 'tours/:id/chat', component: TourConversation },
  { path: 'tours/:id', component: TourPreview },
  { path: 'execution/:tourId', component: TourExecution, canActivate: [roleGuard('explorer')] },
];
