import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CartService } from '../../services/cart';
import { Cart as CartModel, CartItem } from '../../models/cart';
import { DecimalPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [FormsModule, DecimalPipe, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {
  private cartService = inject(CartService);
  private cdr = inject(ChangeDetectorRef);

  cart: CartModel | null = null;
  loading = false;
  errorMessage = '';
  successMessage = '';
  updatingItemId: number | null = null;

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.loading = true;
    this.errorMessage = '';

    this.cartService.getCart().subscribe({
      next: response => {
        this.cart = response;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to load your cart.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  updateQuantity(item: CartItem): void {
    if (!Number.isInteger(item.quantity) || item.quantity < 1) {
      this.errorMessage = 'Quantity must be at least 1.';
      this.loadCart();
      return;
    }

    if (item.quantity > item.availableStock) {
      this.errorMessage =
        `Only ${item.availableStock} units are available for ${item.productName}.`;
      this.loadCart();
      return;
    }

    this.updatingItemId = item.cartItemId;
    this.errorMessage = '';
    this.successMessage = '';

    this.cartService.updateItem(item.cartItemId, {
      quantity: item.quantity
    }).subscribe({
      next: response => {
        this.cart = response;
        this.successMessage = 'Cart quantity updated.';
        this.updatingItemId = null;
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to update cart quantity.';
        this.updatingItemId = null;
        this.loadCart();
        this.cdr.detectChanges();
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
      next: response => {
        this.cart = response;
        this.successMessage = 'Item removed from your cart.';
        this.cdr.detectChanges();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to remove the item.';
        this.cdr.detectChanges();
      }
    });
  }
}
