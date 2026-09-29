'use strict';
// Exercise 14.07 — Prototypal inheritance on built-in objects
// Read exercise.md first. Open index.html in Chrome, and the console (F12).

// From the last exercise: the names of all the prototypes above obj
const chainOf = function (obj) {
  const names = [];
  let proto = Object.getPrototypeOf(obj);
  while (proto !== null) {
    names.push(proto.constructor.name);
    proto = Object.getPrototypeOf(proto);
  }
  return [...names, 'null'].join(' → ');
};

const orders = [3, 6, 6, 5, 6, 9, 9]; // table numbers of today's orders

// TODO Task 1 — an array literal is new Array

// TODO Task 2 — add a method to every array

// TODO Task 3 — why it's a bad idea (in comments)

// TODO Task 4 — DOM elements

// TODO Task 5 — functions are objects
