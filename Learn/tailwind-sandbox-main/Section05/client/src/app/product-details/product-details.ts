import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-product-details',
  styleUrl: './product-details.css',
  templateUrl: './product-details.html',
})
export class ProductDetails {
  imgUrl = input.required<string>();
  badgeText = input.required<string>();
  title = input.required<string>();
  oldPrice = input.required<number>();
  price = input.required<number>();
  note = input.required<string>();
  stock = input.required<number>();
  currency = input.required<string>();
}
