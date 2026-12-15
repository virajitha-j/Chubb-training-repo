
import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { products } from '../products/products';

@Component({
  selector: 'app-product-details',
  imports: [],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css',
})
export class ProductDetails {

  activatedRoute = inject(ActivatedRoute);

  productId = Number(this.activatedRoute.snapshot.paramMap.get('id'));

  product = products.find(p => p.id === this.productId);

}
