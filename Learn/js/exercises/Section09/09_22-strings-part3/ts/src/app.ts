// Exercise 09.22 TS — Tuples, Unions and Literal Numbers: Receipt printer, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 3 and 5 — the CartLine and Rating types go here

const list = 'milk,bread,mint tea,honey'; // a shopping list saved as one string
const fullName = 'yassine alaoui';

const cart = [
  ['Milk', 8],
  ['Bread', 1.5],
  ['Mint tea', 12],
  ['Honey', 45],
];

// TODO Task 1 — split and join
// Hover over list.split(',') →
// Hover over first and last →          what if fullName had only one word?

// TODO Task 2 — capitalize every word

// TODO Task 3 — an aligned receipt
// Hover over cart (before your type) →
// name.padEnd(…) and price.toFixed(2) in the loop →
// Can TypeScript check that every line is 20 characters?

// TODO Task 4 — mask a phone number
// phone.slice(-4) on a string | number →
// Why is the second one shorter?

// TODO Task 5 — star ratings
// stars(6) →          what would the JS part have done?
// stars(3.5) →
