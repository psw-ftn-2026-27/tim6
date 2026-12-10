import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from './auth';

// A route that only one role may open: a user without that role goes to the home page instead.
export function roleGuard(role: string): CanActivateFn {
  return () => {
    const auth = inject(Auth);
    const router = inject(Router);
    const roles = auth.user()?.roles ?? [];
    return roles.includes(role) ? true : router.createUrlTree(['/']);
  };
}
