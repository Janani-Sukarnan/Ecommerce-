
import { TestBed } from '@angular/core/testing';
import { ReactiveFormsModule } from '@angular/forms';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';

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

  it('should call AuthService when the form is valid', () => {
    component.registerForm.setValue({
      name: 'Janani',
      email: 'janani@example.com',
      password: 'Password123'
    });

    vi.spyOn(window, 'alert').mockImplementation(() => {});

    component.onSubmit();

    expect(authService.register).toHaveBeenCalledOnce();
  });

  it('should not call AuthService when the form is invalid', () => {
    component.onSubmit();

    expect(authService.register).not.toHaveBeenCalled();
  });
});
