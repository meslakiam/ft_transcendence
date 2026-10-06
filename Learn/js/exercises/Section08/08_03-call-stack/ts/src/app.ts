// Exercise 08.03 TS — Typed Calls on the Call Stack: Checkout call stack, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

type Item = { name: string; price: number; qty: number };

const TAX_RATE = 0.2;

function checkout(cart: Item[]): string {
  const subtotal = calcSubtotal(cart);
  const total = addTax(subtotal);
  return `Total to pay: ${total} DH`;
}

function calcSubtotal(cart: Item[]): number {
  let sum = 0;
  for (let i = 0; i < cart.length; i++) sum += lineTotal(cart[i]);
  return sum;
}

function lineTotal(item: Item): number {
  return item.price * item.qty;
}

function addTax(amount: number): number {
  return round(amount * (1 + TAX_RATE));
}

function round(n: number): number {
  return Math.round(n * 100) / 100;
}

const cart: Item[] = [
  { name: 'Tea', price: 35, qty: 2 },
  { name: 'Honey', price: 120, qty: 1 },
];

console.log(checkout(cart));

// TODO Task 1 — the call stack over time (comments)
// lineTotal(cart) instead of lineTotal(cart[i]) →

// TODO Task 2 — make the stack visible

// TODO Task 3 — the debugger, with source maps (comments)
// Which file did the Sources tab open: app.ts or app.js? Thanks to which tsconfig.json option?
// Call Stack panel, top to bottom →
// Scope panel: Local →          Script / Global →

// TODO Task 4 — inside an execution context
// checkout(cart, 'extra', 42) →
// arguments inside an arrow lineTotal →
// this inside round →

// TODO Task 5 — overflow the stack
// countdown with no stop: what did tsc say? What did the browser say?
// e.message inside catch →
