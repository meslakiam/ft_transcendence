import { inject, Service, signal } from '@angular/core';
import { Product } from '../../shared/models/products';
import { HttpClient } from '@angular/common/http';
import { Pagination } from '../../shared/models/pagination';

@Service()
export class ShopServices {
  baseUrl = 'http://127.0.0.1:5000/api/';
  productList = signal<Product[]>([]);
  private http: HttpClient = inject(HttpClient);
  types: string[] = [];
  brands: string[] = [];

  constructor () {
  }

  getProduct() {
    this.http.get<Pagination<Product>>(this.baseUrl + 'products?pageSize=20').subscribe({
      next: (response: Pagination<Product>) => {
        console.log("productList", response);
        this.productList.set(response.data)
      },
      error: err => console.log(err)
    })
  }

  getBrand() {
    if (this.brands.length > 0) return;
    this.http.get<string[]>(this.baseUrl + 'products/brands').subscribe({
      next: response => {
        this.brands = response;
        console.log("brands", this.brands);
      },
      error: err => console.log(err)
    });
  }

  getTypes() {
    if (this.types.length > 0) return;
    this.http.get<string[]>(this.baseUrl + 'products/types').subscribe({
      next: response => {
        this.types = response;
        console.log("types", this.types);
      },
      error: err => console.log(err)
    });
  }
}
