import { inject, Service, signal } from '@angular/core';
import { Product } from '../../shared/models/products';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Pagination } from '../../shared/models/pagination';

@Service()
export class ShopServices {
  baseUrl = 'http://127.0.0.1:5000/api/';
  productList = signal<Product[]>([]);
  private http: HttpClient = inject(HttpClient);
  types = signal<Array<string> >([]);
  brands = signal<Array<string> >([]);

  constructor () {
  }

  getProduct(brands?: string[], types?: string[]) {
    let params = new HttpParams();

    if (brands?.length) {
      params = params.append('brands', brands.join(','));
    }

    if (types?.length) {
      params = params.append('types', types.join(','));
    }

    params = params.append('pageSize', 20);

    this.http.get<Pagination<Product>>(this.baseUrl + 'products', {params}).subscribe({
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
        this.brands.set(response);
        console.log("brands", this.brands);
      },
      error: err => console.log(err)
    });
  }

  getTypes() {
    if (this.types.length > 0) return;
    this.http.get<string[]>(this.baseUrl + 'products/types').subscribe({
      next: response => {
        this.types.set(response);
        console.log("types", this.types);
      },
      error: err => console.log(err)
    });
  }
}
