
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  BehaviorSubject,
  Observable,
  map,
  tap
} from 'rxjs';

import {
  Cart,
  AddCartItemRequest,
  UpdateCartItemRequest
} from '../models/cart';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5248/api/cart';

  // Holds the latest cart state.
  private cartSubject = new BehaviorSubject<Cart | null>(null);

  // Components can subscribe to the cart state.
  readonly cart$ = this.cartSubject.asObservable();

  // Observable containing the total number of items.
  readonly cartItemCount$ = this.cart$.pipe(
    map(cart => cart?.totalItems ?? 0)
  );

  getCart(): Observable<Cart> {
    return this.http.get<Cart>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  addItem(request: AddCartItemRequest): Observable<Cart> {
    return this.http.post<Cart>(
      `${this.apiUrl}/items`,
      request
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  updateItem(
    cartItemId: number,
    request: UpdateCartItemRequest
  ): Observable<Cart> {
    return this.http.put<Cart>(
      `${this.apiUrl}/items/${cartItemId}`,
      request
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  removeItem(cartItemId: number): Observable<Cart> {
    return this.http.delete<Cart>(
      `${this.apiUrl}/items/${cartItemId}`
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }
}
