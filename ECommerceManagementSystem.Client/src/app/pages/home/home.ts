
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-home',
  imports: [FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit, OnDestroy {

  // Data used by the HTML template
  storeName = 'E-Commerce Store';
  productCount = 25;
  hasProducts = true;
  message = 'Welcome! Explore our products.';
  customerName = '';

  // Lifecycle hook: runs when component initializes
  ngOnInit(): void {
    console.log('Home component initialized');
  }

  // Lifecycle hook: runs before component is destroyed
  ngOnDestroy(): void {
    console.log('Home component destroyed');
  }

  // Method called when the button is clicked
  exploreProducts(): void {
    this.message = `You are exploring ${this.productCount} products!`;
  }
}
