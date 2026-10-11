import { type Book } from '../books/book.model';

// TODO Task 2: make this class injectable

export class CartService {
  private books: Book[] = [];

  addBook(book: Book) {
    const alreadyInCart = this.books.some((item) => item.id === book.id);
    if (!alreadyInCart) {
      this.books.push(book);
    }
    console.log(`Cart now has ${this.books.length} book(s)`);
  }

  getBooks() {
    return this.books;
  }

  getCount() {
    return this.books.length;
  }

  getTotal() {
    return this.books.reduce((sum, book) => sum + book.price, 0);
  }

  clear() {
    this.books = [];
  }
}
