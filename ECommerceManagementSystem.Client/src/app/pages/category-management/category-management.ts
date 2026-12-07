import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  CategoryService,
  CategoryRequest,
  UpdateCategoryRequest
} from '../../services/category';
import { Category } from '../../models/category';

@Component({
  selector: 'app-category-management',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './category-management.html',
  styleUrl: './category-management.css'
})
export class CategoryManagement implements OnInit {
  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  categories: Category[] = [];
  categoryName = '';
  description = '';
  isActive = true;
  editingId: number | null = null;

  loading = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
  console.log('Category Management: loading started');

  this.loading = true;
  this.errorMessage = '';

  this.categoryService.getCategories().subscribe({
    next: (data) => {
      console.log('Categories received:', data);

      this.categories = data;
      this.loading = false;
      this.cdr.detectChanges();
      console.log('Loading state:', this.loading);
    },
    error: (error) => {
      console.error('Category API error:', error);

      this.errorMessage =
        error.error?.message || 'Unable to load categories.';

      this.loading = false;
    }
  });
}

  saveCategory(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const request: CategoryRequest = {
      categoryName: this.categoryName.trim(),
      description: this.description.trim() || null
    };

    if (!request.categoryName) {
      this.errorMessage = 'Category name is required.';
      return;
    }

    if (this.editingId === null) {
      this.categoryService.createCategory(request).subscribe({
        next: () => {
          this.successMessage = 'Category added successfully.';
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => this.showError(error)
      });
    } else {
      const updateRequest: UpdateCategoryRequest = {
        ...request,
        isActive: this.isActive
      };

      this.categoryService
        .updateCategory(this.editingId, updateRequest)
        .subscribe({
          next: () => {
            this.successMessage = 'Category updated successfully.';
            this.resetForm();
            this.loadCategories();
          },
          error: (error) => this.showError(error)
        });
    }
  }

  editCategory(category: Category): void {
    this.editingId = category.categoryId;
    this.categoryName = category.categoryName;
    this.description = category.description ?? '';
    this.isActive = category.isActive;
    this.errorMessage = '';
    this.successMessage = '';
  }

  deleteCategory(id: number): void {
    if (!confirm('Are you sure you want to delete this category?')) {
      return;
    }

    this.categoryService.deleteCategory(id).subscribe({
      next: () => {
        this.successMessage = 'Category deleted successfully.';
        this.loadCategories();
      },
      error: (error) => this.showError(error)
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.categoryName = '';
    this.description = '';
    this.isActive = true;
  }

  private showError(error: any): void {
    this.errorMessage =
      error.error?.message ||
      error.error?.title ||
      'Something went wrong. Please try again.';
  }
}