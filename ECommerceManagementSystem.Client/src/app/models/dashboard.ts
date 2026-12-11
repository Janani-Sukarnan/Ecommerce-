export interface DashboardSummary {
  totalSales: number;
  totalOrders: number;
  totalProducts: number;
  totalCustomers: number;
  pendingOrders: number;
  confirmedOrders: number;
  processingOrders: number;
  shippedOrders: number;
  deliveredOrders: number;
  cancelledOrders: number;
  lowStockProducts: number;
  outOfStockProducts: number;
}

export interface ProductSales {
  productId: number;
  productName: string;
  totalQuantitySold: number;
  totalSales: number;
}

export interface OrderStatusSummary {
  orderStatus: string;
  orderCount: number;
}
