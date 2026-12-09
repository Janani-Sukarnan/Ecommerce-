
import {
  Component,
  OnInit,
  ChangeDetectorRef,
  inject
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import { ProductService } from '../../services/product';
import { CategoryService } from '../../services/category';
import { CartService } from '../../services/cart';
import {
  Product,
  ProductRequest,
  UpdateProductRequest,
  ProductSearchRequest
} from '../../models/product';

import { Category } from '../../models/category';
import { TokenService } from '../../services/token';
import { PageHeader } from '../../shared/components/page-header/page-header';
import { UppercaseFirstPipe } from '../../shared/pipes/uppercase-first-pipe';
import { HighlightDirective } from '../../shared/directives/highlight.directive';

@Component({
  selector: 'app-product-management',
  standalone: true,
  imports: [
    FormsModule,
    PageHeader,
    UppercaseFirstPipe,
    HighlightDirective
  ],
  templateUrl: './product-management.html',
  styleUrl: './product-management.css'
})
export class ProductManagement implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);
  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);
  private tokenService = inject(TokenService);

  isAdmin = this.tokenService.getRole() === 'Admin';
  products: Product[] = [];
  categories: Category[] = [];
  selectedProduct: Product | null = null;

  productName = '';
  description = '';
  sku = '';
  price: number | null = null;
  stockQuantity: number | null = null;
  categoryId: number | null = null;
  isActive = true;

  editingId: number | null = null;
  loading = false;
  errorMessage = '';
  successMessage = '';
  searchTerm = '';
  searchCategoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;

  sortBy = 'name';
  sortDirection = 'asc';

  pageNumber = 1;
  pageSize = 10;
  totalCount = 0;
  totalPages = 0;

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
  this.loading = true;
  this.errorMessage = '';

  const request: ProductSearchRequest = {
    searchTerm: this.searchTerm,
    categoryId: this.searchCategoryId ?? undefined,
    minPrice: this.minPrice ?? undefined,
    maxPrice: this.maxPrice ?? undefined,
    sortBy: this.sortBy,
    sortDirection: this.sortDirection,
    pageNumber: this.pageNumber,
    pageSize: this.pageSize
  };

  this.productService.searchProducts(request).subscribe({
    next: response => {
      this.products = response.items;
      this.totalCount = response.totalCount;
      this.totalPages = response.totalPages;
      this.pageNumber = response.pageNumber;
      this.pageSize = response.pageSize;

      this.loading = false;
      this.cdr.detectChanges();
    },
    error: error => {
      this.showError(error);
      this.loading = false;
      this.cdr.detectChanges();
    }
  });
}

  loadCategories(): void {
    this.categoryService.getCategories().subscribe({
      next: data => {
        this.categories = data.filter(category => category.isActive);
        this.cdr.detectChanges();
      },
      error: error => {
        this.showError(error);
        this.cdr.detectChanges();
      }
    });
  }

  saveProduct(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (
      !this.productName.trim() ||
      !this.sku.trim() ||
      this.price === null ||
      this.stockQuantity === null ||
      this.categoryId === null
    ) {
      this.errorMessage = 'Please complete all required fields.';
      return;
    }

    const request: ProductRequest = {
      productName: this.productName.trim(),
      description: this.description.trim() || null,
      sku: this.sku.trim(),
      price: this.price,
      stockQuantity: this.stockQuantity,
      categoryId: this.categoryId
    };

    if (this.editingId === null) {
      this.productService.createProduct(request).subscribe({
        next: () => {
          this.successMessage = 'Product added successfully.';
          this.resetForm();
          this.loadProducts();
          this.cdr.detectChanges();
        },
        error: error => {
          this.showError(error);
          this.cdr.detectChanges();
        }
      });
    } else {
      const updateRequest: UpdateProductRequest = {
        ...request,
        isActive: this.isActive
      };

      this.productService.updateProduct(
        this.editingId,
        updateRequest
      ).subscribe({
        next: () => {
          this.successMessage = 'Product updated successfully.';
          this.resetForm();
          this.loadProducts();
          this.cdr.detectChanges();
        },
        error: error => {
          this.showError(error);
          this.cdr.detectChanges();
        }
      });
    }
  }

  editProduct(product: Product): void {
    this.selectedProduct = null;
    this.editingId = product.productId;
    this.productName = product.productName;
    this.description = product.description ?? '';
    this.sku = product.sku;
    this.price = product.price;
    this.stockQuantity = product.stockQuantity;
    this.categoryId = product.categoryId;
    this.isActive = product.isActive;
    this.successMessage = '';
    this.errorMessage = '';
  }

  viewProduct(product: Product): void {
    this.productService.getProductById(product.productId).subscribe({
      next: data => {
        this.selectedProduct = data;
        this.cdr.detectChanges();
      },
      error: error => {
        this.showError(error);
        this.cdr.detectChanges();
      }
    });
  }

  deleteProduct(id: number): void {
    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully.';
        this.selectedProduct = null;
        this.loadProducts();
        this.cdr.detectChanges();
      },
      error: error => {
        this.showError(error);
        this.cdr.detectChanges();
      }
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.productName = '';
    this.description = '';
    this.sku = '';
    this.price = null;
    this.stockQuantity = null;
    this.categoryId = null;
    this.isActive = true;
  }

  private showError(error: any): void {
    this.errorMessage =
      error.error?.message ||
      error.error?.title ||
      'Something went wrong. Please try again.';
  }
  applySearch(): void {
  if (
    this.minPrice !== null &&
    this.maxPrice !== null &&
    this.minPrice > this.maxPrice
  ) {
    this.errorMessage = 'Minimum price cannot exceed maximum price.';
    return;
  }

  this.errorMessage = '';
  this.pageNumber = 1;
  this.loadProducts();
}

clearSearch(): void {
  this.searchTerm = '';
  this.searchCategoryId = null;
  this.minPrice = null;
  this.maxPrice = null;
  this.sortBy = 'name';
  this.sortDirection = 'asc';
  this.pageNumber = 1;

  this.loadProducts();
}

changePage(page: number): void {
  if (page < 1 || page > this.totalPages) {
    return;
  }

  this.pageNumber = page;
  this.loadProducts();
}
changePageSize(): void {
  this.pageNumber = 1;
  this.loadProducts();
}
addToCart(product: Product): void {
  this.errorMessage = '';
  this.successMessage = '';

  if (this.isAdmin) {
    return;
  }

  if (!product.isActive || product.stockQuantity <= 0) {
    this.errorMessage = 'This product is currently unavailable.';
    return;
  }

  this.cartService.addItem({
    productId: product.productId,
    quantity: 1
  }).subscribe({
    next: () => {
      this.successMessage = `${product.productName} added to your cart.`;
      this.cdr.detectChanges();
    },
    error: error => {
      this.showError(error);
      this.cdr.detectChanges();
    }
  });
}
}
