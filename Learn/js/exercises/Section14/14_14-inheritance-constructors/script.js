'use strict';
// Exercise 14.14 — Inheritance between "classes": constructor functions (the gym)
// Read exercise.md first. Open index.html, then the console (F12).

const CURRENT_YEAR = 2026; // fixed, so your output matches

// The names of all the prototypes above obj (from 14.06)
const chainOf = function (obj) {
  const names = [];
  let proto = Object.getPrototypeOf(obj);
  while (proto !== null) {
    names.push(proto.constructor.name);
    proto = Object.getPrototypeOf(proto);
  }
  return [...names, 'null'].join(' → ');
};

// TODO Task 1 — the parent: Member

// TODO Task 2 — the child: Trainer (reuse the parent constructor)

// TODO Task 3 — link the prototypes, then add a method

// TODO Task 4 — repair the constructor

// TODO Task 5 — instanceof

// TODO Task 6 — the wrong link (console)

// TODO Task 7 — inherit the statics too
