// Exercise 08.07 — Hoisting in Practice: The disappearing cart
// Read exercise.md first. Open index.html, then the console (F12).
// (No 'use strict' on purpose for Task 1. You'll add it in Task 2.)

// TODO Task 1 — the shop's startup code, as the team wrote it:
console.log(`Welcome back, ${userName}!`);
if (!itemsInCart) clearCart();
showBadge();

var userName = 'Imane';
var itemsInCart = 3;

function clearCart() {
  console.log('🗑️ Cart cleared!');
}

var showBadge = () => console.log(`🛒 ${itemsInCart} items`);

// TODO Task 4 — var and the window object (tests in the console)

// TODO Task 5 — the name trap (console)
