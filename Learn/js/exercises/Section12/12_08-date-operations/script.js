'use strict';
// Exercise 12.08 — Operations with dates: Library & activity feed
// Read exercise.md first. Open index.html, then the console (F12).

// A fixed "now", so everyone gets the same results: 28 Sept 2026, 18:00
const now = new Date(2026, 8, 28, 18, 0);

// When a user did something in the app
const activity = [
  new Date(2026, 8, 28, 9, 15),
  new Date(2026, 8, 27, 20, 0),
  new Date(2026, 8, 25, 12, 0),
  new Date(2026, 8, 21, 12, 0),
  new Date(2026, 8, 10, 12, 0),
];

// Formatting helpers (from the fuel log)
const pad = n => `${n}`.padStart(2, 0);
const formatDate = date => `${pad(date.getDate())}/${pad(date.getMonth() + 1)}/${date.getFullYear()}`;

// TODO Task 1 — a date is a number

// TODO Task 2 — calcDaysPassed

// TODO Task 3 — add days

// TODO Task 4 — relative dates

// TODO Task 5 — countdown and duration
