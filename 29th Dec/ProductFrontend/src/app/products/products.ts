import { Component, OnInit, signal } from '@angular/core';
import { Product } from '..//models/product';
import { ProductService } from '../product';
import { RouterLink } from '@angular/router';


@Component({
  selector: 'app-products',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  products = signal<Product[]>([]);
  errorMessage = signal('');

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.errorMessage.set('');

    this.productService.getProducts().subscribe({
      next: data => {
        this.products.set(data);
        console.log('Products:', data);
      },
      error: error => {
        console.error('Error fetching products:', error);

        if (error.status === 0) {
          this.errorMessage.set('Unable to connect to the server. Please try again later.');
        } else {
          this.errorMessage.set('Failed to load products. Please try again.');
        }
      }
    });
  }

  deleteProduct(id: number): void {
    if (confirm('Are you sure you want to delete this product?')) {
      this.productService.deleteProduct(id).subscribe({
        next: () => {
          console.log('Product deleted successfully');
          this.loadProducts();
        },
        error: error => {
          console.error('Error deleting product:', error);
          alert('Unable to delete product. Please try again.');
        }
      });
    }
  }
}
