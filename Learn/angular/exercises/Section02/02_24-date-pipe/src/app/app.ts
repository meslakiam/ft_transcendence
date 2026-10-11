import { Component } from '@angular/core';

import { CONCERTS, NEXT_SALE } from './concerts-data';

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  concerts = CONCERTS;
  nextSale = NEXT_SALE;
}
