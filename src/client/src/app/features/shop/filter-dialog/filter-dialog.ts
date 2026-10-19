import { Component } from '@angular/core';
import { MatDivider } from '@angular/material/divider';
import { MatListOption, MatSelectionList } from '@angular/material/list';
import { ShopServices } from '../../../core/services/shop.services';

@Component({
  imports: [MatDivider, MatSelectionList, MatListOption],
  selector: 'app-filter-dialog',
  styleUrl: './filter-dialog.css',
  templateUrl: './filter-dialog.html',
})
export class FilterDialog {
  constructor(private shopService: ShopServices) {

  }
}
