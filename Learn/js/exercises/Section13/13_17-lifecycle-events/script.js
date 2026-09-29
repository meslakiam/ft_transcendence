'use strict';
// Exercise 13.17 — Lifecycle DOM events: the contact form
// Read exercise.md first. Open index.html in Chrome, and the console (F12).

const start = Date.now(); // when this script started running

const form = document.querySelector('.form');
const message = document.querySelector('.form__message');
const labelStatus = document.querySelector('.status');

// Shows a status line: type is '' (normal), 'unsaved' or 'sent'
const setStatus = function (text, type = '') {
  labelStatus.textContent = text;
  labelStatus.classList.remove('status--unsaved', 'status--sent');
  if (type) labelStatus.classList.add(`status--${type}`);
};

// TODO Task 1 — 3 moments of the page's life

// TODO Task 2 — see the gap

// TODO Task 3 — warn only when there is something to lose

// TODO Task 4 — sending removes the warning
