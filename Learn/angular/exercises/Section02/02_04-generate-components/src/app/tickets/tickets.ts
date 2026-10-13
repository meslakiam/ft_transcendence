import { Component } from '@angular/core';
import { PriceList } from './price-list/price-list';

@Component({
  imports: [PriceList],
  selector: 'app-tickets',
  styleUrl: './tickets.css',
  templateUrl: './tickets.html',
})
export class Tickets {}
