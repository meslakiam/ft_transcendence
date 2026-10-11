// Exercise 09.09 TS — What the Loop Variable Is: Weekend groceries, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 3 — the CartItem type goes here

const groceries = ['Milk', 'Bread', 'Olive oil', 'Mint', 'Eggs'];

const cart = [
  { name: 'Milk', qty: 2, price: 8 },
  { name: 'Bread', qty: 3, price: 1.5 },
  { name: 'Mint', qty: 1, price: 3 },
];

const review = 'Great mint tea!!! Fresh bread!';

const todos = ['✓ Buy milk', 'Call the plumber', '✓ Pay rent', 'Water the plants', 'STOP', 'Clean the car'];

// TODO Task 1 — the simplest loop
// Hover over item →
// item = item.toUpperCase() inside the loop →

// TODO Task 2 — with the index
// Hover over i and item →
// [item, i] (swapped): does it compile? What does it print?

// TODO Task 3 — destructure objects in the loop head
// { name, qty, prices } →          what would the JS part have printed?
// for (const item in cart) … item.name →          what does for-in give you?

// TODO Task 4 — strings are iterable
// Hover over the loop variable of a string →

// TODO Task 5 — continue and break, in a typed function
// Why is Clean the car not logged?

// TODO Task 6 — when is a classic for loop still better? (comments)
