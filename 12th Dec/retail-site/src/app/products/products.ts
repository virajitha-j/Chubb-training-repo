
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink, ActivatedRoute } from '@angular/router';

export const products = [
  {
    id: 1,
    name: 'Wireless Headphones',
    category: 'Electronics',
    price: 1999,
    reviews: 120,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQiHYz0ka_oqU-1Qyiw7KJQKTCk1PXGfsr0ZM4n5oN72A&s=10',
    description: 'High-quality wireless headphones for everyday use.'
  },
  {
    id: 2,
    name: 'Smart Watch',
    category: 'Electronics',
    price: 2499,
    reviews: 85,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTRz-eREgkeK8kjbhoLIL6E6lj3G3etsYjmsL_RtwGG6A&s=10',
    description: 'A smart watch to track your daily activities.'
  },
  {
    id: 3,
    name: 'Laptop',
    category: 'Electronics',
    price: 60000,
    reviews: 50,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSPHLLLO7ePCdqiHUWHhWDhEy2nRnuQdODrmUvZQqGP7w&s=10',
    description: 'A laptop suitable for work, study and entertainment.'
  },
  {
    id: 4,
    name: 'Office Chair',
    category: 'Furniture',
    price: 4999,
    reviews: 90,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcREmdnLxrzcTOgvIZMEXTqeLBjHl1zgUCmfoUmv928JMw&s=10',
    description: 'A comfortable chair for your workspace.'
  },
  {
    id: 5,
    name: 'Coffee Table',
    category: 'Furniture',
    price: 8500,
    reviews: 93,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTfdLjCJxpi7_d1VHIdlDcfuwM8aUFa62bAc9KFX87Qrw&s=10',
    description: 'A stylish coffee table for your living room.'
  },
  {
    id: 6,
    name: 'Casual Sneakers',
    category: 'Apparel',
    price: 2999,
    reviews: 110,
    image: 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSgm_1TdkZuR586L7j5eMBXtMltc8_D60a2VRk5XOHpSg&s=10',
    description: 'Comfortable casual sneakers for everyday wear.'
  }
];

@Component({
  selector: 'app-products',
  imports: [RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class Products implements OnInit {

  productList = products;
  searchText = '';

  activatedRoute = inject(ActivatedRoute);

  ngOnInit() {
    this.activatedRoute.queryParams.subscribe(params => {
      this.searchText = params['search'] || '';
    });
  }

  get filteredProducts() {
    return this.productList.filter(product =>
      product.name.toLowerCase().includes(this.searchText.toLowerCase()) ||
      product.category.toLowerCase().includes(this.searchText.toLowerCase())
    );
  }
}
