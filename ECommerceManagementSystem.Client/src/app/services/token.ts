import { Injectable } from '@angular/core';
import { AuthResponse } from '../models/auth';

@Injectable({
  providedIn: 'root'
})
export class TokenService {

  saveToken(response: AuthResponse): void {
    localStorage.setItem('token', response.token);
    localStorage.setItem('role', response.role);
    localStorage.setItem('userId', response.userId.toString());
    localStorage.setItem('name', response.name);
    localStorage.setItem('email', response.email);
    localStorage.setItem('expiresAt', response.expiresAt);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getRole(): string | null {
    return localStorage.getItem('role');
  }

  isLoggedIn(): boolean {
    const token = this.getToken();
    const expiresAt = localStorage.getItem('expiresAt');

    if (!token || !expiresAt) {
      return false;
    }

    if (new Date(expiresAt).getTime() <= Date.now()) {
      this.clearToken();
      return false;
    }

    return true;
  }

  clearToken(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    localStorage.removeItem('userId');
    localStorage.removeItem('name');
    localStorage.removeItem('email');
    localStorage.removeItem('expiresAt');
  }
}