import { Component, inject } from '@angular/core';
import { ShopServices } from '../../core/services/shop.services';
import { MatCardModule } from '@angular/material/card';
import { ProductItem } from './product/product-item';
import { FilterDialog } from './filter-dialog/filter-dialog';
import { MatDialog } from '@angular/material/dialog';
import { MatAnchor } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { MatMenu, MatMenuTrigger } from '@angular/material/menu';
import { MatListOption, MatSelectionList, MatSelectionListChange } from '@angular/material/list';

@Component({
  imports: [
    ProductItem,
    MatIcon,
    MatAnchor,
    MatMenuTrigger,
    MatMenu,
    MatSelectionList,
    MatListOption
  ],
  selector: 'app-shop',
  styleUrl: './shop.css',
  templateUrl: './shop.html',
})
export class Shop {
  private dialogService = inject(MatDialog);
  private selectedBrands: string[] = [];
  private selectedTypes: string[] = [];
  selectedSort = 'name';
  sortOptions = [
    { name: 'Alphabetical', value: 'name' },
    { name: 'Price: Low-High', value: 'priceAsc' },
    { name: 'Price: High-Low', value: 'priceDesc' },
  ];

  constructor(private shopService: ShopServices) {
    shopService.getProducts();
    shopService.getBrand();
    shopService.getTypes();
  }

  onSortChange(event: MatSelectionListChange) {
    const selectedOption = event.options[0];
    if (selectedOption) {
      this.selectedSort = selectedOption.value;
      this.shopService.getProducts(this.selectedBrands, this.selectedTypes, this.selectedSort);
    }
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
          this.shopService.getProducts(this.selectedBrands, this.selectedTypes);
        }
      }
    })
  }
}
