// Exercise 09.06 TS — ?? and the Types of Missing Values: Config loader, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1–3 — the User, TestValue, Theme, SavedSettings and Config types go here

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
// Hover over user.volume ?? 50 →          and user.volume || 50 →
// Which one is right? Can the types tell?

// TODO Task 2 — || vs ??
// Hover over tests (before your type) →
// The rule in one sentence:

// TODO Task 3 — one operator per field
// retries:
// timeoutMs:
// theme:
// debug:
// theme with ?? →
// retries with || → does it compile? Why?

// TODO Task 4 — a chain of ??
// Hover over the chain →          without the last ?? 'fr' →

// TODO Task 5 — mixing ?? with ||
// count ?? backup || 10 →          when did the JS part find it?
// Why do the 2 groupings differ?
