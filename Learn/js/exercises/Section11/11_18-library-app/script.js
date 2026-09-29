'use strict';
// Exercise 11.18 — Bankist step (login, transfer, loan, close): City Library
// Read exercise.md first. Open index.html, then the console (F12).

const members = [
  { name: 'Nadia Berrada', card: 'C101', pin: 1111, books: ['Sapiens', 'Dune'], history: [-2, 3, 0], premium: false },
  { name: 'Omar Tazi', card: 'C102', pin: 2222, books: ['Clean Code'], history: [1, 4], premium: false },
];
// history: days early (negative) or late (positive) for each book returned in the past

const library = { stock: ['The Hobbit', 'Atomic Habits', 'Deep Work', 'The Alchemist'] };
const MAX_BOOKS = 3;

// Elements
const labelWelcome = document.querySelector('.welcome');
const labelBadge = document.querySelector('.badge');
const labelMessage = document.querySelector('.message');
const containerApp = document.querySelector('.app');
const listBooks = document.querySelector('.books');
const listStock = document.querySelector('.stock');
const btnLogin = document.querySelector('.btn-login');
const btnSort = document.querySelector('.btn-sort');
const btnBorrow = document.querySelector('.btn-borrow');
const btnPremium = document.querySelector('.btn-premium');
const btnClose = document.querySelector('.btn-close');
const inputLoginCard = document.querySelector('#login-card');
const inputLoginPin = document.querySelector('#login-pin');
const inputBorrowTitle = document.querySelector('#borrow-title');
const inputCloseCard = document.querySelector('#close-card');
const inputClosePin = document.querySelector('#close-pin');

// TODO Task 1 — displayList and updateUI

// TODO Task 2 — login

// TODO Task 3 — borrow (the "transfer")

// TODO Task 4 — premium card (the "loan")

// TODO Task 5 — close the account

// TODO Task 6 — sort
