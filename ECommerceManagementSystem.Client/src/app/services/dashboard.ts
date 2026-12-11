import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  DashboardSummary,
  ProductSales,
  OrderStatusSummary
} from '../models/dashboard';
import { InventoryItem } from '../models/inventory';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5248/api/admin/dashboard';

  getSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.apiUrl}/summary`);
  }

  getSales(): Observable<ProductSales[]> {
    return this.http.get<ProductSales[]>(`${this.apiUrl}/sales`);
  }

  getOrderStatus(): Observable<OrderStatusSummary[]> {
    return this.http.get<OrderStatusSummary[]>(
      `${this.apiUrl}/order-status`
    );
  }

  getLowStock(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/low-stock`);
  }
}
