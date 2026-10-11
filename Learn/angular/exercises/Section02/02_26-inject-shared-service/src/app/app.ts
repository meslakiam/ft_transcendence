import { Component } from '@angular/core';

import { BookList } from './books/book-list/book-list';

@Component({
  imports: [BookList],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  // TODO Tasks 1 to 4
}
