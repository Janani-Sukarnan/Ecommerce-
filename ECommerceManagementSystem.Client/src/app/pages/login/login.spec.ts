
import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';

import { Login } from './login';
import { AuthService } from '../../services/auth';
import { TokenService } from '../../services/token';

describe('Login Component', () => {
  let component: Login;
  let authService: { login: ReturnType<typeof vi.fn> };
  let tokenService: { saveToken: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    authService = {
      login: vi.fn().mockReturnValue(
        of({
          userId: 1,
          name: 'Janani',
          email: 'janani@example.com',
          role: 'Customer',
          token: 'test-jwt-token',
          expiresAt: '2026-12-09T10:00:00'
        })
      )
    };

    tokenService = {
      saveToken: vi.fn()
    };

    TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        { provide: AuthService, useValue: authService },
        { provide: TokenService, useValue: tokenService }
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
  });

  it('should call AuthService and save the token when the form is valid', () => {
    component.loginForm.setValue({
      email: 'janani@example.com',
      password: 'Password123'
    });

    vi.spyOn(window, 'alert').mockImplementation(() => {});

    component.onSubmit();

    expect(authService.login).toHaveBeenCalledOnce();
    expect(tokenService.saveToken).toHaveBeenCalledOnce();
  });
});
