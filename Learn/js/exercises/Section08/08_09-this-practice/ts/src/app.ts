// Exercise 08.09 TS — Losing `this`, with Types: Library members, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const CURRENT_YEAR = 2026;

// TODO Task 1 — the Member type goes here

const sara = {
  name: 'Sara',
  joined: 2019,
  renewals: 0,
  // TODO Task 1: add calcYears, greet and renew here
};

const omar = { name: 'Omar', joined: 2024, renewals: 0 };

// TODO Task 1
// Hover over `this` inside calcYears →

// TODO Task 2 — borrowing
// omar.calcYears = sara.calcYears →

// TODO Task 3 — lost #1: the method taken out
// years() →
// Hover over saraYears →
// bind with { name: 'X' } →

// TODO Task 4 — lost #2: a timer callback
// setTimeout(sara.greet, 1000): what did tsc say? What did the console say?

// TODO Task 5 — lost #3: an event listener
// addEventListener('click', sara.renew): what did tsc say? What did the card say?
// Of the 3 ways to lose `this`, how many did TypeScript catch?
