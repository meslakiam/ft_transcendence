// Exercise 02.06 TS — const, let & readonly: Marina parking lot, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const lotName = 'Marina Parking';
const capacity = 50;
let carsInside = 47;

// TODO Task 1 — one line per mistake: TS code + message · what plain JavaScript did (and when)
// 1. capacity = 60;        →
// 2. const closingHour;    →
// 3. let inside the if     →
// 4. var inside the if     →
// 5. gateStatus = 'open';  →
// The first line of dist/app.js, and the option that adds it:

// TODO Task 2 — the type of LOT, without and with `as const`:
// Why does `const` allow LOT.capacity = 60?
// The error with `as const`:

// TODO Task 3

// TODO Task 4 — the 3 errors:
// lot.capacity = 60     →
// lot.carsInside = 0    →
// no value in the else  →
