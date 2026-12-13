
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CategoryService } from '../../services/category';
import { Category } from '../../models/category';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  private categoryService = inject(CategoryService);
  private cdr = inject(ChangeDetectorRef);

  storeName = 'E-Commerce Store';
  productCount = 25;
  hasProducts = true;
  message = 'Welcome! Explore our products.';
  customerName = '';

  categories: Category[] = [];
  categoriesLoading = true;
  categoryError = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  private loadCategories(): void {
    this.categoriesLoading = true;
    this.categoryError = '';

    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.categoriesLoading = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.categoryError =
          'Unable to load categories. Please try again later.';
        this.categoriesLoading = false;
        this.cdr.markForCheck();
      },
    });
  }

  exploreProducts(): void {
    this.message = `You are exploring ${this.productCount} products!`;
  }
}
