// Exercise 03.04 TS — Typing Arrow Functions: Recipe scaler, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// Pancakes: the recipe is written for BASE_PEOPLE
const BASE_PEOPLE = 2;
const PEOPLE = 6;
const FLOUR_G = 250;
const MILK_CUPS = 1;
const EGGS = 2;
const PREP_MIN = 10;
const COOK_MIN = 15;

// TODO Task 1
// `cups => cups * 240` with no type →
// Hover over welcome →

// TODO Task 2 — rewrite these 3 as arrow functions typed with NumberFn / CalcFn
const gramsToOz = function (grams: number) {
  return grams / 28;
};

const totalTime = function (prep: number, cook: number) {
  return prep + cook;
};

const perPerson = function (total: number, people: number) {
  return total / people;
};

// TODO Task 3 — 2 broken arrows
const servingsLeft = (total: number, eaten: number) => {
  total - eaten;
};

// const splitQty = qty, parts => qty / parts;

// Hover over servingsLeft →
// servingsLeft with the type CalcFn →
// splitQty without the // →

// TODO Task 4
// ingredientLine with 'cup' →
