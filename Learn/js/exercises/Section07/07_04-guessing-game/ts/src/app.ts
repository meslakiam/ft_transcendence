// Exercise 07.04 TS — Typed Game State: Guess the price, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Product type goes here

const products = [
  { name: 'Wireless earbuds', emoji: '🎧', price: 349 },
  { name: 'Leather backpack', emoji: '🎒', price: 599 },
  { name: 'Smart watch', emoji: '⌚', price: 899 },
  { name: 'Coffee machine', emoji: '☕', price: 1250 },
  { name: 'Running shoes', emoji: '👟', price: 480 },
];

const MAX_ATTEMPTS = 6;
const CLOSE_RANGE = 50; // DH: "close" when the guess is this near or nearer
const POINTS_PER_ATTEMPT = 10;

// TODO Task 1
// A product with `prise` →
// console.log(attemptsLeft) right after the declarations →
// Why does the click handler NOT get this error, even though it also reads attemptsLeft?

// TODO Task 2
// displayMessage(product.price) →

// TODO Task 3
// setBackground('won') →

// TODO Task 4

// TODO Task 5
// Why does the handler read attemptsLeft from the variable, and never from .attempts?
