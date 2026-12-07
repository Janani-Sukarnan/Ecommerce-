
import { TestBed, ComponentFixture } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi, describe, it, expect, beforeEach, afterEach } from 'vitest';

import { CategoryManagement } from './category-management';
import { CategoryService } from '../../services/category';
import { Category } from '../../models/category';

describe('CategoryManagement', () => {
  let component: CategoryManagement;
  let fixture: ComponentFixture<CategoryManagement>;
  let categoryService: {
    getCategories: ReturnType<typeof vi.fn>;
    createCategory: ReturnType<typeof vi.fn>;
    updateCategory: ReturnType<typeof vi.fn>;
    deleteCategory: ReturnType<typeof vi.fn>;
  };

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
      isActive: true,
      createdAt: '2026-12-07T10:00:00'
    }
  ];

  beforeEach(async () => {
    categoryService = {
      getCategories: vi.fn().mockReturnValue(of(mockCategories)),
      createCategory: vi.fn().mockReturnValue(of(mockCategories[0])),
      updateCategory: vi.fn().mockReturnValue(of(mockCategories[0])),
      deleteCategory: vi.fn().mockReturnValue(of(void 0))
    };

    await TestBed.configureTestingModule({
      imports: [CategoryManagement],
      providers: [
        {
          provide: CategoryService,
          useValue: categoryService
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryManagement);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load categories during initialization', () => {
    expect(categoryService.getCategories).toHaveBeenCalled();
    expect(component.categories.length).toBe(2);
    expect(component.categories[0].categoryName).toBe('Electronics');
  });

  it('should display an error when loading categories fails', () => {
    categoryService.getCategories.mockReturnValue(
      throwError(() => ({ error: { message: 'Unable to load categories' } }))
    );

    component.loadCategories();

    expect(component.errorMessage).toBe('Unable to load categories');
    expect(component.loading).toBe(false);
  });

  it('should add a category successfully', () => {
    component.categoryName = 'Books';
    component.description = 'Books and stationery';

    component.saveCategory();

    expect(categoryService.createCategory).toHaveBeenCalledWith({
      categoryName: 'Books',
      description: 'Books and stationery'
    });

    expect(component.successMessage).toBe('Category added successfully.');
    expect(component.categoryName).toBe('');
    expect(component.editingId).toBeNull();
  });

  it('should reject an empty category name', () => {
    component.categoryName = '   ';

    component.saveCategory();

    expect(categoryService.createCategory).not.toHaveBeenCalled();
    expect(component.errorMessage).toBe('Category name is required.');
  });

  it('should load category details into the form for editing', () => {
    component.editCategory(mockCategories[1]);

    expect(component.editingId).toBe(2);
    expect(component.categoryName).toBe('Clothing');
    expect(component.description).toBe('Clothing products');
    expect(component.isActive).toBe(true);
  });

  it('should update an existing category successfully', () => {
    component.editCategory(mockCategories[1]);
    component.categoryName = 'Fashion';
    component.description = 'Fashion products';

    component.saveCategory();

    expect(categoryService.updateCategory).toHaveBeenCalledWith(2, {
      categoryName: 'Fashion',
      description: 'Fashion products',
      isActive: true
    });

    expect(component.successMessage).toBe('Category updated successfully.');
    expect(component.editingId).toBeNull();
  });

  it('should reset the form', () => {
    component.editingId = 2;
    component.categoryName = 'Fashion';
    component.description = 'Fashion products';
    component.isActive = false;

    component.resetForm();

    expect(component.editingId).toBeNull();
    expect(component.categoryName).toBe('');
    expect(component.description).toBe('');
    expect(component.isActive).toBe(true);
  });

  it('should delete a category after confirmation', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);

    component.deleteCategory(2);

    expect(categoryService.deleteCategory).toHaveBeenCalledWith(2);
    expect(component.successMessage).toBe('Category deleted successfully.');
  });

  it('should not delete a category when confirmation is cancelled', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(false);

    component.deleteCategory(2);

    expect(categoryService.deleteCategory).not.toHaveBeenCalled();
  });

  it('should display an error when category creation fails', () => {
    categoryService.createCategory.mockReturnValue(
      throwError(() => ({ error: { message: 'Category already exists' } }))
    );

    component.categoryName = 'Electronics';
    component.saveCategory();

    expect(component.errorMessage).toBe('Category already exists');
  });
});
