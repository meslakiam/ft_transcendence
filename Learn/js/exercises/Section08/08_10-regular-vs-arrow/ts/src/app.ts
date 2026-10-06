// Exercise 08.10 TS — The Compiler Knows the Pitfalls: Atlas FC scoreboard, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const team = {
  club: 'Atlas FC',
  players: ['Hamza', 'Yassine', 'Reda'],
  goals: [3, 1, 2], // same order as players
  // TODO Tasks 1–3: methods go here
};

// TODO Task 1 — pitfall 1: an arrow as a method
// introArrow →
// What does the first error say about where `this` comes from?

// TODO Task 2 — pitfall 2: a callback inside a method
// printPlayersBroken →
// Hover over `self` →          over `this` inside the arrow callback →

// TODO Task 3 — pitfall 2 again: a helper function inside a method
// check as a regular function expression →

// TODO Task 4 — the arguments keyword
// totalGoals(3, 1, 2) →
// Hover over arguments[i] →
// totalArrow →

// TODO Task 5 — the summary (comments): the JS part's table + a "TypeScript" row
