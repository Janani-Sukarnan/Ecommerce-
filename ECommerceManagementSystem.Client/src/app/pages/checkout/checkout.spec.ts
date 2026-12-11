
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable,of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Cart } from '../../models/cart';
import { Checkout } from './checkout';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';

describe('Checkout', () => {
  let cartService: {
  cart$: Observable<Cart | null>;
  getCart: ReturnType<typeof vi.fn>;
};

  let orderService: {
    checkout: ReturnType<typeof vi.fn>;
  };

  let router: {
    navigate: ReturnType<typeof vi.fn>;
  };

  let component: Checkout;

  const mockCart = {
    cartId: 1,
    items: [{
      cartItemId: 1,
      productId: 5,
      productName: 'Wireless Mouse',
      sku: 'WM-001',
      unitPrice: 599,
      quantity: 1,
      subtotal: 599,
      availableStock: 10
    }],
    totalItems: 1,
    totalAmount: 599
  };

  const mockOrderResponse = {
    orderId: 10,
    orderNumber: 'ORD-010',
    orderDate: '2026-12-11T10:00:00',
    totalAmount: 599,
    orderStatus: 'Confirmed',
    paymentStatus: 'Successful',
    items: []
  };

  beforeEach(() => {
    cartService = {
      cart$: of(mockCart),
      getCart: vi.fn(() => of(mockCart))
    };

    orderService = {
      checkout: vi.fn(() => of(mockOrderResponse))
    };

    router = {
      navigate: vi.fn()
    };

    TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [
        { provide: CartService, useValue: cartService },
        { provide: OrderService, useValue: orderService },
        { provide: Router, useValue: router }
      ]
    });

    const fixture = TestBed.createComponent(Checkout);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the checkout component', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize with an invalid form', () => {
    expect(component.checkoutForm.invalid).toBe(true);
    expect(component.checkoutForm.controls.fullName.hasError('required')).toBe(true);
  });

  it('should reject invalid phone numbers and blank names', () => {
    component.checkoutForm.controls.fullName.setValue('   ');
    component.checkoutForm.controls.phoneNumber.setValue('12345');

    expect(component.checkoutForm.controls.fullName.hasError('blankName')).toBe(true);
    expect(component.checkoutForm.controls.phoneNumber.hasError('pattern')).toBe(true);
  });

  it('should submit a valid checkout and navigate to confirmation', () => {
    component.checkoutForm.setValue({
      fullName: 'Janani',
      phoneNumber: '9876543210',
      addressLine1: '  12 Main Road  ',
      addressLine2: ' Near Park ',
      city: ' Coimbatore ',
      state: ' Tamil Nadu ',
      postalCode: '641001',
      country: 'India'
    });

    component.submitAddress();

    expect(orderService.checkout).toHaveBeenCalledWith({
      addressLine1: '12 Main Road',
      addressLine2: 'Near Park',
      city: 'Coimbatore',
      state: 'Tamil Nadu',
      postalCode: '641001',
      country: 'India',
      paymentMethod: 'Card'
    });

    expect(router.navigate).toHaveBeenCalledWith(
      ['/order-confirmation'],
      { queryParams: { orderId: 10 } }
    );

    expect(component.isSubmitting).toBe(false);
  });

  it('should not submit when the form is invalid', () => {
    component.submitAddress();

    expect(orderService.checkout).not.toHaveBeenCalled();
    expect(component.checkoutForm.touched).toBe(true);
  });

  it('should display checkout API errors', () => {
    orderService.checkout.mockReturnValue(
      throwError(() => new HttpErrorResponse({
        status: 400,
        error: { message: 'Insufficient stock' }
      }))
    );

    component.checkoutForm.setValue({
      fullName: 'Janani',
      phoneNumber: '9876543210',
      addressLine1: '12 Main Road',
      addressLine2: '',
      city: 'Coimbatore',
      state: 'Tamil Nadu',
      postalCode: '641001',
      country: 'India'
    });

    component.submitAddress();

    expect(component.checkoutError).toBe('Insufficient stock');
    expect(component.isSubmitting).toBe(false);
  });
});
