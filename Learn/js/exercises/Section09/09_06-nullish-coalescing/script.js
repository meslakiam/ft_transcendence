'use strict';
// Exercise 09.06 — Nullish Coalescing (??): Config loader
// Read exercise.md first. Open index.html, then the console (F12).

const users = [
  { name: 'Sara', volume: 80 },
  { name: 'Omar' }, // never set a volume
  { name: 'Lina', volume: 0 }, // muted on purpose
];

// [value, label] pairs to test
const tests = [
  [0, '0'],
  ['', "''"],
  [false, 'false'],
  [null, 'null'],
  [undefined, 'undefined'],
  [NaN, 'NaN'],
];

// Settings saved by the user last time (some are empty)
const saved = { retries: 0, timeoutMs: null, theme: '', debug: false };

// TODO Task 1 — fix Lina

// TODO Task 2 — || vs ??

// TODO Task 3 — one operator per field

// TODO Task 4 — a chain of ??

// TODO Task 5 — mixing ?? with ||
