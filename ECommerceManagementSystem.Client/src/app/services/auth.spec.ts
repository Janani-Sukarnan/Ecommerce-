
import { TestBed } from '@angular/core/testing';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';

import { AuthService } from './auth';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/Auth';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should send registration data to the API', () => {
    const request = {
      name: 'Test Customer',
      email: 'customer@example.com',
      password: 'Password123'
    };

    const response = {
      message: 'Registration successful',
      userId: 10
    };

    service.register(request).subscribe(result => {
      expect(result).toEqual(response);
    });

    const req = httpMock.expectOne(`${apiUrl}/register`);

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);

    req.flush(response);
  });

  it('should send login credentials to the API', () => {
    const request = {
      email: 'customer@example.com',
      password: 'Password123'
    };

    const response = {
      userId: 10,
      name: 'Test Customer',
      email: 'customer@example.com',
      role: 'Customer',
      token: 'test-jwt-token',
      expiresAt: '2026-12-10T10:00:00'
    };

    service.login(request).subscribe(result => {
      expect(result).toEqual(response);
    });

    const req = httpMock.expectOne(`${apiUrl}/login`);

    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);

    req.flush(response);
  });

  it('should propagate API errors during login', () => {
    service.login({
      email: 'customer@example.com',
      password: 'WrongPassword'
    }).subscribe({
      next: () => {
        throw new Error('Expected login request to fail');
      },
      error: error => {
        expect(error.status).toBe(401);
      }
    });

    const req = httpMock.expectOne(`${apiUrl}/login`);
    req.flush(
      { message: 'Invalid email or password.' },
      { status: 401, statusText: 'Unauthorized' }
    );
  });
});
