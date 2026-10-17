import { Component, OnInit, signal } from '@angular/core';
import { Header } from './layout/header/header';
import { HttpClient } from '@angular/common/http';
import { Pagination } from './shared/models/pagination';
import { Product } from './shared/models/products';

@Component({
  imports: [Header],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  baseUrl = 'http://127.0.0.1:5000/api/';
  productList = signal<Product[]>([]);

  constructor(private http: HttpClient) {
    this.http.get<Pagination<Product>>(this.baseUrl + 'products').subscribe({
      next: (response: Pagination<Product>) => {
        console.log(response); 
        this.productList.set(response.data)
      },
      error: err => console.log(err),
      complete: () => console.log("complete")
    })
  }
}
