
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';

import { OrderService } from './order';
import { CheckoutRequest, CheckoutResponse } from '../models/order';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/orders';

  const checkoutRequest: CheckoutRequest = {
    addressLine1: '12 Main Road',
    addressLine2: 'Near Park',
    city: 'Coimbatore',
    state: 'Tamil Nadu',
    postalCode: '641001',
    country: 'India',
    paymentMethod: 'Card'
  };

  const checkoutResponse: CheckoutResponse = {
    orderId: 1,
    orderNumber: 'ORD-001',
    orderDate: '2026-12-11T10:00:00',
    totalAmount: 599,
    orderStatus: 'Confirmed',
    paymentStatus: 'Successful',
    items: [{
      productId: 5,
      productName: 'Wireless Mouse',
      quantity: 1,
      unitPrice: 599,
      subTotal: 599
    }]
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should submit checkout using POST', () => {
    service.checkout(checkoutRequest).subscribe(response => {
      expect(response.orderId).toBe(1);
      expect(response.totalAmount).toBe(599);
      expect(response.paymentStatus).toBe('Successful');
    });

    const request = httpMock.expectOne(`${apiUrl}/checkout`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(checkoutRequest);

    request.flush(checkoutResponse);
  });

  it('should retrieve order history using GET', () => {
    service.getOrderHistory().subscribe(orders => {
      expect(orders).toHaveLength(1);
      expect(orders[0].orderNumber).toBe('ORD-001');
    });

    const request = httpMock.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');

    request.flush([{
      orderId: 1,
      orderNumber: 'ORD-001',
      orderDate: '2026-12-11T10:00:00',
      totalAmount: 599,
      orderStatus: 'Confirmed'
    }]);
  });

  it('should retrieve order details by ID', () => {
    service.getOrderDetails(1).subscribe(order => {
      expect(order.orderId).toBe(1);
      expect(order.items[0].productName).toBe('Wireless Mouse');
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);
    expect(request.request.method).toBe('GET');

    request.flush({
      ...checkoutResponse,
      shippingAddressLine1: '12 Main Road',
      shippingCity: 'Coimbatore',
      shippingState: 'Tamil Nadu',
      shippingPostalCode: '641001',
      shippingCountry: 'India'
    });
  });

  it('should cancel an order using POST', () => {
    service.cancelOrder(1).subscribe(response => {
      expect(response.message).toBe('Order cancelled');
    });

    const request = httpMock.expectOne(`${apiUrl}/1/cancel`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({});

    request.flush({ message: 'Order cancelled' });
  });

  it('should handle checkout API errors', () => {
    service.checkout(checkoutRequest).subscribe({
      next: () => {
        throw new Error('Expected checkout request to fail');
      },
      error: error => {
        expect(error.status).toBe(400);
        expect(error.error.message).toBe('Insufficient stock');
      }
    });

    const request = httpMock.expectOne(`${apiUrl}/checkout`);

    request.flush(
      { message: 'Insufficient stock' },
      { status: 400, statusText: 'Bad Request' }
    );
  });
});
