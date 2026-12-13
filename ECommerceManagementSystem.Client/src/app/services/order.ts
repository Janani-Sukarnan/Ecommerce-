
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  OrderHistory,
  OrderDetails,
  CheckoutRequest,
  CheckoutResponse,
  AdminOrder
} from '../models/order';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5248/api/orders';

  checkout(request: CheckoutRequest): Observable<CheckoutResponse> {
    return this.http.post<CheckoutResponse>(
      `${this.apiUrl}/checkout`,
      request
    );
  }

  getOrderHistory(): Observable<OrderHistory[]> {
    return this.http.get<OrderHistory[]>(this.apiUrl);
  }

  getOrderDetails(orderId: number): Observable<OrderDetails> {
    return this.http.get<OrderDetails>(`${this.apiUrl}/${orderId}`);
  }

  cancelOrder(orderId: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${this.apiUrl}/${orderId}/cancel`,
      {}
    );
  }
  getAllOrders(): Observable<AdminOrder[]> {
  return this.http.get<AdminOrder[]>(`${this.apiUrl}/admin`);
}

updateOrderStatus(
  orderId: number,
  orderStatus: string
): Observable<{ message: string }> {
  return this.http.put<{ message: string }>(
    `${this.apiUrl}/${orderId}/status`,
    { orderStatus }
  );
}
}
