import { inject, Service, signal } from '@angular/core';
import { Product } from '../../shared/models/products';
import { HttpClient } from '@angular/common/http';
import { Pagination } from '../../shared/models/pagination';

@Service()
export class ShopServices {
  baseUrl = 'http://127.0.0.1:5000/api/';
  productList = signal<Product[]>([]);
  private http: HttpClient = inject(HttpClient);

  constructor () {
    this.fetchProduct();
  }

  fetchProduct() {
    this.http.get<Pagination<Product>>(this.baseUrl + 'products').subscribe({
      next: (response: Pagination<Product>) => {
        console.log(response);
        this.productList.set(response.data)
      },
      error: err => console.log(err)
    })
  }
}
