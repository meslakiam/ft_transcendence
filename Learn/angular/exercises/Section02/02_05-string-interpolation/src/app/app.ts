import { Component } from '@angular/core';

import { BookCard } from './book-card/book-card';

@Component({
  imports: [BookCard],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {}
