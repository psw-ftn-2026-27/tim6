import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { provideMarkdown } from 'ngx-markdown';
import { routes } from './core/app.routes';
import { authInterceptor } from './core/auth/auth-interceptor';
import { provideCoreNavigation } from './core/navigation/navigation-providers';
import { provideGamesNotificationHandlers } from './modules/games/notifications/notification-providers';
import { providePaymentNotificationHandlers } from './modules/payment/notifications/notification-providers';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withFetch(), withInterceptors([authInterceptor])),
    provideMarkdown(),
    ...provideGamesNotificationHandlers(),
    ...providePaymentNotificationHandlers(),
    provideCoreNavigation(),
  ],
};
