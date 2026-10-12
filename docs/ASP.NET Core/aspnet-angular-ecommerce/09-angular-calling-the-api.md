# 09 - Angular Calling the API

Angular communicates with the backend through HTTP requests.

This is how the frontend asks for product data, sends a cart update, or submits an order.

## Angular services

A common pattern is to create a service in Angular.

Example service names:

- ProductService
- AuthService
- OrderService
- CartService

These services contain methods like:

- getProducts()
- getProductById(id)
- login(email, password)
- placeOrder(order)

## Example product service

```ts
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ProductService {
  constructor(private http: HttpClient) {}

  getProducts() {
    return this.http.get('/api/products');
  }
}
```

This is a simple example:

- Angular imports HttpClient
- It calls the backend route /api/products
- The backend returns JSON data
- Angular receives that data and renders it in the UI

## Observables

Angular commonly uses RxJS Observables for async data.

This means a request may take time, and Angular waits until the result arrives.

Example:

```ts
this.productService.getProducts().subscribe(products => {
  this.products = products;
});
```

## Why this matters

When the user opens the home page, Angular does not already know every product in memory.

It asks the backend, waits for the response, and then renders the products.

## Example in e-commerce

When a user adds a product to the cart:

1. Angular captures the click
2. CartService sends POST /api/cart
3. Backend validates item and quantity
4. Response confirms success
5. Angular updates the cart badge or summary

## Summary

Angular does not directly access the database.

It uses services to call the ASP.NET API, which then reads or writes the real data.

## Next concept

Next, we explain the full end-to-end request flow from user click to database update.
