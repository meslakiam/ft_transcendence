// Exercise 11.02 TS — at Is Honest About Missing Elements: Latest readings, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 5 — the OrderStatus and Order types go here

const readings = [21.5, 22.1, 23.8, 24.2, 22.9]; // hourly temperatures, oldest first
const city = 'Casablanca';
const orders = [
  { id: 101, status: 'shipped' },
  { id: 102, status: 'pending' },
  { id: 103, status: 'delivered' },
  { id: 104, status: 'pending' },
];

// TODO Task 1 — 3 ways to get the last element
// Hover over each of the 3 →
// Which type is honest about an empty array?

// TODO Task 2 — at with positive and negative indexes

// TODO Task 3 — at on a string
// Hover over city.at(0) →

// TODO Task 4 — the last change
// readings.at(-1) - readings.at(-2) →

// TODO Task 5 — at at the end of a chain
// orders.at(-1).id →
// 'delivred' in the filter →

// TODO Task 6 — out of range
// Hover over readings[10] and readings.at(10) →
