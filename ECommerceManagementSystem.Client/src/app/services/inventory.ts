import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  InventoryItem,
  StockAdjustmentRequest
} from '../models/inventory';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5248/api/admin/inventory';

  getInventory(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(this.apiUrl);
  }

  getLowStock(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/low-stock`);
  }

  getOutOfStock(): Observable<InventoryItem[]> {
    return this.http.get<InventoryItem[]>(`${this.apiUrl}/out-of-stock`);
  }

  adjustStock(
    productId: number,
    request: StockAdjustmentRequest
  ): Observable<InventoryItem> {
    return this.http.post<InventoryItem>(
      `${this.apiUrl}/${productId}/adjust`,
      request
    );
  }
}
