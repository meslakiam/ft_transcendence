'use strict';
// Exercise 09.07 — Logical Assignment Operators: Clean up shop records
// Read exercise.md first. Open index.html, then the console (F12).

// Returns 3 fresh shop records, as they arrived from 3 different sources
const makeShops = () => [
  { name: 'Dar Salam', rating: 0, owner: 'Youssef Amrani' },
  { name: 'Café Luna', rating: null, owner: 'Salma Idrissi', tags: ['coffee'] },
  { name: 'Riad Tea' },
];

// One line per shop (the tags are joined, or 'none')
const describe = shop =>
  `${shop.name} · rating ${shop.rating} · owner ${shop.owner} · tags ${shop.tags ? shop.tags.join(', ') : 'none'}`;

let shops = makeShops();

// TODO Task 1 — ||=

// TODO Task 2 — ??=

// TODO Task 3 — &&=

// TODO Task 4 — ??= before using an array

// TODO Task 5 — the long forms (comments)
