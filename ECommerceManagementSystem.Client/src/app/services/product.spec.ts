
import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';

import { ProductService } from './product';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/product';

  const mockProduct = {
    productId: 1,
    categoryId: 1,
    categoryName: 'Electronics',
    productName: 'Wireless Mouse',
    description: 'Wireless optical mouse',
    sku: 'ELEC-MOUSE-001',
    price: 599,
    stockQuantity: 25,
    isActive: true,
    createdAt: '2026-12-07T10:00:00'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve all products using GET', () => {
    service.getProducts().subscribe(products => {
      expect(products.length).toBe(1);
      expect(products[0].productName).toBe('Wireless Mouse');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');
    request.flush([mockProduct]);
  });

  it('should retrieve a product by ID', () => {
    service.getProductById(1).subscribe(product => {
      expect(product.productId).toBe(1);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');
    request.flush(mockProduct);
  });

  it('should create a product using POST', () => {
    const productRequest = {
      productName: 'Keyboard',
      description: 'Mechanical keyboard',
      sku: 'ELEC-KEY-001',
      price: 1200,
      stockQuantity: 10,
      categoryId: 1
    };

    service.createProduct(productRequest).subscribe(product => {
      expect(product.productName).toBe('Wireless Mouse');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(productRequest);

    request.flush(mockProduct);
  });

  it('should update a product using PUT', () => {
    const updateRequest = {
      productName: 'Updated Mouse',
      description: 'Updated description',
      sku: 'ELEC-MOUSE-001',
      price: 699,
      stockQuantity: 20,
      categoryId: 1,
      isActive: true
    };

    service.updateProduct(1, updateRequest).subscribe(product => {
      expect(product.productId).toBe(1);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updateRequest);

    request.flush(mockProduct);
  });

  it('should delete a product using DELETE', () => {
    service.deleteProduct(1).subscribe(response => {
      expect(response).toBeNull();
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });

  it('should handle product API errors', () => {
    service.getProducts().subscribe({
      next: () => {
        throw new Error('Expected request to fail');
      },
      error: error => {
        expect(error.status).toBe(500);
      }
    });

    const request = httpMock.expectOne(apiUrl);

    request.flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );
  });
  
  it('should search products with all filter and pagination parameters', () => {
    service.searchProducts({
      searchTerm: ' mouse ',
      categoryId: 1,
      minPrice: 100,
      maxPrice: 700,
      sortBy: 'price',
      sortDirection: 'desc',
      pageNumber: 2,
      pageSize: 5
    }).subscribe(response => {
      expect(response.totalCount).toBe(1);
    });

    const request = httpMock.expectOne(
      req => req.url === `${apiUrl}/search`
    );

    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('searchTerm')).toBe('mouse');
    expect(request.request.params.get('categoryId')).toBe('1');
    expect(request.request.params.get('minPrice')).toBe('100');
    expect(request.request.params.get('maxPrice')).toBe('700');
    expect(request.request.params.get('sortBy')).toBe('price');
    expect(request.request.params.get('sortDirection')).toBe('desc');
    expect(request.request.params.get('pageNumber')).toBe('2');
    expect(request.request.params.get('pageSize')).toBe('5');

    request.flush({
      items: [mockProduct],
      pageNumber: 2,
      pageSize: 5,
      totalCount: 1,
      totalPages: 1
    });
  });

  it('should use default sorting and pagination when optional filters are omitted', () => {
    service.searchProducts({}).subscribe(response => {
      expect(response.items).toEqual([]);
    });

    const request = httpMock.expectOne(
      req => req.url === `${apiUrl}/search`
    );

    expect(request.request.method).toBe('GET');
    expect(request.request.params.has('searchTerm')).toBe(false);
    expect(request.request.params.get('sortBy')).toBe('name');
    expect(request.request.params.get('sortDirection')).toBe('asc');
    expect(request.request.params.get('pageNumber')).toBe('1');
    expect(request.request.params.get('pageSize')).toBe('10');

    request.flush({
      items: [],
      pageNumber: 1,
      pageSize: 10,
      totalCount: 0,
      totalPages: 0
    });
  });

});
