export interface Product {
  productId: number;
  categoryId: number;
  categoryName: string;
  productName: string;
  description: string | null;
  sku: string;
  price: number;
  stockQuantity: number;
  isActive: boolean;
  createdAt: string;
}

export interface ProductRequest {
  productName: string;
  description: string | null;
  sku: string;
  price: number;
  stockQuantity: number;
  categoryId: number;
}

export interface UpdateProductRequest extends ProductRequest {
  isActive: boolean;
}
export interface ProductSearchRequest {
  searchTerm?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  sortDirection?: string;
  pageNumber?: number;
  pageSize?: number;
}

export interface PagedProductResponse {
  items: Product[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}