import { Component, inject } from '@angular/core';
import { MatDivider } from '@angular/material/divider';
import { MatListOption, MatSelectionList } from '@angular/material/list';
import { ShopServices } from '../../../core/services/shop.services';
import { MatAnchor } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [MatDivider, MatSelectionList, MatListOption, MatAnchor, FormsModule],
  selector: 'app-filter-dialog',
  styleUrl: './filter-dialog.css',
  templateUrl: './filter-dialog.html',
})
export class FilterDialog {
  constructor(private shopService: ShopServices) {
  }

  private dialogRef = inject(MatDialogRef<FilterDialog>);
  data = inject(MAT_DIALOG_DATA);

  selectedBrands: string[] = this.data.selectedBrands;
  selectedTypes: string[] = this.data.selectedTypes;

  applyFilter() {
    this.dialogRef.close({
      selectedBrands: this.selectedBrands,
      selectedTypes: this.selectedTypes
    });
  }
}
