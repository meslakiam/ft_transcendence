import { inject, Service, signal } from '@angular/core';
import { Product } from '../../shared/models/products';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Pagination } from '../../shared/models/pagination';

@Service()
export class ShopServices {
  baseUrl = 'https://127.0.0.1:8081/api/';
  productList = signal<Product[]>([]);
  private http: HttpClient = inject(HttpClient);
  types = signal<Array<string> >([]);
  brands = signal<Array<string> >([]);

  constructor () {
  }

  getProducts(brands?: string[], types?: string[], selectedSort?: string) {
    let params = new HttpParams();

    if (types?.length) {
      params = params.append("types", types.join(','));
    }

    if (brands?.length) {
      params = params.append('brands', brands.join(','))
    }

    if(selectedSort) {
      params = params.append('sort', selectedSort);
    }

    params = params.append('pageSize', 25);

    this.http.get<Pagination<Product>>(this.baseUrl + 'products', {params}).subscribe({
       next: (response) => {
        this.productList.set(response.data);
       },
       error: err => console.log(err.message)
    });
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
