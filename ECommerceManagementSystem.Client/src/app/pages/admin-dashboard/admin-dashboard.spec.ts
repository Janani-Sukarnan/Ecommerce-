import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';

import { AdminDashboard } from './admin-dashboard';
import { DashboardService } from '../../services/dashboard';

describe('AdminDashboard', () => {
  let fixture: ComponentFixture<AdminDashboard>;
  let component: AdminDashboard;

  let dashboardService: {
    getSummary: ReturnType<typeof vi.fn>;
    getSales: ReturnType<typeof vi.fn>;
    getOrderStatus: ReturnType<typeof vi.fn>;
    getLowStock: ReturnType<typeof vi.fn>;
  };

  const mockSummary = {
    totalSales: 1598.98,
    totalOrders: 3,
    totalProducts: 3,
    totalCustomers: 7,
    pendingOrders: 0,
    confirmedOrders: 2,
    processingOrders: 0,
    shippedOrders: 0,
    deliveredOrders: 0,
    cancelledOrders: 1,
    lowStockProducts: 1,
    outOfStockProducts: 0
  };

  const mockSales = [{
    productId: 1,
    productName: 'Wireless Mouse',
    totalQuantitySold: 1,
    totalSales: 599.00
  }];

  const mockOrderStatuses = [{
    orderStatus: 'Confirmed',
    orderCount: 2
  }];

  const mockLowStock = [{
    inventoryId: 1,
    productId: 7,
    productName: 'Customer Access Test',
    sku: 'CAT-007',
    availableStock: 8,
    reorderLevel: 10,
    isLowStock: true,
    isOutOfStock: false,
    lastUpdated: '2026-12-11T10:00:00'
  }];

  beforeEach(() => {
    dashboardService = {
      getSummary: vi.fn().mockReturnValue(of(mockSummary)),
      getSales: vi.fn().mockReturnValue(of(mockSales)),
      getOrderStatus: vi.fn().mockReturnValue(of(mockOrderStatuses)),
      getLowStock: vi.fn().mockReturnValue(of(mockLowStock))
    };

    TestBed.configureTestingModule({
      imports: [AdminDashboard],
      providers: [
        {
          provide: DashboardService,
          useValue: dashboardService
        }
      ]
    });

    fixture = TestBed.createComponent(AdminDashboard);
    component = fixture.componentInstance;
  });

  it('should create the dashboard component', () => {
    expect(component).toBeTruthy();
  });

  it('should load all dashboard data when initialized', () => {
    fixture.detectChanges();

    expect(dashboardService.getSummary).toHaveBeenCalledOnce();
    expect(dashboardService.getSales).toHaveBeenCalledOnce();
    expect(dashboardService.getOrderStatus).toHaveBeenCalledOnce();
    expect(dashboardService.getLowStock).toHaveBeenCalledOnce();

    expect(component.summary).toEqual(mockSummary);
    expect(component.sales).toEqual(mockSales);
    expect(component.orderStatuses).toEqual(mockOrderStatuses);
    expect(component.lowStockItems).toEqual(mockLowStock);
    expect(component.loading).toBe(false);
  });

  it('should display dashboard summary and report data', () => {
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent;

    expect(text).toContain('Admin Dashboard');
    expect(text).toContain('Total Sales');
    expect(text).toContain('Total Orders');
    expect(text).toContain('Total Products');
    expect(text).toContain('Total Customers');
    expect(text).toContain('Wireless Mouse');
    expect(text).toContain('Customer Access Test');
    expect(text).toContain('CAT-007');
    expect(text).toContain('Order Status');
  });

  it('should display loading message while dashboard data is loading', () => {
    dashboardService.getSummary.mockReturnValue(
      new Promise(() => {}) as never
    );

    fixture = TestBed.createComponent(AdminDashboard);
    component = fixture.componentInstance;
    fixture.detectChanges();

    expect(component.loading).toBe(true);
    expect(fixture.nativeElement.textContent).toContain(
      'Loading dashboard...'
    );
  });

  it('should display an error message when dashboard loading fails', () => {
    dashboardService.getSummary.mockReturnValue(
      throwError(() => new Error('Server error'))
    );

    const consoleError = vi.spyOn(console, 'error').mockImplementation(() => {});

    fixture.detectChanges();

    expect(component.loading).toBe(false);
    expect(component.errorMessage).toBe(
      'Unable to load dashboard data. Please try again.'
    );

    expect(fixture.nativeElement.textContent).toContain(
      'Unable to load dashboard data. Please try again.'
    );

    consoleError.mockRestore();
  });

  it('should reload dashboard data when Refresh is clicked', () => {
    fixture.detectChanges();

    const previousCalls = dashboardService.getSummary.mock.calls.length;

    const refreshButton: HTMLButtonElement =
      fixture.nativeElement.querySelector('button');

    refreshButton.click();
    fixture.detectChanges();

    expect(dashboardService.getSummary).toHaveBeenCalledTimes(
      previousCalls + 1
    );
  });
});
