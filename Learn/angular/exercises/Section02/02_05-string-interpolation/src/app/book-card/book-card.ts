import { Component } from '@angular/core';
import  * as data  from '../book-data';

@Component({
  imports: [],
  selector: 'app-book-card',
  styleUrl: './book-card.css',
  templateUrl: './book-card.html',
})
export class BookCard {
  book = data.BOOK_OF_THE_DAY;
  protected libraryName = 'Riverside Library';
  currentYear = 2026;
}
