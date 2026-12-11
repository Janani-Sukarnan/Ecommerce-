import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';

import { DashboardService } from './dashboard';

describe('DashboardService', () => {
  let service: DashboardService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/admin/dashboard';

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
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(DashboardService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve dashboard summary using GET', () => {
    service.getSummary().subscribe(summary => {
      expect(summary.totalSales).toBe(1598.98);
      expect(summary.totalOrders).toBe(3);
      expect(summary.totalCustomers).toBe(7);
    });

    const request = httpMock.expectOne(`${apiUrl}/summary`);

    expect(request.request.method).toBe('GET');
    request.flush(mockSummary);
  });

  it('should retrieve product sales using GET', () => {
    service.getSales().subscribe(sales => {
      expect(sales.length).toBe(1);
      expect(sales[0].productName).toBe('Wireless Mouse');
      expect(sales[0].totalSales).toBe(599.00);
    });

    const request = httpMock.expectOne(`${apiUrl}/sales`);

    expect(request.request.method).toBe('GET');
    request.flush(mockSales);
  });

  it('should retrieve order status summaries using GET', () => {
    service.getOrderStatus().subscribe(statuses => {
      expect(statuses.length).toBe(1);
      expect(statuses[0].orderStatus).toBe('Confirmed');
      expect(statuses[0].orderCount).toBe(2);
    });

    const request = httpMock.expectOne(`${apiUrl}/order-status`);

    expect(request.request.method).toBe('GET');
    request.flush(mockOrderStatuses);
  });

  it('should retrieve low stock products using GET', () => {
    service.getLowStock().subscribe(items => {
      expect(items.length).toBe(1);
      expect(items[0].productName).toBe('Customer Access Test');
      expect(items[0].availableStock).toBe(8);
      expect(items[0].isLowStock).toBe(true);
    });

    const request = httpMock.expectOne(`${apiUrl}/low-stock`);

    expect(request.request.method).toBe('GET');
    request.flush(mockLowStock);
  });

  it('should handle dashboard API errors', () => {
    service.getSummary().subscribe({
      next: () => {
        throw new Error('Expected request to fail');
      },
      error: error => {
        expect(error.status).toBe(500);
      }
    });

    const request = httpMock.expectOne(`${apiUrl}/summary`);

    request.flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );
  });
});
