
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { OrderService } from '../../services/order';
import { OrderDetails as OrderDetailsModel } from '../../models/order';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [DatePipe, DecimalPipe, RouterLink],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetailsComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  order: OrderDetailsModel | null = null;
  isLoading = true;
  isCancelling = false;
  errorMessage = '';
  actionMessage = '';

  get canCancel(): boolean {
    return this.order?.orderStatus === 'Pending' ||
           this.order?.orderStatus === 'Confirmed';
  }

  ngOnInit(): void {
    const orderId = Number(this.route.snapshot.paramMap.get('orderId'));

    if (!orderId || !Number.isInteger(orderId)) {
      this.errorMessage = 'Invalid order ID.';
      this.isLoading = false;
      return;
    }

    this.loadOrder(orderId);
  }

  loadOrder(orderId: number): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.orderService.getOrderDetails(orderId).subscribe({
      next: (response) => {
        this.order = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to load order details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  cancelOrder(): void {
    if (!this.order || !this.canCancel || this.isCancelling) {
      return;
    }

    const confirmed = window.confirm(
      'Are you sure you want to cancel this order?'
    );

    if (!confirmed) {
      return;
    }

    this.isCancelling = true;
    this.actionMessage = '';
    this.errorMessage = '';

    this.orderService.cancelOrder(this.order.orderId).subscribe({
      next: (response) => {
        if (this.order) {
          this.order.orderStatus = 'Cancelled';

          if (this.order.paymentStatus === 'Successful') {
            this.order.paymentStatus = 'Refunded';
          }
        }

        this.actionMessage = response.message;
        this.isCancelling = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to cancel this order.';
        this.isCancelling = false;
        this.cdr.detectChanges();
      }
    });
  }
}
