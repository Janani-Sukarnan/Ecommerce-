
import { Component, OnInit, inject } from '@angular/core';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { CartService } from '../../services/cart';
import { CartItem } from '../../models/cart';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [AsyncPipe, FormsModule, DecimalPipe, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {
  private cartService = inject(CartService);

  // Observable shared by CartService.
  readonly cart$ = this.cartService.cart$;

  loading = false;
  errorMessage = '';
  successMessage = '';
  updatingItemId: number | null = null;

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(clearError = true): void {
    this.loading = true;

    if (clearError) {
      this.errorMessage = '';
    }

    this.cartService.getCart().subscribe({
      next: () => {
        this.loading = false;
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load your cart.';
        this.loading = false;
      }
    });
  }

  updateQuantity(item: CartItem): void {
    if (!Number.isInteger(item.quantity) || item.quantity < 1) {
      this.errorMessage = 'Quantity must be at least 1.';
      this.loadCart(false);
      return;
    }

    if (item.quantity > item.availableStock) {
      this.errorMessage =
        `Only ${item.availableStock} units are available for ${item.productName}.`;
      this.loadCart(false);
      return;
    }

    this.updatingItemId = item.cartItemId;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateItem(item.cartItemId, {
      quantity: item.quantity
    }).subscribe({
      next: () => {
        this.successMessage = 'Cart quantity updated.';
        this.updatingItemId = null;
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to update cart quantity.';
        this.updatingItemId = null;
        this.loadCart(false);
      }
    });
  }

  removeItem(item: CartItem): void {
    if (!confirm(`Remove ${item.productName} from your cart?`)) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.removeItem(item.cartItemId).subscribe({
      next: () => {
        this.successMessage = 'Item removed from your cart.';
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to remove the item.';
      }
    });
  }
}
