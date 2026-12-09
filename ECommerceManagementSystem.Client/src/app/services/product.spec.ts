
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
});
