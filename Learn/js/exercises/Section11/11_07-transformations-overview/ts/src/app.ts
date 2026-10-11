// Exercise 11.07 TS — The Types of map, filter and reduce: Class grades, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const grades = [12, 17, 8, 15, 10]; // out of 20
const names = ['Sara', 'Omar', 'Lina', 'Karim', 'Hind'];

// TODO Task 1 — draw the 3 transformations: values AND types (comments)
//
// original   [12, 17, 8, 15, 10]       type: number[]
// MAP        g + 1     →                type:
// FILTER     g >= 10   →                type:
// REDUCE     acc + g   →                type:

// TODO Task 2 — check your drawing
// Hover over map: what is its <U>?
// What does each callback return?

// TODO Task 3 — which method, and which result type? (comments)
// a. every grade out of 100 instead of 20        →
// b. only the failed grades (under 10)            →
// c. the average of the class                     →
// d. the length of every name                     →
// e. the best grade                               →
// f. only the names that start with a vowel       →
// g. all the names in one string                  →
// h. log each student (no new array)              →

// TODO Task 4 — 4 of them in code
// Hover over the lengths array: where did number come from?

// TODO Task 5 — what the types don't check
// reduce without a start value on an empty number[]: does it compile? What happens when it runs?
// filter((g) => g - 10): does it compile? What does it keep?
