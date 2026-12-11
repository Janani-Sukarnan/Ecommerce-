
import { Component, inject, OnInit } from '@angular/core';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormControl,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';

import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';
import { CheckoutRequest } from '../../models/order';

function validPersonName(control: AbstractControl): ValidationErrors | null {
  const value = String(control.value ?? '');

  if (!value.trim()) {
    return { blankName: true };
  }

  return /^[\p{L}\s'-]+$/u.test(value)
    ? null
    : { invalidName: true };
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [ReactiveFormsModule, AsyncPipe, DecimalPipe],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {
  private fb = inject(FormBuilder);
  private cartService = inject(CartService);
  private orderService = inject(OrderService);
  private router = inject(Router);

  cart$ = this.cartService.cart$;

  cartError = '';
  checkoutError = '';
  isSubmitting = false;

  checkoutForm = this.fb.group({
    fullName: ['', [
      Validators.required,
      Validators.maxLength(100),
      validPersonName
    ]],

    phoneNumber: ['', [
      Validators.required,
      Validators.pattern(/^[0-9]{10}$/)
    ]],

    addressLine1: ['', [
      Validators.required,
      Validators.maxLength(200)
    ]],

    addressLine2: new FormControl('', {
      nonNullable: true
    }),

    additionalAddressLines: this.fb.array<FormControl<string>>([]),

    city: ['', [
      Validators.required,
      Validators.maxLength(100)
    ]],

    state: ['', [
      Validators.required,
      Validators.maxLength(100)
    ]],

    postalCode: ['', [
      Validators.required,
      Validators.pattern(/^[0-9]{6}$/)
    ]],

    country: ['India', Validators.required]
  });

  get additionalAddressLines(): FormArray<FormControl<string>> {
    return this.checkoutForm.controls.additionalAddressLines;
  }

  addAddressLine(): void {
    this.additionalAddressLines.push(
      new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(200)]
      })
    );
  }

  removeAddressLine(index: number): void {
    if (index >= 0 && index < this.additionalAddressLines.length) {
      this.additionalAddressLines.removeAt(index);
    }
  }

  ngOnInit(): void {
    this.cartService.getCart().subscribe({
      error: () => {
        this.cartError = 'Unable to load your cart. Please try again.';
      }
    });
  }

  submitAddress(): void {
    this.checkoutForm.markAllAsTouched();
    this.checkoutError = '';

    if (this.checkoutForm.invalid || this.isSubmitting) {
      return;
    }

    const formValue = this.checkoutForm.getRawValue();

    const addressLine2Parts: string[] = [
      formValue.addressLine2,
      ...formValue.additionalAddressLines
    ]
      .map(line => line.trim())
      .filter(line => line.length > 0);

    const request: CheckoutRequest = {
      addressLine1: formValue.addressLine1!.trim(),
      addressLine2: addressLine2Parts.join(', ') || undefined,
      city: formValue.city!.trim(),
      state: formValue.state!.trim(),
      postalCode: formValue.postalCode!.trim(),
      country: formValue.country!.trim(),
      paymentMethod: 'Card'
    };

    this.isSubmitting = true;

    this.orderService.checkout(request).subscribe({
      next: (response) => {
        this.isSubmitting = false;

        // Refresh the cart after successful checkout.
        this.cartService.getCart().subscribe({
          error: () => {
            // The order has already been created.
            // Cart refresh failure should not undo the order.
          }
        });

        // Navigate using the actual order ID returned by the API.
        this.router.navigate(['/order-confirmation'], {
          queryParams: {
            orderId: response.orderId
          }
        });
      },

      error: (error: HttpErrorResponse) => {
        this.isSubmitting = false;

        this.checkoutError =
          error.error?.message ||
          error.error?.title ||
          'Unable to place your order. Please try again.';
      }
    });
  }
}
