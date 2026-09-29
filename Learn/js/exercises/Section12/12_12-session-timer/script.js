'use strict';
// Exercise 12.12 — Bankist step: the logout timer, as a café Wi-Fi session
// Read exercise.md first. Open index.html in Chrome.

const guests = [
  { code: 'MINT24', table: 'Table 4' },
  { code: 'ATLAS7', table: 'Table 7' },
];

const SESSION_SECONDS = 30; // short, so you can test it quickly

const labelMessage = document.querySelector('.message');
const labelWelcome = document.querySelector('.welcome');
const labelTimer = document.querySelector('.timer');
const labelPages = document.querySelector('.pages__count');
const formConnect = document.querySelector('.connect');
const inputCode = document.querySelector('.connect__code');
const session = document.querySelector('.session');
const btnBrowse = document.querySelector('.btn-browse');
const btnDisconnect = document.querySelector('.btn-disconnect');

// TODO Task 1 — startSessionTimer

// TODO Task 2 — connect

// TODO Task 3 — activity resets the timer

// TODO Task 4 — one timer only

// TODO Task 5 — disconnect
