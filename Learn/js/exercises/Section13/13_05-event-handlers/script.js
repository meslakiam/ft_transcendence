'use strict';
// Exercise 13.05 — Types of events & event handlers: Café events lab
// Read exercise.md first. Open index.html in Chrome, and the console (F12).

const promo = document.querySelector('.promo');
const toast = document.querySelector('.toast');
const btnLucky = document.querySelector('.btn-lucky');
const luckyMsg = document.querySelector('.lucky-msg');
const btnOrder = document.querySelector('.btn-order');
const btnOld = document.querySelector('.btn-old');
const orderLog = document.querySelector('.order-log');
const card = document.querySelector('.card');
const countEnter = document.querySelector('.count-enter');
const countOver = document.querySelector('.count-over');

// Adds one line to the order log on the page
const logOrder = text => orderLog.insertAdjacentHTML('beforeend', `<li>${text}</li>`);

// TODO Task 1 — only the first time

// TODO Task 2 — only for 5 seconds

// TODO Task 3 — on-property vs addEventListener

// TODO Task 4 — no more HTML attributes

// TODO Task 5 — mouseenter vs mouseover

// TODO Task 6 — close with Escape
