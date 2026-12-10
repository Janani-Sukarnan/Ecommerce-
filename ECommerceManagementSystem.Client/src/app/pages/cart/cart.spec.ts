
import { TestBed } from '@angular/core/testing';
import { BehaviorSubject, of, throwError } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { provideRouter } from '@angular/router';
import { Cart } from './cart';
import { CartService } from '../../services/cart';
import { Cart as CartModel } from '../../models/cart';

describe('Cart Component', () => {
  let fixture: ReturnType<typeof TestBed.createComponent<Cart>>;
  let component: Cart;
  let cartSubject: BehaviorSubject<CartModel | null>;
  let cartServiceMock: {
    cart$: ReturnType<BehaviorSubject<CartModel | null>['asObservable']>;
    getCart: ReturnType<typeof vi.fn>;
    updateItem: ReturnType<typeof vi.fn>;
    removeItem: ReturnType<typeof vi.fn>;
  };

  const mockCart: CartModel = {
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

  const emptyCart: CartModel = {
    cartId: 1,
    items: [],
    totalItems: 0,
    totalAmount: 0
  };

  beforeEach(() => {
    cartSubject = new BehaviorSubject<CartModel | null>(null);

    cartServiceMock = {
      cart$: cartSubject.asObservable(),

      getCart: vi.fn(() => {
        cartSubject.next(mockCart);
        return of(mockCart);
      }),

      updateItem: vi.fn(() => {
        cartSubject.next(mockCart);
        return of(mockCart);
      }),

      removeItem: vi.fn(() => {
        cartSubject.next(emptyCart);
        return of(emptyCart);
      })
    };

    TestBed.configureTestingModule({
      imports: [Cart],
      providers: [
  { provide: CartService, useValue: cartServiceMock },
  provideRouter([])
]
    });

    fixture = TestBed.createComponent(Cart);
    component = fixture.componentInstance;
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load and display cart items', () => {
    fixture.detectChanges();

    const content = fixture.nativeElement.textContent;

    expect(cartServiceMock.getCart).toHaveBeenCalled();
    expect(content).toContain('Wireless Mouse');
    expect(content).toContain('ELEC-MOUSE-001');
    expect(content).toContain('₹1,198.00');
  });

  it('should display an empty cart message', () => {
    cartServiceMock.getCart.mockImplementation(() => {
      cartSubject.next(emptyCart);
      return of(emptyCart);
    });

    fixture.detectChanges();

    const content = fixture.nativeElement.textContent;

    expect(content).toContain('Your cart is empty');
    expect(content).toContain('Continue Shopping');
  });

  it('should update item quantity', () => {
    fixture.detectChanges();

    const item = mockCart.items[0];
    item.quantity = 3;

    component.updateQuantity(item);
    fixture.detectChanges();

    expect(cartServiceMock.updateItem).toHaveBeenCalledWith(
      10,
      { quantity: 3 }
    );
    expect(component.successMessage).toBe('Cart quantity updated.');
    expect(component.updatingItemId).toBeNull();
  });

  it('should remove an item after confirmation', () => {
    fixture.detectChanges();

    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.removeItem(mockCart.items[0]);
    fixture.detectChanges();

    expect(cartServiceMock.removeItem).toHaveBeenCalledWith(10);
    expect(component.successMessage).toBe(
      'Item removed from your cart.'
    );
  });

  it('should display an error when cart loading fails', () => {
    cartServiceMock.getCart.mockReturnValue(
      throwError(() => ({
        error: { message: 'Unable to connect to server.' }
      }))
    );

    fixture.detectChanges();

    expect(component.errorMessage).toBe(
      'Unable to connect to server.'
    );
  });
});
