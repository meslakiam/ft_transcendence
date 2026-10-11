// Exercise 11.05 TS — A Typed Render Function: My library loans, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 2 and 3 — the Loan, LoanStatus and TypeClass types go here

const nadiaLoans = [
  { title: 'Dune', daysLeft: 5 },
  { title: 'The Alchemist', daysLeft: -2 }, // negative = late
  { title: 'Sapiens', daysLeft: 12 },
  { title: 'Atomic Habits', daysLeft: 0 },
  { title: 'Clean Code', daysLeft: -7 },
];

const omarLoans = [
  { title: 'The Hobbit', daysLeft: 3 },
  { title: 'Deep Work', daysLeft: -1 },
];

// TODO Task 1 — select and clear the container
// Hover over textContent and innerHTML →

// TODO Task 2 — displayLoans
// As a function declaration →          why?
// insertAdjacentHtml →          'beforend' →          hover over InsertPosition →

// TODO Task 3 — 3 types of rows
// A variable named status →
// loan-row__type-${…} (one dash missing) →

// TODO Task 4 — afterbegin vs beforeend

// TODO Task 5 — sort without mutating
// loans.sort(…) on a Readonly<Loan[]> parameter →

// TODO Task 6 — data in, not globals
