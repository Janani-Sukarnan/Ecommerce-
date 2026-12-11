import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InventoryService } from '../../services/inventory';

import {
  InventoryItem,
  StockAdjustmentRequest
} from '../../models/inventory';

@Component({
  selector: 'app-admin-inventory',
  standalone: true,
  imports: [FormsModule, DatePipe],
  templateUrl: './admin-inventory.html',
  styleUrl: './admin-inventory.css'
})
export class AdminInventory implements OnInit {
  private inventoryService = inject(InventoryService);

  inventory: InventoryItem[] = [];
  selectedFilter = 'all';

  selectedProductId: number | null = null;
  quantityChange = 0;
  reason = '';

  loading = true;
  adjusting = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadInventory();
  }

  get filteredInventory(): InventoryItem[] {
    if (this.selectedFilter === 'low') {
      return this.inventory.filter(item => item.isLowStock);
    }

    if (this.selectedFilter === 'out') {
      return this.inventory.filter(item => item.isOutOfStock);
    }

    return this.inventory;
  }

  loadInventory(): void {
    this.loading = true;
    this.errorMessage = '';

    this.inventoryService.getInventory().subscribe({
      next: items => {
        this.inventory = items;
        this.loading = false;
      },
      error: error => {
        console.error('Inventory loading failed:', error);
        this.errorMessage = 'Unable to load inventory. Please try again.';
        this.loading = false;
      }
    });
  }

  adjustStock(): void {
    if (
      this.selectedProductId === null ||
      this.quantityChange === 0 ||
      !this.reason.trim()
    ) {
      this.errorMessage = 'Select a product, enter a non-zero quantity change and provide a reason.';
      return;
    }

    const request: StockAdjustmentRequest = {
      quantityChange: this.quantityChange,
      reason: this.reason.trim()
    };

    this.adjusting = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.inventoryService.adjustStock(
      this.selectedProductId,
      request
    ).subscribe({
      next: updatedItem => {
        this.inventory = this.inventory.map(item =>
          item.productId === updatedItem.productId ? updatedItem : item
        );

        this.successMessage = 'Stock adjusted successfully.';
        this.quantityChange = 0;
        this.reason = '';
        this.selectedProductId = null;
        this.adjusting = false;
      },
      error: error => {
        console.error('Stock adjustment failed:', error);
        this.errorMessage = 'Unable to adjust stock. Please check the quantity and try again.';
        this.adjusting = false;
      }
    });
  }
}
