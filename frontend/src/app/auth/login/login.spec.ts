import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { throwError } from 'rxjs';
import { LoginComponent } from './login';
import { AuthService } from '../../core/services/auth.service';

function createComponent(loginImpl: () => unknown): LoginComponent {
  const authMock = { login: loginImpl } as unknown as AuthService;
  TestBed.configureTestingModule({
    imports: [LoginComponent],
    providers: [provideRouter([]), { provide: AuthService, useValue: authMock }],
  });
  return TestBed.createComponent(LoginComponent).componentInstance;
}

describe('LoginComponent', () => {
  it('shows an "invalid credentials" error when login returns 401', () => {
    const comp = createComponent(() => throwError(() => new HttpErrorResponse({ status: 401 })));
    comp.form.setValue({ email: 'user@example.com', password: 'secret123' });

    comp.submit();

    expect(comp.errorMessage()).toBe('Invalid email or password.');
    expect(comp.submitting()).toBe(false);
  });

  it('shows a verification error when login returns 403', () => {
    const comp = createComponent(() => throwError(() => new HttpErrorResponse({ status: 403 })));
    comp.form.setValue({ email: 'user@example.com', password: 'secret123' });

    comp.submit();

    expect(comp.errorMessage()).toBe('Please verify your email before logging in.');
  });
});
