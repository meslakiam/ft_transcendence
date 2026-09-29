'use strict';
// Exercise 11.10 — filter: Catalog filters
// Read exercise.md first. Open index.html, then the console (F12).

const products = [
  { name: 'Argan oil', price: 120, category: 'beauty', inStock: true, rating: 4.8 },
  { name: 'Mint tea', price: 35, category: 'food', inStock: true, rating: 4.5 },
  { name: 'Leather bag', price: 650, category: 'fashion', inStock: false, rating: 4.2 },
  { name: 'Saffron', price: 90, category: 'food', inStock: false, rating: 4.9 },
  { name: 'Tajine pot', price: 250, category: 'home', inStock: true, rating: 4.1 },
  { name: 'Rose water', price: 45, category: 'beauty', inStock: true, rating: 3.9 },
];

// Returns the product names of a list, joined (for the logs)
const names = list => list.map(p => p.name).join(', ');

// TODO Task 1 — filter numbers

// TODO Task 2 — filter objects

// TODO Task 3 — reusable test callbacks

// TODO Task 4 — several conditions

// TODO Task 5 — a search

// TODO Task 6 — no result
