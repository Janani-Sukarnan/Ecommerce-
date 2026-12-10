
export interface OrderHistory {
  orderId: number;
  orderNumber: string;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
}

export interface OrderItem {
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  subTotal: number;
}

export interface OrderDetails extends OrderHistory {
  paymentStatus: string;
  shippingAddressLine1: string;
  shippingAddressLine2?: string | null;
  shippingCity: string;
  shippingState: string;
  shippingPostalCode: string;
  shippingCountry: string;
  items: OrderItem[];
}
