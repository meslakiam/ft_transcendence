import { Component } from '@angular/core';

import { ORDER } from '../order-data';

@Component({
  imports: [],
  selector: 'app-order-summary',
  styleUrl: './order-summary.css',
  templateUrl: './order-summary.html',
})
export class OrderSummary {
  order = ORDER;

  // TODO Tasks 1 to 4: the getters
}
