// Exercise 02.08 TS — Types Don't Check Math: Student grade report, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const math = 14;
const physics = 11;
const english = 17;
const exam = 12;
const project = 17;

// TODO Task 1 — some formulas are wrong, and tsc says nothing
const average = math + physics + english / 3;
const weighted = math * 3 + physics * 2 + english / 3 + 2 + 1;
const finalGrade = exam * 0.6 + project * 0.4;
const percent = average * 100 / 20;
// Hover types of the 4 constants:
// Why can't TypeScript find these bugs?

// TODO Task 2 — remove the // of ONE line at a time, run tsc, write the error, then fix the line
// const isFailing: boolean = !average >= 10;
// const label: string = 'Result: ' + average >= 10 ? 'pass' : 'fail';
// function hasGrade(grade: number): boolean { return !grade === 0; }
// 1. error → which operator ran first →
// 2. error → which operator ran first →
// 3. error → which operator ran first →

// TODO Task 3 — the error for weightedAverage([math, 3, 1]):

// TODO Task 4 — the 2 errors:
// a variable logged before it has a value →
// absences = lateArrivals = '0' →
// The order the `=` operators run in:
