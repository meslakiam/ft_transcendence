import { Component } from '@angular/core';

import { OrderSummary } from './order-summary/order-summary';

@Component({
  imports: [OrderSummary],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
