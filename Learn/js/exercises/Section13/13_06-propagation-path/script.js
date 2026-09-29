'use strict';
// Exercise 13.06 — Event propagation: the path of a click
// Read exercise.md first. Open index.html in Chrome.

const street = document.querySelector('.street');
const building = document.querySelector('.building');
const flat = document.querySelector('.flat');
const bell = document.querySelector('.bell');
const form = document.querySelector('.form');
const checkStop = document.querySelector('.stop');
const trace = document.querySelector('.trace');
const btnClear = document.querySelector('.btn-clear');

// A readable name for an element (or for document)
const nameOf = el => (el === document ? 'document' : el.className);

// Adds one line to the trace on the page (and to the console)
const record = text => {
  trace.insertAdjacentHTML('beforeend', `<li>${text}</li>`);
  console.log(text);
};

// true when the click happened inside the street (closest() is in S13 §9)
const fromStreet = e => e.target.closest('.street') !== null;

btnClear.addEventListener('click', () => (trace.innerHTML = ''));

// TODO Task 1 — listen on the bell and its 3 parents

// TODO Task 2 — document, in both phases

// TODO Task 3 — a click that doesn't start at the bell

// TODO Task 4 — capturing on the building

// TODO Task 5 — stopPropagation

// TODO Task 6 — events that don't bubble
