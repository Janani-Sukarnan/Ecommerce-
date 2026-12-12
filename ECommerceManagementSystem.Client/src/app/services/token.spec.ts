
import { describe, it, expect, beforeEach } from 'vitest';

import { TokenService } from './token';
import { AuthResponse } from '../models/auth';

describe('TokenService', () => {
  let service: TokenService;

  const authResponse: AuthResponse = {
    userId: 10,
    name: 'Test Customer',
    email: 'customer@example.com',
    role: 'Customer',
    token: 'test-jwt-token',
    expiresAt: new Date(Date.now() + 60 * 60 * 1000).toISOString()
  };

  beforeEach(() => {
    localStorage.clear();
    service = new TokenService();
  });

  it('should save authentication details in localStorage', () => {
    service.saveToken(authResponse);

    expect(localStorage.getItem('token')).toBe('test-jwt-token');
    expect(localStorage.getItem('role')).toBe('Customer');
    expect(localStorage.getItem('userId')).toBe('10');
    expect(localStorage.getItem('name')).toBe('Test Customer');
    expect(localStorage.getItem('email')).toBe('customer@example.com');
  });

  it('should return the saved token', () => {
    service.saveToken(authResponse);

    expect(service.getToken()).toBe('test-jwt-token');
  });

  it('should return the saved role', () => {
    service.saveToken(authResponse);

    expect(service.getRole()).toBe('Customer');
  });

  it('should return null when no token exists', () => {
    expect(service.getToken()).toBeNull();
    expect(service.getRole()).toBeNull();
  });

  it('should identify a logged-in user', () => {
    service.saveToken(authResponse);

    expect(service.isLoggedIn()).toBe(true);
  });

  it('should identify a logged-out user', () => {
    expect(service.isLoggedIn()).toBe(false);
  });

  it('should clear all authentication details', () => {
    service.saveToken(authResponse);

    service.clearToken();

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('role')).toBeNull();
    expect(localStorage.getItem('userId')).toBeNull();
    expect(localStorage.getItem('name')).toBeNull();
    expect(localStorage.getItem('email')).toBeNull();
    expect(service.isLoggedIn()).toBe(false);
  });
});
