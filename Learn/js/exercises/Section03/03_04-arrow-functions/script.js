// Exercise 03.04 — Arrow Functions: Recipe scaler
// Read exercise.md first. Open index.html, then the console (F12).

// Pancakes: the recipe is written for BASE_PEOPLE
const BASE_PEOPLE = 2;
const PEOPLE = 6;
const FLOUR_G = 250;
const MILK_CUPS = 1;
const EGGS = 2;
const PREP_MIN = 10;
const COOK_MIN = 15;

// TODO Task 1

// TODO Task 2 — rewrite these 3 as arrow functions
const gramsToOz = function (grams) {
  return grams / 28;
};

const totalTime = function (prep, cook) {
  return prep + cook;
};

const perPerson = function (total, people) {
  return total / people;
};

// TODO Task 3 — 2 broken arrows
const servingsLeft = (total, eaten) => {
  total - eaten;
};

// const splitQty = qty, parts => qty / parts;

// TODO Task 4
