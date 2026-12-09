import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { CartService } from './cart';
import { Cart } from '../models/cart';

describe('CartService', () => {
  let service: CartService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/cart';

  const mockCart: Cart = {
    cartId: 1,
    items: [{
      cartItemId: 10,
      productId: 5,
      productName: 'Wireless Mouse',
      sku: 'ELEC-MOUSE-001',
      unitPrice: 599,
      quantity: 2,
      subtotal: 1198,
      availableStock: 25
    }],
    totalItems: 2,
    totalAmount: 1198
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CartService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve the cart', () => {
    service.getCart().subscribe(cart => {
      expect(cart.cartId).toBe(1);
      expect(cart.items.length).toBe(1);
      expect(cart.totalAmount).toBe(1198);
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush(mockCart);
  });

  it('should add an item', () => {
    const body = { productId: 5, quantity: 2 };

    service.addItem(body).subscribe(cart => {
      expect(cart.totalItems).toBe(2);
    });

    const request = httpMock.expectOne(`${apiUrl}/items`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(body);
    request.flush(mockCart);
  });

  it('should update an item', () => {
    const body = { quantity: 3 };

    service.updateItem(10, body).subscribe(cart => {
      expect(cart.items[0].quantity).toBe(2);
    });

    const request = httpMock.expectOne(`${apiUrl}/items/10`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(body);
    request.flush(mockCart);
  });

  it('should remove an item', () => {
    const emptyCart: Cart = {
      cartId: 1,
      items: [],
      totalItems: 0,
      totalAmount: 0
    };

    service.removeItem(10).subscribe(cart => {
      expect(cart.items).toHaveLength(0);
      expect(cart.totalAmount).toBe(0);
    });

    const request = httpMock.expectOne(`${apiUrl}/items/10`);
    expect(request.request.method).toBe('DELETE');
    request.flush(emptyCart);
  });

  it('should handle API errors', () => {
    service.getCart().subscribe({
      next: () => {
        throw new Error('Expected request to fail');
      },
      error: error => expect(error.status).toBe(500)
    });

    const request = httpMock.expectOne(apiUrl);
    request.flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );
  });
});
