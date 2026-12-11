import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';

import { InventoryService } from './inventory';

describe('InventoryService', () => {
  let service: InventoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/admin/inventory';

  const mockInventory = {
    inventoryId: 1,
    productId: 7,
    productName: 'Customer Access Test',
    sku: 'CAT-007',
    availableStock: 8,
    reorderLevel: 10,
    isLowStock: true,
    isOutOfStock: false,
    lastUpdated: '2026-12-11T10:00:00'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(InventoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve all inventory using GET', () => {
    service.getInventory().subscribe(items => {
      expect(items.length).toBe(1);
      expect(items[0].productName).toBe('Customer Access Test');
      expect(items[0].availableStock).toBe(8);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');
    request.flush([mockInventory]);
  });

  it('should retrieve low-stock products using GET', () => {
    service.getLowStock().subscribe(items => {
      expect(items.length).toBe(1);
      expect(items[0].isLowStock).toBe(true);
    });

    const request = httpMock.expectOne(`${apiUrl}/low-stock`);

    expect(request.request.method).toBe('GET');
    request.flush([mockInventory]);
  });

  it('should retrieve out-of-stock products using GET', () => {
    const outOfStockItem = {
      ...mockInventory,
      availableStock: 0,
      isLowStock: false,
      isOutOfStock: true
    };

    service.getOutOfStock().subscribe(items => {
      expect(items.length).toBe(1);
      expect(items[0].availableStock).toBe(0);
      expect(items[0].isOutOfStock).toBe(true);
    });

    const request = httpMock.expectOne(`${apiUrl}/out-of-stock`);

    expect(request.request.method).toBe('GET');
    request.flush([outOfStockItem]);
  });

  it('should adjust stock using POST', () => {
    const adjustmentRequest = {
      quantityChange: 5,
      reason: 'New stock received'
    };

    const updatedInventory = {
      ...mockInventory,
      availableStock: 13,
      isLowStock: false
    };

    service.adjustStock(7, adjustmentRequest).subscribe(item => {
      expect(item.productId).toBe(7);
      expect(item.availableStock).toBe(13);
    });

    const request = httpMock.expectOne(`${apiUrl}/7/adjust`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(adjustmentRequest);

    request.flush(updatedInventory);
  });

  it('should handle inventory API errors', () => {
    service.getInventory().subscribe({
      next: () => {
        throw new Error('Expected request to fail');
      },
      error: error => {
        expect(error.status).toBe(500);
      }
    });

    const request = httpMock.expectOne(apiUrl);

    request.flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );
  });
});
