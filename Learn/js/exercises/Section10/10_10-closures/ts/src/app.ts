// Exercise 10.10 TS — Closures vs private: Queue ticket dispenser, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 and 5 — the Ticket and Desk types go here

let count = 100; // a global with the same name, on purpose

// TODO Task 1 — createTicketDispenser
// A ticket without the dash →

// TODO Task 2 — 2 independent dispensers
// How many count variables exist now?

// TODO Task 3 — look inside with console.dir
// Hover over bank: does its type mention count?
// What's inside [[Scopes]] → Closure?

// TODO Task 4 — closure vs global
// Which count does the dispenser use? Why?

// TODO Task 5 — a desk with 3 methods
// desk.served →          what did the JS part log?

// TODO Task 6 — closures vs private
// classDesk.served →
// What did the 2 JSON lines show? Which privacy still exists when the code runs?

// TODO Task 7 — explain it (comments)
// 1. Where does count live now?
// 2. Why isn't it garbage collected?
// 3. The "backpack" definition:
