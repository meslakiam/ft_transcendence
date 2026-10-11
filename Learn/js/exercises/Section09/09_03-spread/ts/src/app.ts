// Exercise 09.03 TS — Spread with Types: Carts, prices & settings, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 5 — the Theme, Language and Settings types go here

const cartToday = ['Milk', 'Bread'];
const cartYesterday = ['Eggs', 'Milk', 'Honey'];
const prices = [8, 3, 12, 8, 45];

const defaultSettings = { theme: 'light', fontSize: 16, language: 'en', notifications: true };
const userSettings = { theme: 'dark', fontSize: 18 };

// TODO Task 1 — protected originals, new arrays
// cartToday.push('Tea') with Readonly<string[]> →
// Hover over withTea →

// TODO Task 2 — a copy
// const sameCart = cartToday; sameCart.push('Olives') →
// Hover over cartCopy: readonly or not?

// TODO Task 3 — function arguments
// Math.max(prices) →          what did the JS part log?
// printLabel(...honeyLine), honeyLine inferred →
// honeyLine = ['Honey', 2, 45] (price and qty swapped) →

// TODO Task 4 — strings
// Hover over letters →
// `${...letters}` →

// TODO Task 5 — merge objects
// fontsize: 18 (lower-case s) in userSettings →
// defaultSettings.theme = 'dark' →
// The wrong order: did tsc complain? Why not?
// The rule: which spread wins?

// TODO Task 6 — add a property without changing the original
// language: 'arabic' →
