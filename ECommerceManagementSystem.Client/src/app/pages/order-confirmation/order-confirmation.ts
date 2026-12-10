
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './order-confirmation.html',
  styleUrl: './order-confirmation.css'
})
export class OrderConfirmation {
  // Temporary display data until checkout is connected to order creation.
  orderNumber = 'ORD-DEMO-001';
  orderStatus = 'Pending';
}
