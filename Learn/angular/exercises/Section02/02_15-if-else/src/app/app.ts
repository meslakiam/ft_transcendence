import { Component } from '@angular/core';

import { COURIER, Courier, ORDER, OrderStatus } from './order-data';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  order = ORDER;
  status: OrderStatus = 'placed';
  courier?: Courier;

  onNextStep() {
    if (this.status === 'placed') {
      this.status = 'baking';
    } else if (this.status === 'baking') {
      this.status = 'on-the-way';
      this.courier = COURIER;
    } else if (this.status === 'on-the-way') {
      this.status = 'delivered';
    }
  }

  onCancel() {
    this.status = 'cancelled';
  }
}
