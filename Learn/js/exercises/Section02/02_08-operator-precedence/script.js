// Exercise 02.08 — Operator Precedence: Student grade report
// Read exercise.md first. Open index.html, then the console (F12).

// TODO Task 1 — write your prediction BEFORE you run the code
// 1.  10 + 20 / 5           → my prediction:
// 2.  (10 + 20) / 5         → my prediction:
// 3.  100 - 20 - 10         → my prediction:
// 4.  2 * 3 ** 2            → my prediction:
// 5.  (2 * 3) ** 2          → my prediction:
// 6.  12 + 8 > 18           → my prediction:
// 7.  20 - 4 * 2 >= 12      → my prediction:
// 8.  18 / 3 / 2            → my prediction:
// 9.  'Grade: ' + 12 + 4    → my prediction:
// 10. 'Grade: ' + (12 + 4)  → my prediction:

// TODO Task 2 — some formulas are wrong, some are right
const math = 14;
const physics = 11;
const english = 17;
const exam = 12;
const project = 17;

const average = math + physics + english / 3;
const weighted = math * 3 + physics * 2 + english / 3 + 2 + 1;
const finalGrade = exam * 0.6 + project * 0.4;
const percent = average * 100 / 20;
const isPassing = average >= 10;

// TODO Task 3

// TODO Task 4
