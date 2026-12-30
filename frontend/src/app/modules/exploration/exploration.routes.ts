import { Routes } from '@angular/router';
import { DemandOverview } from './demand-insight/demand-overview/demand-overview';
import { CreateTour } from './tour-authoring/create-tour/create-tour';
import { MyTours } from './tour-authoring/my-tours/my-tours';
import { MyQuestionnaires } from './questionnaire-authoring/my-questionnaires/my-questionnaires';
import { QuestionnaireResults } from './questionnaire-authoring/questionnaire-results/questionnaire-results';
import { OpenQuestionnaire } from './questionnaire-responding/open-questionnaire/open-questionnaire';
import { OpenQuestionnaires } from './questionnaire-responding/open-questionnaires/open-questionnaires';
import { TourKeyPoints } from './tour-authoring/tour-key-points/tour-key-points';
import { TourList } from './tour-browsing/tour-list/tour-list';
import { TourPreview } from './tour-browsing/tour-preview/tour-preview';
import { TourExecution } from './tour-executing/tour-execution/tour-execution';
import { MyExecutions } from './tour-execution-browsing/my-executions/my-executions';
import { TourExecutionDetails } from './tour-execution-browsing/tour-execution-details/tour-execution-details';
import { MyPreferences } from './tour-preference-editing/my-preferences/my-preferences';
import { TourConversation } from './tour-conversation-messaging/tour-conversation/tour-conversation';
import { roleGuard } from '../../core/auth/role-guard';

export const explorationRoutes: Routes = [
  { path: '', component: TourList },
  { path: 'mine', component: MyTours, canActivate: [roleGuard('explorer')] },
  { path: 'mine/:id/key-points', component: TourKeyPoints, canActivate: [roleGuard('explorer')] },
  { path: 'demand', component: DemandOverview, canActivate: [roleGuard('explorer')] },
  { path: 'create', component: CreateTour, canActivate: [roleGuard('explorer')] },
  { path: 'create/:questionnaireId', component: CreateTour, canActivate: [roleGuard('explorer')] },
  { path: 'questionnaires', component: MyQuestionnaires },
  { path: 'questionnaires/:id', component: QuestionnaireResults },
  { path: 'open-questionnaires', component: OpenQuestionnaires },
  { path: 'open-questionnaires/:id', component: OpenQuestionnaire },
  { path: 'preferences', component: MyPreferences },
  { path: 'tours/:id/chat', component: TourConversation },
  { path: 'tours/:id', component: TourPreview },
  { path: 'execution/:tourId', component: TourExecution, canActivate: [roleGuard('explorer')] },
  { path: 'executions', component: MyExecutions, canActivate: [roleGuard('explorer')] },
  {
    path: 'executions/:executionId',
    component: TourExecutionDetails,
    canActivate: [roleGuard('explorer')],
  },
];