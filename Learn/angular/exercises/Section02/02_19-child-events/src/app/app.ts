import { Component } from '@angular/core';

import { CartItem } from './cart-item/cart-item';
import { CART } from './cart-data';

@Component({
  imports: [CartItem],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  items = CART;

  // TODO Tasks 3 and 4
}
