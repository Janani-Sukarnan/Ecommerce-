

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

export interface CheckoutRequest {
  addressLine1: string;
  addressLine2?: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  paymentMethod: string;
}

export interface CheckoutResponse {
  orderId: number;
  orderNumber: string;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  paymentStatus: string;
  items: OrderItem[];
}
export interface AdminOrder {
  orderId: number;
  orderNumber: string;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  customerId: number;
  customerName: string;
  customerEmail: string;
}