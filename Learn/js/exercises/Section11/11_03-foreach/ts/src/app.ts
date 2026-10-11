// Exercise 11.03 TS — The Types of a Callback's Parameters: Weekly step counter, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const steps = [8200, 4300, 12050, 9800, 3100, 15000, 7600]; // Monday to Sunday
const days = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
const GOAL = 8000;

// TODO Task 1 — for-of first
// Hover over i and count →

// TODO Task 2 — the same with forEach
// Hover over count and i in the callback: where do their types come from?
// count typed as string →

// TODO Task 3 — the 3rd parameter
// Hover over arr →          over arr[i - 1] when i is 0: what is it when the code runs?
// Why not arr.at(i - 1) instead?

// TODO Task 4 — a total

// TODO Task 5 — what forEach returns, and break
// Hover over the result of forEach →          result + 1 →
// break inside the callback →
