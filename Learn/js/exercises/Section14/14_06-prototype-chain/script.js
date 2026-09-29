'use strict';
// Exercise 14.06 — Prototypal inheritance and the prototype chain
// Read exercise.md first. Open index.html, then the console (F12).

const Plant = function (name, plantedYear) {
  this.name = name;
  this.plantedYear = plantedYear;
};
Plant.prototype.age = function () {
  return 2026 - this.plantedYear;
};

const rose = new Plant('Rose', 2021);

// TODO Task 1 — climb by hand

// TODO Task 2 — whereIs(obj, key)

// TODO Task 3 — the way back: constructor

// TODO Task 4 — chainOf(obj)
