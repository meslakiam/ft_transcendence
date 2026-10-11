// Exercise 09.20 TS — Typed Codes and Characters: Bus ticket reader, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 5 — the SeatLetter, SeatCode and SeatType types go here

const busLine = 'CTM Casablanca Marrakech';
const ticket = 'CTM-2026-0917-SEAT14C'; // company-year-date-seat
const seats = ['14C', '3A', '22B', '9D', '11F', '6E'];

// TODO Task 1 — indexes and length
// Hover over ticket[0] →
// Hover over ticket[ticket.length] →          what is it when the code runs?

// TODO Task 2 — indexOf and lastIndexOf
// Hover over indexOf: what does it return? Can the type say "-1 = not found"?

// TODO Task 3 — slice the ticket

// TODO Task 4 — words of the bus line

// TODO Task 5 — seat type, typed
// '14G' in seats →          'C14' →
// SEAT_TYPES without F →
// Hover over code.slice(-1) →          SEAT_TYPES[letter] before the check →
// seat[2] for '3A': does it compile? What is it when the code runs?

// TODO Task 6 — why do strings have methods?
// Hover over new String('CTM') →
// const s: string = new String('CTM') →
