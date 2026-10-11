// Exercise 11.06 TS — Challenge #1, Typed: Night shift temperatures, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the NightTemps type goes here

const FEVER = 38; // °C: a fever starts here

// Test data 1
const nurseA1 = [36.8, 38.4, 37.1, 39.2, 36.5];
const nurseB1 = [37.9, 38.1, 36.6, 40.0, 37.2];

// Test data 2
const nurseA2 = [38.9, 37.3, 36.9, 38.0, 36.4];
const nurseB2 = [39.1, 36.8, 37.5, 38.2, 36.7];

// TODO Task 1 — checkPatients: fix nurse A's list
// A night with only 4 measurements →
// tempsA.splice(0, 1) on the Readonly parameter →
// Hover over tempsA.slice() →

// TODO Task 2 — join the 2 lists
// Hover over the joined list →

// TODO Task 3 — fever or normal

// TODO Task 4 — run both test data sets
// Hover over const forty = 40.0 →          why does 40.0 print as 40?

// TODO Task 5 — one slice instead of 2 splices
// The single slice call:
// Why doesn't it need a copy?
