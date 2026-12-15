import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private cart = new BehaviorSubject<number>(0);

  cartCount$ = this.cart.asObservable();

  addProduct() {
    let count = this.cart.getValue();
    this.cart.next(count + 1);
  }

  removeProduct() {
    let count = this.cart.getValue();

    if (count > 0) {
      this.cart.next(count - 1);
    }
  }
}