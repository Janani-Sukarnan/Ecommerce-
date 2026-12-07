
import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import {
  vi,
  describe,
  it,
  expect,
  beforeEach,
  afterEach
} from 'vitest';

import { ProductManagement } from './product-management';
import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { Product } from '../../models/product';
import { Category } from '../../models/category';

describe('ProductManagement', () => {
  let component: ProductManagement;
  let fixture: ComponentFixture<ProductManagement>;

  let productService: {
    getProducts: ReturnType<typeof vi.fn>;
    getProductById: ReturnType<typeof vi.fn>;
    createProduct: ReturnType<typeof vi.fn>;
    updateProduct: ReturnType<typeof vi.fn>;
    deleteProduct: ReturnType<typeof vi.fn>;
  };

  let categoryService: {
    getCategories: ReturnType<typeof vi.fn>;
  };

  const mockProducts: Product[] = [
    {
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
    },
    {
      productId: 2,
      categoryId: 2,
      categoryName: 'Clothing',
      productName: 'Cotton Shirt',
      description: 'Cotton casual shirt',
      sku: 'CLO-SHIRT-001',
      price: 799,
      stockQuantity: 15,
      isActive: true,
      createdAt: '2026-12-07T10:00:00'
    }
  ];

  const mockCategories: Category[] = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true,
      createdAt: '2026-12-07T10:00:00'
    },
    {
      categoryId: 2,
      categoryName: 'Clothing',
      description: 'Clothing products',
      isActive: false,
      createdAt: '2026-12-07T10:00:00'
    }
  ];

  beforeEach(async () => {
    productService = {
      getProducts: vi.fn().mockReturnValue(of(mockProducts)),
      getProductById: vi.fn().mockReturnValue(of(mockProducts[0])),
      createProduct: vi.fn().mockReturnValue(of(mockProducts[0])),
      updateProduct: vi.fn().mockReturnValue(of(mockProducts[0])),
      deleteProduct: vi.fn().mockReturnValue(of(void 0))
    };

    categoryService = {
      getCategories: vi.fn().mockReturnValue(of(mockCategories))
    };

    await TestBed.configureTestingModule({
      imports: [ProductManagement],
      providers: [
        { provide: ProductService, useValue: productService },
        { provide: CategoryService, useValue: categoryService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductManagement);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load products during initialization', () => {
    expect(productService.getProducts).toHaveBeenCalled();
    expect(component.products.length).toBe(2);
    expect(component.products[0].productName).toBe('Wireless Mouse');
  });

  it('should load only active categories', () => {
    expect(categoryService.getCategories).toHaveBeenCalled();
    expect(component.categories.length).toBe(1);
    expect(component.categories[0].categoryName).toBe('Electronics');
  });

  it('should display an error when loading products fails', () => {
    productService.getProducts.mockReturnValue(
      throwError(() => ({
        error: { message: 'Unable to load products' }
      }))
    );

    component.loadProducts();

    expect(component.errorMessage).toBe('Unable to load products');
    expect(component.loading).toBe(false);
  });

  it('should add a product successfully', () => {
    component.productName = 'Keyboard';
    component.description = 'Mechanical keyboard';
    component.sku = 'ELEC-KEY-001';
    component.price = 1200;
    component.stockQuantity = 10;
    component.categoryId = 1;

    component.saveProduct();

    expect(productService.createProduct).toHaveBeenCalledWith({
      productName: 'Keyboard',
      description: 'Mechanical keyboard',
      sku: 'ELEC-KEY-001',
      price: 1200,
      stockQuantity: 10,
      categoryId: 1
    });

    expect(component.successMessage).toBe('Product added successfully.');
    expect(component.productName).toBe('');
    expect(component.editingId).toBeNull();
  });

  it('should reject incomplete product details', () => {
    component.productName = 'Keyboard';
    component.saveProduct();

    expect(productService.createProduct).not.toHaveBeenCalled();
    expect(component.errorMessage).toBe(
      'Please complete all required fields.'
    );
  });

  it('should load product details into the form for editing', () => {
    component.editProduct(mockProducts[1]);

    expect(component.editingId).toBe(2);
    expect(component.productName).toBe('Cotton Shirt');
    expect(component.description).toBe('Cotton casual shirt');
    expect(component.sku).toBe('CLO-SHIRT-001');
    expect(component.price).toBe(799);
    expect(component.stockQuantity).toBe(15);
    expect(component.categoryId).toBe(2);
    expect(component.isActive).toBe(true);
  });

  it('should update an existing product successfully', () => {
    component.editProduct(mockProducts[0]);
    component.productName = 'Updated Mouse';
    component.price = 699;

    component.saveProduct();

    expect(productService.updateProduct).toHaveBeenCalledWith(1, {
      productName: 'Updated Mouse',
      description: 'Wireless optical mouse',
      sku: 'ELEC-MOUSE-001',
      price: 699,
      stockQuantity: 25,
      categoryId: 1,
      isActive: true
    });

    expect(component.successMessage).toBe('Product updated successfully.');
    expect(component.editingId).toBeNull();
  });

  it('should display product details', () => {
    component.viewProduct(mockProducts[0]);

    expect(productService.getProductById).toHaveBeenCalledWith(1);
    expect(component.selectedProduct?.productName).toBe('Wireless Mouse');
  });

  it('should reset the product form', () => {
    component.editProduct(mockProducts[0]);

    component.resetForm();

    expect(component.editingId).toBeNull();
    expect(component.productName).toBe('');
    expect(component.description).toBe('');
    expect(component.sku).toBe('');
    expect(component.price).toBeNull();
    expect(component.stockQuantity).toBeNull();
    expect(component.categoryId).toBeNull();
    expect(component.isActive).toBe(true);
  });

  it('should delete a product after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.deleteProduct(1);

    expect(productService.deleteProduct).toHaveBeenCalledWith(1);
    expect(component.successMessage).toBe('Product deleted successfully.');
  });

  it('should not delete a product when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.deleteProduct(1);

    expect(productService.deleteProduct).not.toHaveBeenCalled();
  });

  it('should display an error when product creation fails', () => {
    productService.createProduct.mockReturnValue(
      throwError(() => ({
        error: { message: 'SKU already exists' }
      }))
    );

    component.productName = 'Keyboard';
    component.sku = 'DUPLICATE-SKU';
    component.price = 1200;
    component.stockQuantity = 10;
    component.categoryId = 1;

    component.saveProduct();

    expect(component.errorMessage).toBe('SKU already exists');
  });

  it('should display an error when viewing a product fails', () => {
    productService.getProductById.mockReturnValue(
      throwError(() => ({
        error: { message: 'Product not found' }
      }))
    );

    component.viewProduct(mockProducts[0]);

    expect(component.errorMessage).toBe('Product not found');
  });
});
