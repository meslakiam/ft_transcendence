'use strict';
// Exercise 11.20 — flat and flatMap: Timetable & café orders
// Read exercise.md first. Open index.html, then the console (F12).

// A timetable saved with messy nesting
const schedule = [['Math', 'Physics'], ['English', ['Art', 'Music']], 'Sport', ['Math', 'History']];

const teachers = [
  { name: 'Mme Alaoui', classes: ['Math', 'Physics'] },
  { name: 'M. Tazi', classes: ['English'] },
  { name: 'Mme Bennani', classes: ['Art', 'Music', 'History'] },
];

const orders = [
  { id: 1, items: [{ name: 'Tea', price: 12 }, { name: 'Cake', price: 25 }] },
  { id: 2, items: [{ name: 'Coffee', price: 15 }] },
  { id: 3, items: [{ name: 'Tea', price: 12 }, { name: 'Juice', price: 18 }, { name: 'Cake', price: 25 }] },
];

// TODO Task 1 — flat(), one level

// TODO Task 2 — flat(2)

// TODO Task 3 — unique subjects

// TODO Task 4 — map + flat vs flatMap

// TODO Task 5 — flatMap on orders
