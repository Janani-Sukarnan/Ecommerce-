
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { AdminOrder } from '../../models/order';
import { OrderService } from '../../services/order';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, DatePipe],
  templateUrl: './admin-orders.html',
  styleUrl: './admin-orders.css'
})
export class AdminOrders implements OnInit {
  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  orders: AdminOrder[] = [];
  selectedStatuses: Record<number, string> = {};

  loading = true;
  updatingOrderId: number | null = null;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading = true;
    this.errorMessage = '';
    this.cdr.markForCheck();

    this.orderService.getAllOrders().subscribe({
      next: orders => {
        this.orders = orders;
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.errorMessage = 'Unable to load orders. Please try again.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  getNextStatus(status: string): string {
    const transitions: Record<string, string> = {
      Confirmed: 'Processing',
      Processing: 'Shipped',
      Shipped: 'Delivered'
    };

    return transitions[status] ?? '';
  }

  updateStatus(order: AdminOrder): void {
    const nextStatus = this.selectedStatuses[order.orderId];

    if (!nextStatus || this.updatingOrderId !== null) {
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';
    this.updatingOrderId = order.orderId;
    this.cdr.markForCheck();

    this.orderService.updateOrderStatus(order.orderId, nextStatus).subscribe({
      next: () => {
        this.successMessage =
          `Order ${order.orderNumber} updated to ${nextStatus}.`;

        delete this.selectedStatuses[order.orderId];
        this.updatingOrderId = null;
        this.cdr.markForCheck();

        this.loadOrders();
      },
      error: error => {
        this.errorMessage =
          error.error?.message ||
          error.error?.title ||
          'Unable to update order status. Please try again.';

        this.updatingOrderId = null;
        this.cdr.markForCheck();
      }
    });
  }
}
