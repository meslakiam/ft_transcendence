'use strict';
// Exercise 08.03 — Execution Contexts & the Call Stack: Checkout call stack
// Read exercise.md first. Open index.html, then the console (F12).

const TAX_RATE = 0.2;

function checkout(cart) {
  const subtotal = calcSubtotal(cart);
  const total = addTax(subtotal);
  return `Total to pay: ${total} DH`;
}

function calcSubtotal(cart) {
  let sum = 0;
  for (let i = 0; i < cart.length; i++) sum += lineTotal(cart[i]);
  return sum;
}

function lineTotal(item) {
  return item.price * item.qty;
}

function addTax(amount) {
  return round(amount * (1 + TAX_RATE));
}

function round(n) {
  return Math.round(n * 100) / 100;
}

const cart = [
  { name: 'Tea', price: 35, qty: 2 },
  { name: 'Honey', price: 120, qty: 1 },
];

console.log(checkout(cart));

// TODO Task 1 — the call stack over time (comments)

// TODO Task 2 — make the stack visible

// TODO Task 3 — the debugger (comments)

// TODO Task 4 — inside an execution context (comments + 2 tests)

// TODO Task 5 — overflow the stack
