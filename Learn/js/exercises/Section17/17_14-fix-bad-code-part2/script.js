'use strict';
// Exercise 17.14 — Let's fix some bad code: part 2
// Read exercise.md first. Open index.html, then the console (F12) (or node script.js).
// This is the clean result of part 1 (17.12). It still MUTATES orders: make it functional.

const orders = [
  { amount: 45, item: 'Tajine 🥘', waiter: 'karim' },
  { amount: 12, item: 'Mint tea 🍵', waiter: 'karim' },
  { amount: 450, item: 'Wedding cake 🎂', waiter: 'salma' },
  { amount: 18, item: 'Msemen 🫓', waiter: 'salma' },
  { amount: 90, item: 'Couscous 🍲', waiter: 'karim' },
  { amount: 250, item: 'Party menu 🎉', waiter: 'karim' },
];

const orderLimits = {
  karim: 100,
  salma: 400,
};

const getLimit = waiter => orderLimits?.[waiter] ?? 0;

const addOrder = function (amount, item, waiter = 'karim') {
  waiter = waiter.toLowerCase();

  if (amount <= getLimit(waiter)) orders.push({ amount, item, waiter });
};
addOrder(30, 'Harira 🥣');
addOrder(350, 'Birthday menu 🎈', 'Salma');
addOrder(20, 'Juice 🍊', 'Youssef');

const checkOrders = function () {
  for (const order of orders) if (order.amount > getLimit(order.waiter)) order.flag = 'needs manager';
};
checkOrders();

const logBigOrders = function (bigLimit) {
  let output = '';
  for (const order of orders) output += order.amount >= bigLimit ? `${order.item.slice(-2)} / ` : '';
  output = output.slice(0, -2); // remove the last '/ '
  console.log(output);
};
logBigOrders(200);

console.log(orders);

// TODO Task 1 — freeze the data

// TODO Task 2 — a pure addOrder

// TODO Task 3 — checkOrders with map

// TODO Task 4 — logBigOrders with filter + map + join

// TODO Task 5 — prove it
