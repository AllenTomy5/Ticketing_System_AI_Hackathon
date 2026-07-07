import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { User } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiBaseUrl}/api/auth`;

  /** The currently authenticated user, or null. Updated by login/logout/me. */
  readonly currentUser = signal<User | null>(null);

  register(email: string, password: string): Observable<User> {
    return this.http.post<User>(`${this.base}/register`, { email, password });
  }

  verifyEmail(token: string): Observable<unknown> {
    const params = new HttpParams().set('token', token);
    return this.http.get(`${this.base}/verify-email`, { params });
  }

  resendVerification(email: string): Observable<unknown> {
    return this.http.post(`${this.base}/resend-verification`, { email });
  }

  login(email: string, password: string): Observable<User> {
    return this.http
      .post<User>(`${this.base}/login`, { email, password })
      .pipe(tap((user) => this.currentUser.set(user)));
  }

  logout(): Observable<unknown> {
    return this.http
      .post(`${this.base}/logout`, {})
      .pipe(tap(() => this.currentUser.set(null)));
  }

  /** Resolves the current session from the cookie; errors (401) if not logged in. */
  me(): Observable<User> {
    return this.http
      .get<User>(`${this.base}/me`)
      .pipe(tap((user) => this.currentUser.set(user)));
  }
}
