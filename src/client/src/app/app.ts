import { Component, OnInit, signal } from '@angular/core';
import { Header } from './layout/header/header';
import { HttpClient } from '@angular/common/http';
import { Pagination } from './shared/models/pagination';
import { Product } from './shared/models/products';
import { ShopServices } from './core/services/shop.services';
import { Shop } from './features/shop/shop';

@Component({
  imports: [Header, Shop],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {

}
