import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { Privacy } from './privacy/privacy';
import { roleGuard } from './auth/role-guard';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'privacy', component: Privacy },
  {
    path: 'notifications/preferences',
    loadComponent: () => import('../shared/notifications/notification-reading/notification-preferences/notification-preferences').then((m) => m.NotificationPreferences),
  },
  {
    path: 'notifications',
    loadComponent: () => import('../shared/notifications/notification-reading/notification-list/notification-list').then((m) => m.NotificationList),
  },
  {
    path: 'admin/jobs',
    canActivate: [roleGuard('administrator')],
    loadComponent: () => import('./job-reading/job-list/job-list').then((m) => m.JobList),
  },
  {
    path: 'exploration',
    loadChildren: () =>
      import('../modules/exploration/exploration.routes').then((m) => m.explorationRoutes),
  },
  {
    path: 'games',
    loadChildren: () => import('../modules/games/games.routes').then((m) => m.gamesRoutes),
  },
  {
    path: 'social',
    loadChildren: () => import('../modules/social/social.routes').then((m) => m.socialRoutes),
  },
  {
    path: 'payment',
    loadChildren: () => import('../modules/payment/payment.routes').then((m) => m.paymentRoutes),
  },
];
