
import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CategoryService } from '../../services/category';
import { Category } from '../../models/category';

@Component({
  selector: 'app-home',
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  private categoryService = inject(CategoryService);

  storeName = 'E-Commerce Store';
  productCount = 25;
  hasProducts = true;
  message = 'Welcome! Explore our products.';
  customerName = '';

  categories: Category[] = [];
  categoriesLoading = true;
  categoryError = '';

  ngOnInit(): void {
    console.log('Home component initialized');

    this.categoryService.getCategories().subscribe({
      next: (data) => {
        this.categories = data;
        this.categoriesLoading = false;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
        this.categoryError = 'Unable to load categories. Please try again later.';
        this.categoriesLoading = false;
      }
    });
  }

  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }

  exploreProducts(): void {
    this.message = `You are exploring ${this.productCount} products!`;
  }
}
