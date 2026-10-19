import { Component } from '@angular/core';
import { ShopServices } from '../../core/services/shop.services';
import { MatCardModule } from '@angular/material/card';
import { ProductItem } from './product/product-item';
import { FilterDialog } from './filter-dialog/filter-dialog';

@Component({
  imports: [MatCardModule, ProductItem, FilterDialog],
  selector: 'app-shop',
  styleUrl: './shop.css',
  templateUrl: './shop.html',
})
export class Shop {
  constructor(private shopService: ShopServices) {
    shopService.getProduct();
    shopService.getBrand();
    shopService.getTypes();
  }
}
