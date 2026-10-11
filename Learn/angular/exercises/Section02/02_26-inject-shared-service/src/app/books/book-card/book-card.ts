import { Component, Input } from '@angular/core';

import { type Book } from '../book.model';

@Component({
  imports: [],
  selector: 'app-book-card',
  styleUrl: './book-card.css',
  templateUrl: './book-card.html',
})
export class BookCard {
  @Input({ required: true }) book!: Book;

  // TODO Tasks 1 and 2

  onAddToCart() {}
}
