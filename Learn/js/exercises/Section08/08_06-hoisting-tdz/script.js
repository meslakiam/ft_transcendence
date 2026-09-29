'use strict';
// Exercise 08.06 — Hoisting & the TDZ: Boarding gate
// Read exercise.md first. Open index.html, then the console (F12).

// Runs fn and logs its result, or the error it throws.
// One error inside a probe doesn't stop the rest of the file.
const probe = function (label, fn) {
  try {
    console.log(label, fn());
  } catch (e) {
    console.log(label, `${e.name}: ${e.message}`);
  }
};

// Example: probe('two plus two:', () => 2 + 2);  →  two plus two: 4

// TODO Task 1 — the table (comments)

// TODO Task 2 — 4 probes

// TODO Task 3 — typeof

// TODO Task 4 — proof that let is hoisted

// TODO Task 5 — the TDZ is about time

// TODO Task 6 — why? (comments)
