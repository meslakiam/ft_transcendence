// Exercise 09.05 TS — The Types of || and &&: Music app defaults & guards, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 2–4 — the User, Profile and Member types go here

const users = [
  { name: 'Sara', volume: 80 },
  { name: 'Omar' }, // never set a volume
  { name: 'Lina', volume: 0 }, // muted on purpose
];

const profiles = [
  { nickname: 'nadz', fullName: 'Nadia Berrada' },
  { nickname: '', fullName: 'Karim Tazi' },
  {},
];

const members = [
  { name: 'Sara', premium: true },
  { name: 'Omar', premium: false },
];

// TODO Task 1 — let TypeScript check the 8 expressions (write them as const e1 … e8 below)
// The lines that don't compile, and the 2 messages →
// Why does TypeScript refuse them?
// Hover over the ones that compile →

// TODO Task 2 — defaults with ||
// Hover over users (before your type) →
// Hover over user.volume || 50 →          can TypeScript see Lina's bug?

// TODO Task 3 — a chain of fallbacks
// greet(…) without || 'Anonymous' →

// TODO Task 4 — && as a guard
// m.premuim && … →          what would the JS part have done?
// Hover over the whole guard expression →

// TODO Task 5 — the && trap, typed
// return cart.length && … →          what does the type tell you?
// The same inside a template literal: does it compile? What does it show?
// cart.length > 0 && … →
