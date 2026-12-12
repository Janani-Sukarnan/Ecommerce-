
import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, Subject, throwError } from 'rxjs';
import { Router } from '@angular/router';

import { Login } from './login';
import { AuthService } from '../../services/auth';
import { TokenService } from '../../services/token';

describe('Login Component', () => {
  let component: Login;
  let authService: { login: ReturnType<typeof vi.fn> };
  let tokenService: { saveToken: ReturnType<typeof vi.fn> };
  let router: { navigate: ReturnType<typeof vi.fn> };

  const loginResponse = {
    userId: 1,
    name: 'Janani',
    email: 'janani@example.com',
    role: 'Customer',
    token: 'test-jwt-token',
    expiresAt: '2026-12-09T10:00:00'
  };

  beforeEach(() => {
    authService = {
      login: vi.fn().mockReturnValue(of(loginResponse))
    };

    tokenService = {
      saveToken: vi.fn()
    };

    router = {
      navigate: vi.fn()
    };

    TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        { provide: AuthService, useValue: authService },
        { provide: TokenService, useValue: tokenService },
        { provide: Router, useValue: router }
      ]
    });

    const fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should mark the form invalid when fields are empty', () => {
    expect(component.loginForm.invalid).toBe(true);
  });

  it('should reject an invalid email', () => {
    component.loginForm.setValue({
      email: 'invalid-email',
      password: 'Password123'
    });

    expect(component.loginForm.get('email')?.invalid).toBe(true);
  });

  it('should require a password', () => {
    component.loginForm.setValue({
      email: 'janani@example.com',
      password: ''
    });

    expect(component.loginForm.get('password')?.invalid).toBe(true);
  });

  it('should not call AuthService when the form is invalid', () => {
    component.onSubmit();

    expect(authService.login).not.toHaveBeenCalled();
    expect(component.loginForm.touched).toBe(true);
  });

  it('should call AuthService and save the token when login succeeds', () => {
    component.loginForm.setValue({
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();

    expect(authService.login).toHaveBeenCalledOnce();
    expect(tokenService.saveToken).toHaveBeenCalledWith(loginResponse);
    expect(component.isSubmitting).toBe(false);
    expect(component.successMessage).toBe('Welcome Janani!');
    expect(router.navigate).toHaveBeenCalledWith(['/']);
  });

  it('should navigate Admin users to the product route', () => {
    authService.login.mockReturnValue(
      of({ ...loginResponse, role: 'Admin' })
    );

    component.loginForm.setValue({
      email: 'admin@example.com',
      password: 'Password123'
    });

    component.onSubmit();

    expect(router.navigate).toHaveBeenCalledWith(['/products']);
  });

  it('should display an error when login fails', () => {
    const error = { error: { message: 'Invalid credentials' } };
    authService.login.mockReturnValue(throwError(() => error));
    vi.spyOn(console, 'error').mockImplementation(() => {});

    component.loginForm.setValue({
      email: 'janani@example.com',
      password: 'WrongPassword'
    });

    component.onSubmit();

    expect(component.errorMessage).toBe('Invalid credentials');
    expect(component.isSubmitting).toBe(false);
    expect(tokenService.saveToken).not.toHaveBeenCalled();
  });

  it('should show a loading state while login is pending', () => {
    const responseSubject = new Subject<typeof loginResponse>();
    authService.login.mockReturnValue(responseSubject.asObservable());

    component.loginForm.setValue({
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();

    expect(component.isSubmitting).toBe(true);

    responseSubject.next(loginResponse);
    responseSubject.complete();

    expect(component.isSubmitting).toBe(false);
  });

  it('should prevent duplicate login submissions', () => {
    const responseSubject = new Subject<typeof loginResponse>();
    authService.login.mockReturnValue(responseSubject.asObservable());

    component.loginForm.setValue({
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();
    component.onSubmit();

    expect(authService.login).toHaveBeenCalledOnce();

    responseSubject.next(loginResponse);
    responseSubject.complete();
  });
  it('should show the default error message when the API error has no message', () => {
  authService.login.mockReturnValue(
    throwError(() => ({ error: {} }))
  );
  vi.spyOn(console, 'error').mockImplementation(() => {});

  component.loginForm.setValue({
    email: 'janani@example.com',
    password: 'WrongPassword'
  });

  component.onSubmit();

  expect(component.errorMessage).toBe(
    'Login failed. Please check your credentials.'
  );
  expect(component.isSubmitting).toBe(false);
});

it('should clear previous messages when a new login is submitted', () => {
  const responseSubject = new Subject<typeof loginResponse>();
  authService.login.mockReturnValue(responseSubject.asObservable());

  component.errorMessage = 'Previous error';
  component.successMessage = 'Previous success';

  component.loginForm.setValue({
    email: 'janani@example.com',
    password: 'Password123'
  });

  component.onSubmit();

  expect(component.errorMessage).toBe('');
  expect(component.successMessage).toBe('');
  expect(component.isSubmitting).toBe(true);

  responseSubject.next(loginResponse);
  responseSubject.complete();
});
});
