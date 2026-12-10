
import { TestBed } from '@angular/core/testing';
import {
  HttpHandlerFn,
  HttpRequest,
  HttpResponse
} from '@angular/common/http';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { of } from 'rxjs';

import { authInterceptor } from './auth-interceptor';
import { TokenService } from '../services/token';

describe('authInterceptor', () => {
  let tokenService: { getToken: ReturnType<typeof vi.fn> };

  beforeEach(() => {
    tokenService = {
      getToken: vi.fn().mockReturnValue(null)
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: TokenService, useValue: tokenService }
      ]
    });
  });

  it('should attach the Bearer token when a token exists', () => {
    tokenService.getToken.mockReturnValue('test-jwt-token');

    const request = new HttpRequest('GET', '/api/products');
    let capturedRequest: HttpRequest<unknown> | undefined;

    const next: HttpHandlerFn = vi.fn(req => {
      capturedRequest = req;
      return of(new HttpResponse({ status: 200 }));
    });

    TestBed.runInInjectionContext(() => {
      authInterceptor(request, next).subscribe();
    });

    expect(tokenService.getToken).toHaveBeenCalled();
    expect(capturedRequest?.headers.get('Authorization'))
      .toBe('Bearer test-jwt-token');
    expect(next).toHaveBeenCalledOnce();
  });

  it('should not attach an Authorization header when no token exists', () => {
    const request = new HttpRequest('GET', '/api/products');
    let capturedRequest: HttpRequest<unknown> | undefined;

    const next: HttpHandlerFn = vi.fn(req => {
      capturedRequest = req;
      return of(new HttpResponse({ status: 200 }));
    });

    TestBed.runInInjectionContext(() => {
      authInterceptor(request, next).subscribe();
    });

    expect(capturedRequest?.headers.has('Authorization')).toBe(false);
    expect(next).toHaveBeenCalledOnce();
  });
});
