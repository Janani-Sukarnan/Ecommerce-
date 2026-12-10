
import { Component, inject, OnInit } from '@angular/core';
import { AsyncPipe, DecimalPipe } from '@angular/common';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators
} from '@angular/forms';

import { CartService } from '../../services/cart';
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

  cart$ = this.cartService.cart$;
  cartError = '';

  checkoutForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100), validPersonName]],
    phoneNumber: ['', [
      Validators.required,
      Validators.pattern(/^[0-9]{10}$/)
    ]],
    addressLine1: ['', [Validators.required, Validators.maxLength(200)]],
    addressLine2: [''],
    city: ['', [Validators.required, Validators.maxLength(100)]],
    state: ['', [Validators.required, Validators.maxLength(100)]],
    postalCode: ['', [
      Validators.required,
      Validators.pattern(/^[0-9]{6}$/)
    ]],
    country: ['India', Validators.required]
  });

  ngOnInit(): void {
    this.cartService.getCart().subscribe({
      error: () => {
        this.cartError = 'Unable to load your cart. Please try again.';
      }
    });
  }

  submitAddress(): void {
    this.checkoutForm.markAllAsTouched();

    if (this.checkoutForm.invalid) {
      return;
    }

    console.log('Delivery address:', this.checkoutForm.value);
    alert('Delivery address form is valid!');
  }
}
