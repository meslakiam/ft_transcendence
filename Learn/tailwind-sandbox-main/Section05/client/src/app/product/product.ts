import { Component, input } from '@angular/core';
import { BackButton } from '../back-button/back-button';
import { ProductDetails } from '../product-details/product-details';

@Component({
  imports: [BackButton, ProductDetails],
  selector: 'app-product',
  styleUrl: './product.css',
  templateUrl: './product.html',
})
export class Product {


}
