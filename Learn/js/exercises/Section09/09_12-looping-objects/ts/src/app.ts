// Exercise 09.12 TS — The Types of Object.keys, values and entries: Monthly budget, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 5 — the Currency and Account types go here

const budget = { rent: 3500, food: 1800, transport: 450, internet: 300, gym: 250 }; // DH per month

const accounts = {
  cash: { balance: 800, currency: 'DH' },
  bank: { balance: 12400, currency: 'DH' },
  savings: { balance: 3000, currency: 'EUR' },
};

// TODO Task 1 — objects are not iterable
// for (const x of budget) →          when did the JS part find it?

// TODO Task 2 — Object.keys, and keyof typeof
// Hover over Object.keys(budget) →
// Hover over Category →
// amountOf('fod') →
// amountOf(key) in a loop over Object.keys(budget) →          why?

// TODO Task 3 — Object.values
// Hover over Object.values(budget) →

// TODO Task 4 — Object.entries
// Hover over category and amount in the loop head →

// TODO Task 5 — entries with nested destructuring
// Hover over currency (before your types) →          after →

// TODO Task 6 — build a new object in a loop
// const raised = {}; raised[category] = … →
