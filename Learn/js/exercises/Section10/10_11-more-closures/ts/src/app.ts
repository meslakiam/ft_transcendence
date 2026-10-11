// Exercise 10.11 TS — Function Variables and Timers, Typed: Airport announcements, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 4 — the Cancel type goes here

let announce; // will hold a function

// TODO Task 1 — one variable, 2 closures
// announce() after setupGate() →
// Hover over announce on that line: what does TypeScript think it is? Why?
// With the type (() => void) | undefined →
// What would be a safer design than assigning a global from 2 functions?

// TODO Task 2 — a timer callback
// Hover over perGroup inside the callback: which one is it?

// TODO Task 3 — var vs let in a loop with timers
// Hover over i inside the var callback →          does the type show the bug?

// TODO Task 4 — a cancel function
// Hover over the timer id →
// cancelTaxi('now') →
