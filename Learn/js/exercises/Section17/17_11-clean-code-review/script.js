'use strict';
// Exercise 17.11 — Review: writing clean and modern JavaScript
// Read exercise.md first. Open index.html, then the console (F12).
// For each snippet: name the broken rule in a comment, then write the clean version BELOW it.
// Keep the old version (commented out) so you can compare.

// ---------- Snippet 1 ----------
var x = 12;
var y = 3;
var z = x * y;
console.log('1:', z);

// ---------- Snippet 2 ----------
var guests = '4';
if (guests == 4) console.log('2: Table for 4');

// ---------- Snippet 3 ----------
var orders = [
  { item: 'Tea', price: 12, paid: true },
  { item: 'Cake', price: 25, paid: false },
  { item: 'Juice', price: 15, paid: true },
];
function doStuff(list) {
  var t = 0;
  for (var i = 0; i < list.length; i++) {
    if (list[i].paid === true) {
      t = t + list[i].price;
    }
  }
  console.log('3: Paid total: ' + t + ' DH');
  return t;
}
doStuff(orders);

// ---------- Snippet 4 ----------
function bookTable(name, phone, date, time, guests, terrace) {
  if (!guests) guests = 2;
  if (terrace === undefined) terrace = false;
  return name + ' (' + phone + ') · ' + date + ' ' + time + ' · ' + guests + ' guests' + (terrace ? ' · terrace' : '');
}
console.log('4:', bookTable('Salma', '0612345678', '2026-10-02', '20:00', undefined, true));

// ---------- Snippet 5 ----------
function canServe(order) {
  if (order) {
    if (order.paid) {
      if (!order.served) {
        return true;
      } else {
        return false;
      }
    } else {
      return false;
    }
  } else {
    return false;
  }
}
console.log('5:', canServe({ paid: true, served: false }), canServe({ paid: false }), canServe(null));

// ---------- Snippet 6 ----------
var qty = 3;
var label;
if (qty > 1) {
  label = 'items';
} else {
  label = 'item';
}
console.log('6: ' + qty + ' ' + label);

// ---------- Snippet 7 ----------
var cafe = {
  name: 'Café Atlas',
  greet: () => 'Welcome to ' + this.name,
};
console.log('7:', cafe.greet());

// ---------- Snippet 8 ----------
var wallet = { balance: 100 };
wallet.balance = wallet.balance - 150;
console.log('8: balance', wallet.balance);
