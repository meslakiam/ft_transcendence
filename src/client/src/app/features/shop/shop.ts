import { Component, inject } from '@angular/core';
import { ShopServices } from '../../core/services/shop.services';
import { MatCardModule } from '@angular/material/card';
import { ProductItem } from './product/product-item';
import { FilterDialog } from './filter-dialog/filter-dialog';
import { MatDialog } from '@angular/material/dialog';
import { MatAnchor } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';

@Component({
  imports: [MatCardModule, ProductItem, MatAnchor, MatIcon],
  selector: 'app-shop',
  styleUrl: './shop.css',
  templateUrl: './shop.html',
})
export class Shop {
  private dialogService = inject(MatDialog);
  private selectedBrands: string[] = [];
  private selectedTypes: string[] = [];

  constructor(private shopService: ShopServices) {
    shopService.getProduct();
    shopService.getBrand();
    shopService.getTypes();
  }

  openFiltersDialog() {
    const dialogRef = this.dialogService.open(FilterDialog, {
      minWidth: '500px',
      minHeight: '490px',
      data: {
        selectedBrands: this.selectedBrands,
        selectedTypes: this.selectedTypes
      }
    })
    dialogRef.afterClosed().subscribe({
      next: response => {
        if (response) {
          this.selectedBrands = response.selectedBrands;
          this.selectedTypes = response.selectedTypes;
          this.shopService.getProduct(this.selectedBrands, this.selectedTypes);
        }
      }
    })
  }
}
