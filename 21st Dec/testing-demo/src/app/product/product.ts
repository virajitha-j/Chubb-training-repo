
import { Component, inject } from '@angular/core';
import { Discount } from '../discount';

@Component({
  selector: 'app-product',
  imports: [],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product {

  discountService = inject(Discount);

  productPrice: number = 2000;
  finalPrice: number = 0;

  calculateFinalPrice() {

    let discount = this.discountService.getDiscountPercentage();

    this.finalPrice = this.productPrice - (this.productPrice * discount / 100);

  }

}
