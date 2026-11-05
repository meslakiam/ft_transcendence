// Component = decorator for UI classes, Service = decorator for DI classes, signal = reactive value
import { Component, Service, signal } from '@angular/core';
// MatPaginator = the paginator component, MatPaginatorIntl = the class that holds its texts/labels, PageEvent = what (page) sends
import { MatPaginator, MatPaginatorIntl, PageEvent } from '@angular/material/paginator';




@Component({
  // standalone components import what their template uses: here <mat-paginator>
  imports: [MatPaginator],
  // the HTML tag of this component, used in index.html as <app-root>
  selector: 'app-root',
  // styles for this component only (scoped, they don't leak to other components)
  styleUrl: './app.scss',
  // the HTML template of this component
  templateUrl: './app.html',
})
export class App {
  // plain number, just to count how many times onPageChange ran
  counter: number = 0;
  // reactive page size, starts at 5; read it with pageSize(), change it with pageSize.set(x)
  pageSize = signal(5);
  // reactive current page, 0-based (0 = first page)
  pageIndex = signal(0);

  // called by (page) in app.html every time the user changes page or page size
  onPageChange(event: PageEvent) {
    // copy the new page size from the paginator into our signal
    this.pageSize.set(event.pageSize);
    // copy the new page number from the paginator into our signal
    this.pageIndex.set(event.pageIndex);
    // counter++ prints the old value then increments it
    console.log("hello", this.counter++, this.pageSize(), this.pageIndex());
  }
}
