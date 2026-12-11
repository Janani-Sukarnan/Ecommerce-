export interface InventoryItem {
  inventoryId: number;
  productId: number;
  productName: string;
  sku: string;
  availableStock: number;
  reorderLevel: number;
  isLowStock: boolean;
  isOutOfStock: boolean;
  lastUpdated: string;
}

export interface StockAdjustmentRequest {
  quantityChange: number;
  reason: string;
}
