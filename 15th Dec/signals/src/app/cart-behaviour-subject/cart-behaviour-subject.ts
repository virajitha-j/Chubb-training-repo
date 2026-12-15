import { Component } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  selector: 'app-cart-behaviour-subject',
  standalone: true,
  imports: [],
  templateUrl: './cart-behaviour-subject.html',
  styleUrl: './cart-behaviour-subject.css'
})
export class CartBehaviourSubject {

  cart = new BehaviorSubject<number>(0);

  cartCount = 0;

  subscriber1Value: number | null = null;
  subscriber2Value: number | null = null;

  subscriber1Active = false;
  subscriber2Active = false;

  sub1: Subscription | null = null;
  sub2: Subscription | null = null;


  addProduct() {
    this.cartCount++;
    this.cart.next(this.cartCount);
  }


  removeProduct() {
    if (this.cartCount > 0) {
      this.cartCount--;
      this.cart.next(this.cartCount);
    }
  }


  subscribe1() {
    if (!this.subscriber1Active) {
      this.sub1 = this.cart.subscribe(value => {
        this.subscriber1Value = value;
        console.log('Subscriber 1:', value);
      });

      this.subscriber1Active = true;
    }
  }


  subscribe2() {
    if (!this.subscriber2Active) {
      this.sub2 = this.cart.subscribe(value => {
        this.subscriber2Value = value;
        console.log('Subscriber 2:', value);
      });

      this.subscriber2Active = true;
    }
  }


  unsubscribe1() {
    this.sub1?.unsubscribe();
    this.subscriber1Active = false;
  }


  unsubscribe2() {
    this.sub2?.unsubscribe();
    this.subscriber2Active = false;
  }


  resetDemo() {
    this.unsubscribe1();
    this.unsubscribe2();

    this.cartCount = 0;
    this.cart.next(0);

    this.subscriber1Value = null;
    this.subscriber2Value = null;
  }
}