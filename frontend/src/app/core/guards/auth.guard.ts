import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { AuthService } from '../services/auth.service';

/**
 * Allows navigation only when a session exists. Since the auth cookie is
 * HttpOnly (unreadable from JS), we confirm by calling /me; a 401 redirects
 * to the login page.
 */
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.currentUser()) {
    return true;
  }

  return auth.me().pipe(
    map(() => true),
    catchError(() => of(router.parseUrl('/login'))),
  );
};
