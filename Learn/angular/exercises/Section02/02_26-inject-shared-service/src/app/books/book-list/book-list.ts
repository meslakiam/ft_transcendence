import { Component } from '@angular/core';

import { BookCard } from '../book-card/book-card';
import { BOOKS } from '../books-data';

@Component({
  imports: [BookCard],
  selector: 'app-book-list',
  styleUrl: './book-list.css',
  templateUrl: './book-list.html',
})
export class BookList {
  books = BOOKS;
}
