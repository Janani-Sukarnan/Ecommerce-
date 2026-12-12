
import { TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of, Subject, throwError } from 'rxjs';

import { Register } from './register';
import { AuthService } from '../../services/auth';

describe('Register Component', () => {
  let component: Register;
  let authService: { register: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    authService = {
      register: vi.fn().mockReturnValue(
        of({ message: 'Registration successful', userId: 1 })
      )
    };

    TestBed.configureTestingModule({
      imports: [Register],
      providers: [
        { provide: AuthService, useValue: authService }
      ]
    });

    const fixture = TestBed.createComponent(Register);
    component = fixture.componentInstance;
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should mark the form invalid when all fields are empty', () => {
    expect(component.registerForm.invalid).toBe(true);
  });

  it('should reject an invalid email', () => {
    component.registerForm.setValue({
      name: 'Janani',
      email: 'invalid-email',
      password: 'Password123'
    });

    expect(component.registerForm.get('email')?.invalid).toBe(true);
  });

  it('should reject a password shorter than 8 characters', () => {
    component.registerForm.setValue({
      name: 'Janani',
      email: 'janani@example.com',
      password: 'short'
    });

    expect(component.registerForm.get('password')?.invalid).toBe(true);
  });

  it('should reject a name longer than 100 characters', () => {
    component.registerForm.setValue({
      name: 'A'.repeat(101),
      email: 'janani@example.com',
      password: 'Password123'
    });

    expect(component.registerForm.get('name')?.hasError('maxlength')).toBe(true);
  });

  it('should call AuthService when the form is valid', () => {
    component.registerForm.setValue({
      name: 'Janani',
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();

    expect(authService.register).toHaveBeenCalledOnce();
    expect(component.successMessage).toBe('Registration successful');
    expect(component.isSubmitting).toBe(false);
    expect(component.registerForm.get('name')?.value).toBeNull();
  });

  it('should not call AuthService when the form is invalid', () => {
    component.onSubmit();

    expect(authService.register).not.toHaveBeenCalled();
    expect(component.registerForm.touched).toBe(true);
  });

  it('should display an error when registration fails', () => {
    const error = { error: { message: 'Email already exists' } };
    authService.register.mockReturnValue(throwError(() => error));
    vi.spyOn(console, 'error').mockImplementation(() => {});

    component.registerForm.setValue({
      name: 'Janani',
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();

    expect(component.errorMessage).toBe('Email already exists');
    expect(component.isSubmitting).toBe(false);
  });

  it('should show a loading state while registration is pending', () => {
    const responseSubject = new Subject<{ message: string; userId: number }>();
    authService.register.mockReturnValue(responseSubject.asObservable());

    component.registerForm.setValue({
      name: 'Janani',
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();

    expect(component.isSubmitting).toBe(true);

    responseSubject.next({
      message: 'Registration successful',
      userId: 1
    });
    responseSubject.complete();

    expect(component.isSubmitting).toBe(false);
  });

  it('should prevent duplicate registration submissions', () => {
    const responseSubject = new Subject<{ message: string; userId: number }>();
    authService.register.mockReturnValue(responseSubject.asObservable());

    component.registerForm.setValue({
      name: 'Janani',
      email: 'janani@example.com',
      password: 'Password123'
    });

    component.onSubmit();
    component.onSubmit();

    expect(authService.register).toHaveBeenCalledOnce();

    responseSubject.next({
      message: 'Registration successful',
      userId: 1
    });
    responseSubject.complete();
  });
  it('should use the default success message when API message is missing', () => {
  authService.register.mockReturnValue(of({ userId: 1 }));

  component.registerForm.setValue({
    name: 'Janani',
    email: 'janani@example.com',
    password: 'Password123'
  });

  component.onSubmit();

  expect(component.successMessage).toBe('Registration successful!');
});

it('should use the default error message when API error message is missing', () => {
  authService.register.mockReturnValue(
    throwError(() => ({ error: {} }))
  );

  vi.spyOn(console, 'error').mockImplementation(() => {});

  component.registerForm.setValue({
    name: 'Janani',
    email: 'janani@example.com',
    password: 'Password123'
  });

  component.onSubmit();

  expect(component.errorMessage).toBe(
    'Registration failed. Please try again.'
  );
  expect(component.isSubmitting).toBe(false);
});

it('should clear previous messages when submitting again', () => {
  component.errorMessage = 'Previous error';
  component.successMessage = 'Previous success';

  component.registerForm.setValue({
    name: 'Janani',
    email: 'janani@example.com',
    password: 'Password123'
  });

  component.onSubmit();

  expect(component.errorMessage).toBe('');
  expect(component.successMessage).toBe('Registration successful');
});
});
