import { HttpInterceptorFn } from '@angular/common/http';

/**
 * Cookie-based auth is cross-origin (SPA :4200 → API :5000), so every request
 * must send credentials. Applied globally (see app.config.ts).
 */
export const credentialsInterceptor: HttpInterceptorFn = (req, next) =>
  next(req.clone({ withCredentials: true }));
