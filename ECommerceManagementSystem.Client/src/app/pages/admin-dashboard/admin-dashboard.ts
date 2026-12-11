import { Component, OnInit, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { forkJoin } from 'rxjs';
import { DashboardService } from '../../services/dashboard';
import {
  DashboardSummary,
  ProductSales,
  OrderStatusSummary
} from '../../models/dashboard';
import { InventoryItem } from '../../models/inventory';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {
  private dashboardService = inject(DashboardService);

  summary: DashboardSummary | null = null;
  sales: ProductSales[] = [];
  orderStatuses: OrderStatusSummary[] = [];
  lowStockItems: InventoryItem[] = [];

  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.errorMessage = '';

    forkJoin({
      summary: this.dashboardService.getSummary(),
      sales: this.dashboardService.getSales(),
      orderStatuses: this.dashboardService.getOrderStatus(),
      lowStockItems: this.dashboardService.getLowStock()
    }).subscribe({
      next: (data) => {
        this.summary = data.summary;
        this.sales = data.sales;
        this.orderStatuses = data.orderStatuses;
        this.lowStockItems = data.lowStockItems;
        this.loading = false;
      },
      error: (error) => {
        console.error('Dashboard loading failed:', error);
        this.errorMessage = 'Unable to load dashboard data. Please try again.';
        this.loading = false;
      }
    });
  }
}
