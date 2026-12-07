
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
@Component({
  selector: 'app-home',
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  // Data used by the HTML template
  storeName = 'E-Commerce Store';
  productCount = 25;
  hasProducts = true;
  message = 'Welcome! Explore our products.';
  customerName = '';
  // Method called when the button is clicked
  exploreProducts(): void {
    this.message = `You are exploring ${this.productCount} products!`;
  }
}
