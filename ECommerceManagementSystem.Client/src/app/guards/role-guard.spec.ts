
import { TestBed } from '@angular/core/testing';
import { Router, UrlTree } from '@angular/router';
import { describe, it, expect, beforeEach, vi } from 'vitest';

import { roleGuard } from './role-guard';
import { TokenService } from '../services/token';

describe('RoleGuard', () => {
  let tokenService: {
    isLoggedIn: ReturnType<typeof vi.fn>;
    getRole: ReturnType<typeof vi.fn>;
  };

  let router: {
    createUrlTree: ReturnType<typeof vi.fn>;
  };

  beforeEach(() => {
    tokenService = {
      isLoggedIn: vi.fn(),
      getRole: vi.fn()
    };

    router = {
      createUrlTree: vi.fn().mockReturnValue({} as UrlTree)
    };

    TestBed.configureTestingModule({
      providers: [
        { provide: TokenService, useValue: tokenService },
        { provide: Router, useValue: router }
      ]
    });
  });

  it('should redirect to login when the user is not logged in', () => {
    const loginUrlTree = {} as UrlTree;
    tokenService.isLoggedIn.mockReturnValue(false);
    router.createUrlTree.mockReturnValue(loginUrlTree);

    const result = TestBed.runInInjectionContext(() =>
      roleGuard({ data: { roles: ['Admin'] } } as any, {} as any)
    );

    expect(result).toBe(loginUrlTree);
    expect(router.createUrlTree).toHaveBeenCalledWith(['/login']);
  });

  it('should allow access when the user has an authorized role', () => {
    tokenService.isLoggedIn.mockReturnValue(true);
    tokenService.getRole.mockReturnValue('Admin');

    const result = TestBed.runInInjectionContext(() =>
      roleGuard({ data: { roles: ['Admin', 'Customer'] } } as any, {} as any)
    );

    expect(result).toBe(true);
    expect(router.createUrlTree).not.toHaveBeenCalled();
  });

  it('should redirect to home when the user does not have an authorized role', () => {
    const homeUrlTree = {} as UrlTree;
    tokenService.isLoggedIn.mockReturnValue(true);
    tokenService.getRole.mockReturnValue('Customer');
    router.createUrlTree.mockReturnValue(homeUrlTree);

    const result = TestBed.runInInjectionContext(() =>
      roleGuard({ data: { roles: ['Admin'] } } as any, {} as any)
    );

    expect(result).toBe(homeUrlTree);
    expect(router.createUrlTree).toHaveBeenCalledWith(['/']);
  });
});
