
import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';

import { CategoryService } from './category';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5248/api/category';

  const mockCategory = {
    categoryId: 1,
    categoryName: 'Electronics',
    description: 'Electronic products',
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

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should retrieve all categories using GET', () => {
    service.getCategories().subscribe(categories => {
      expect(categories.length).toBe(1);
      expect(categories[0].categoryName).toBe('Electronics');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');
    request.flush([mockCategory]);
  });

  it('should retrieve a category by ID', () => {
    service.getCategoryById(1).subscribe(category => {
      expect(category.categoryId).toBe(1);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');
    request.flush(mockCategory);
  });

  it('should create a category using POST', () => {
    const categoryRequest = {
      categoryName: 'Books',
      description: 'Books and stationery'
    };

    service.createCategory(categoryRequest).subscribe(category => {
      expect(category.categoryName).toBe('Electronics');
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(categoryRequest);

    request.flush(mockCategory);
  });

  it('should update a category using PUT', () => {
    const updateRequest = {
      categoryName: 'Updated Electronics',
      description: 'Updated description',
      isActive: true
    };

    service.updateCategory(1, updateRequest).subscribe(category => {
      expect(category.categoryId).toBe(1);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updateRequest);

    request.flush(mockCategory);
  });

  it('should delete a category using DELETE', () => {
  service.deleteCategory(1).subscribe(response => {
    expect(response).toBeNull();
  });

  const request = httpMock.expectOne(`${apiUrl}/1`);

  expect(request.request.method).toBe('DELETE');
  request.flush(null);
});

  it('should handle category API errors', () => {
    service.getCategories().subscribe({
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
