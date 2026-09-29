'use strict';
// Exercise 17.13 — Declarative and functional JavaScript principles
// Read exercise.md first. Open index.html, then the console (F12) (or node script.js).

const menu = [
  { name: 'Mint tea', price: 12 },
  { name: 'Msemen', price: 8 },
  { name: 'Harira', price: 20 },
  { name: 'Orange juice', price: 15 },
];

// ---- Imperative code (for Task 1) ----
const forTwo = [];
for (let i = 0; i < menu.length; i++) forTwo.push(menu[i].price * 2);

const cheap = [];
for (const item of menu) if (item.price < 15) cheap.push(item.name);

let total = 0;
for (const item of menu) total += item.price;

console.log(`For 2: ${forTwo.join(', ')} · cheap: ${cheap.join(', ')} · total: ${total}`);
// ---- end of imperative code ----

// ---- Functions to judge (for Task 2) ----
let orderCount = 0;
const countOrder = () => orderCount++;
const priceForTwo = item => item.price * 2;
const logItem = item => console.log(item.name);
const raiseAll = list => list.forEach(item => (item.price += 1));
const withTip = (amount, tip = 10) => amount + tip;
const nowLabel = () => `Order at ${new Date().getHours()}h`;
// ---- end of functions to judge ----

// TODO Task 1 — imperative → declarative

// TODO Task 2 — pure or impure? (in comments)

// TODO Task 3 — change data without changing it

// TODO Task 4 — declarative syntax

// TODO Task 5 — Object.freeze (last: it changes a shared object)
