import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  Product,
  ProductRequest,
  UpdateProductRequest,
  ProductSearchRequest,
  PagedProductResponse
} from '../models/product';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5248/api/product';

  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(this.apiUrl);
  }
  searchProducts(
  request: ProductSearchRequest
): Observable<PagedProductResponse> {
  let params = new HttpParams();

  if (request.searchTerm?.trim()) {
    params = params.set('searchTerm', request.searchTerm.trim());
  }

  if (request.categoryId !== undefined) {
    params = params.set('categoryId', request.categoryId);
  }

  if (request.minPrice !== undefined) {
    params = params.set('minPrice', request.minPrice);
  }

  if (request.maxPrice !== undefined) {
    params = params.set('maxPrice', request.maxPrice);
  }

  params = params
    .set('sortBy', request.sortBy ?? 'name')
    .set('sortDirection', request.sortDirection ?? 'asc')
    .set('pageNumber', request.pageNumber ?? 1)
    .set('pageSize', request.pageSize ?? 10);

  return this.http.get<PagedProductResponse>(
    `${this.apiUrl}/search`,
    { params }
  );
}
  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  createProduct(request: ProductRequest): Observable<Product> {
    return this.http.post<Product>(this.apiUrl, request);
  }

  updateProduct(
    id: number,
    request: UpdateProductRequest
  ): Observable<Product> {
    return this.http.put<Product>(`${this.apiUrl}/${id}`, request);
  }

  deleteProduct(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}