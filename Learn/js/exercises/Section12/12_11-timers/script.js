'use strict';
// Exercise 12.11 — Timers (setTimeout & setInterval): Tea house
// Read exercise.md first. Open index.html in Chrome, and the console (F12).

const labelClock = document.querySelector('.clock');
const btnClock = document.querySelector('.btn-clock');
const selectTea = document.querySelector('.tea-select');
const inputSugar = document.querySelector('.sugar');
const btnBrew = document.querySelector('.btn-brew');
const btnCancel = document.querySelector('.btn-cancel');
const labelStatus = document.querySelector('.status');

// Shows a message in the status box, with one of: 'wait', 'ready', 'cancel'
const setStatus = function (text, type) {
  labelStatus.textContent = text;
  labelStatus.classList.remove('status--wait', 'status--ready', 'status--cancel');
  labelStatus.classList.add(`status--${type}`);
};

// TODO Task 1 — who logs first?

// TODO Task 2 — arguments for the callback

// TODO Task 3 — brew a tea

// TODO Task 4 — cancel

// TODO Task 5 — the clock

// TODO Task 6 — stop and start the clock
