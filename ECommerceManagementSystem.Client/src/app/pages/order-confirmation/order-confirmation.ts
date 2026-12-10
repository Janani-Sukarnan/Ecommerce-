
import { Component, inject, OnInit } from '@angular/core';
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

  order: OrderDetails | null = null;
  error = '';
  isLoading = true;

  ngOnInit(): void {
    const orderId = Number(
      this.route.snapshot.queryParamMap.get('orderId')
    );

    if (!orderId || !Number.isInteger(orderId)) {
      this.error = 'Order information is unavailable.';
      this.isLoading = false;
      return;
    }

    this.orderService.getOrderDetails(orderId).subscribe({
      next: (order) => {
        this.order = order;
        this.isLoading = false;
      },
      error: () => {
        this.error = 'Unable to load your order details.';
        this.isLoading = false;
      }
    });
  }
}
