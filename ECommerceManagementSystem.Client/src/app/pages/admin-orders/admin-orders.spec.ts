
import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of, throwError, NEVER } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';

import { AdminOrders } from './admin-orders';
import { OrderService } from '../../services/order';
import { AdminOrder } from '../../models/order';

describe('AdminOrders', () => {
  let fixture: ComponentFixture<AdminOrders>;
  let component: AdminOrders;

  let orderService: {
    getAllOrders: ReturnType<typeof vi.fn>;
    updateOrderStatus: ReturnType<typeof vi.fn>;
  };

  const mockOrders: AdminOrder[] = [
    {
      orderId: 1,
      orderNumber: 'ORD-001',
      orderDate: '2026-12-11T10:00:00',
      totalAmount: 499.99,
      orderStatus: 'Confirmed',
      customerId: 1,
      customerName: 'Janani',
      customerEmail: 'janani@example.com'
    },
    {
      orderId: 2,
      orderNumber: 'ORD-002',
      orderDate: '2026-12-12T11:00:00',
      totalAmount: 599.00,
      orderStatus: 'Cancelled',
      customerId: 1,
      customerName: 'Janani',
      customerEmail: 'janani@example.com'
    }
  ];

  beforeEach(() => {
    orderService = {
      getAllOrders: vi.fn().mockReturnValue(of(mockOrders)),
      updateOrderStatus: vi.fn().mockReturnValue(of({ message: 'Updated' }))
    };

    TestBed.configureTestingModule({
      imports: [AdminOrders],
      providers: [
        {
          provide: OrderService,
          useValue: orderService
        }
      ]
    });

    fixture = TestBed.createComponent(AdminOrders);
    component = fixture.componentInstance;
  });

  it('should create the Admin Orders component', () => {
    expect(component).toBeTruthy();
  });

  it('should load all orders when initialized', () => {
    fixture.detectChanges();

    expect(orderService.getAllOrders).toHaveBeenCalledOnce();
    expect(component.orders).toEqual(mockOrders);
    expect(component.loading).toBe(false);
  });

  it('should display order and customer details', () => {
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent;

    expect(text).toContain('Manage Orders');
    expect(text).toContain('ORD-001');
    expect(text).toContain('ORD-002');
    expect(text).toContain('Janani');
    expect(text).toContain('janani@example.com');
    expect(text).toContain('Confirmed');
    expect(text).toContain('Cancelled');
  });

  it('should display loading message while orders are loading', () => {
    orderService.getAllOrders.mockReturnValue(NEVER);

    fixture.detectChanges();

    expect(component.loading).toBe(true);
    expect(fixture.nativeElement.textContent).toContain(
      'Loading orders...'
    );
  });

  it('should display an empty message when no orders exist', () => {
    orderService.getAllOrders.mockReturnValue(of([]));

    fixture.detectChanges();

    expect(component.orders).toEqual([]);
    expect(component.loading).toBe(false);
    expect(fixture.nativeElement.textContent).toContain(
      'No orders found.'
    );
  });

  it('should display an error when loading orders fails', () => {
    orderService.getAllOrders.mockReturnValue(
      throwError(() => new Error('Server error'))
    );

    fixture.detectChanges();

    expect(component.loading).toBe(false);
    expect(component.errorMessage).toBe(
      'Unable to load orders. Please try again.'
    );
    expect(fixture.nativeElement.textContent).toContain(
      'Unable to load orders. Please try again.'
    );
  });

  it('should return the correct next status', () => {
    expect(component.getNextStatus('Confirmed')).toBe('Processing');
    expect(component.getNextStatus('Processing')).toBe('Shipped');
    expect(component.getNextStatus('Shipped')).toBe('Delivered');
    expect(component.getNextStatus('Cancelled')).toBe('');
    expect(component.getNextStatus('Delivered')).toBe('');
  });

  it('should update an order status successfully', () => {
    fixture.detectChanges();

    component.selectedStatuses[1] = 'Processing';
    component.updateStatus(mockOrders[0]);

    expect(orderService.updateOrderStatus).toHaveBeenCalledWith(
      1,
      'Processing'
    );

    expect(component.successMessage).toContain('ORD-001');
    expect(component.successMessage).toContain('Processing');
    expect(component.selectedStatuses[1]).toBeUndefined();

    // One call during initialization and another after the update.
    expect(orderService.getAllOrders).toHaveBeenCalledTimes(2);
  });

  it('should display an error when status update fails', () => {
    fixture.detectChanges();

    orderService.updateOrderStatus.mockReturnValue(
      throwError(() => ({
        error: { message: 'Invalid status transition' }
      }))
    );

    component.selectedStatuses[1] = 'Delivered';
    component.updateStatus(mockOrders[0]);

    expect(component.errorMessage).toBe(
      'Invalid status transition'
    );
  });

  it('should not update an order when no next status is selected', () => {
    fixture.detectChanges();

    component.updateStatus(mockOrders[0]);

    expect(orderService.updateOrderStatus).not.toHaveBeenCalled();
  });
});
