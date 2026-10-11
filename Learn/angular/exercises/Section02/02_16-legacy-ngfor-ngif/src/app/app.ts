import { Component } from '@angular/core';

// This component was written for an old Angular version.

@Component({
  imports: [],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  items = [
    { id: 'i1', name: 'Tomatoes', quantity: 6 },
    { id: 'i2', name: 'Olive oil', quantity: 1 },
    { id: 'i3', name: 'Bread', quantity: 2 },
    { id: 'i4', name: 'Mint', quantity: 1 },
  ];

  onClear() {
    this.items = [];
  }
}
