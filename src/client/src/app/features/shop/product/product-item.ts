import { Component, input, signal, Signal } from '@angular/core';
import { MatCard, MatCardContent, MatCardActions } from '@angular/material/card';
import { Product } from '../../../shared/models/products';
import { CurrencyPipe } from '@angular/common';
import { MatIcon } from '@angular/material/icon';
import { MatAnchor } from '@angular/material/button';

@Component({
  imports: [MatCard, MatCardContent, CurrencyPipe, MatCardActions, MatIcon, MatAnchor],
  selector: 'app-product-item',
  styleUrl: './product-item.css',
  templateUrl: './product-item.html',
})
export class ProductItem {
  product = input.required<Product>();
}
