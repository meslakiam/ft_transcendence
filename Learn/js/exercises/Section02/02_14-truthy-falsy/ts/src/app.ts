// Exercise 02.14 TS — Optional & Nullable Fields: Game profile card, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html.

// TODO Task 1 — the Player type
// Why does `winRate: NaN` compile with `number | null`?

const nightOwl = {
  name: 'NightOwl',
  clan: '',
  level: 0,
  coins: 150,
  bio: undefined,
  lastMatch: null,
  winRate: NaN, // no match yet
};

const zed = {
  name: 'Zed',
  clan: 'Atlas Wolves',
  level: 12,
  coins: 0,
  bio: 'Sniper main 🎯',
  lastMatch: '2026-09-27',
  winRate: 0, // lost every match
};

const luna = {
  name: 'Luna',
  clan: 'Night Riders',
  level: 45,
  coins: 9800,
  bio: 'GG only',
  lastMatch: '2026-09-28',
  winRate: 0.64,
};

// TODO Task 2 — the error when you pass p.bio with no check:

// TODO Task 3 — what NightOwl's clan shows with `??`, and Zed's coins with `||`:
// The error for p.winRate * 100 with no check:

// TODO Task 4
