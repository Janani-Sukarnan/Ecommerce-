
import { Component, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { OrderService } from '../../services/order';
import { OrderDetails } from '../../models/order';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './order-confirmation.html',
  styleUrl: './order-confirmation.css'
})
export class OrderConfirmation implements OnInit {
  private route = inject(ActivatedRoute);
  private orderService = inject(OrderService);
  private cdr = inject(ChangeDetectorRef);

  order: OrderDetails | null = null;
  error = '';
  isLoading = true;

  ngOnInit(): void {
    const orderId = Number(
      this.route.snapshot.queryParamMap.get('orderId')
    );

    console.log('Order ID:', orderId);

    if (!orderId || !Number.isInteger(orderId)) {
      this.error = 'Order information is unavailable.';
      this.isLoading = false;
      this.cdr.detectChanges();
      return;
    }

    this.orderService.getOrderDetails(orderId).subscribe({
      next: (response) => {
        console.log('Order details received:', response);

        this.order = response;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Order details error:', err);

        this.error = 'Unable to load your order details.';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }
}
