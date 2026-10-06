// Exercise 03.18 TS — Loops That Stop: Savings jar, dice and PIN, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — write the same loop with while, below it
for (let week = 1; week <= 4; week++) {
  console.log(`Week ${week}: put 100 DH in the jar`);
}
// Without the update line: what would tsc say? What would the browser do?

// TODO Task 2
const START_SAVINGS = 250; // DH already in the jar
const MONTHLY = 400; // DH added each month
const GOAL = 3000; // DH
// Hover: START_SAVINGS →          your savings variable →          why different?

// TODO Task 3
const MAX_ROLLS = 50;
// rollDie without `as` →
// roll !== 7 →
// What does `as DieFace` promise, and who checks it?

// TODO Task 4
const PIN = '4242';
const MAX_ATTEMPTS = 3;
// const status = … →
// Hover over the prompt answer →
// .trim() on it →
// PIN === Number(answer) →

// TODO Task 5 — for or while? Why?
// 1. print the 12 months of the year →
// 2. read answers until the user types "quit" →
// 3. add up all the values of an array →
// 4. hours until the bacteria are over 1,000,000 →
