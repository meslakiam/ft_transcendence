'use strict';
// Exercise 11.14 — Chaining Methods: Orders pipeline
// Read exercise.md first. Open index.html, then the console (F12).

const orders = [
  { id: 101, amountMAD: 450, status: 'paid', city: 'Rabat' },
  { id: 102, amountMAD: 1200, status: 'refunded', city: 'Fès' },
  { id: 103, amountMAD: 90, status: 'paid', city: 'Rabat' },
  { id: 104, amountMAD: 3000, status: 'paid', city: 'Tangier' },
  { id: 105, amountMAD: 60, status: 'pending', city: 'Rabat' },
  { id: 106, amountMAD: 780, status: 'paid', city: 'Fès' },
];
const MAD_TO_EUR = 0.092;

// TODO Task 1 — filter → map → reduce

// TODO Task 2 — debug a chain

// TODO Task 3 — a chain that ends with join

// TODO Task 4 — sort inside a chain: safe or not?

// TODO Task 5 — reduce must be last
