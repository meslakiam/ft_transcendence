// Exercise 02.16 TS — Function Types for Rules: Cinema entry rules, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const values = [true, false];

const visitors = [
  { name: 'Lina', age: 17, hasTicket: true, withParent: false, isStudent: true },
  { name: 'Adam', age: 13, hasTicket: true, withParent: true, isStudent: false },
  { name: 'Sami', age: 13, hasTicket: true, withParent: false, isStudent: true },
  { name: 'Omar', age: 14, hasTicket: false, withParent: true, isStudent: true },
  { name: 'Hind', age: 70, hasTicket: false, withParent: false, isStudent: false },
  { name: 'Yousra', age: 9, hasTicket: true, withParent: true, isStudent: false },
];

// TODO Task 1 — the 2 errors:
// v.age >= '18'          →
// v.hasTicket && v.age   →
// Why does `v` need no type annotation in `const hasTicket: Rule = (v) => …`?

// TODO Task 2

// TODO Task 3

// TODO Task 4
