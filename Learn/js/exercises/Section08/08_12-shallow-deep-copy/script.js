'use strict';
// Exercise 08.12 — Object References: Shallow vs Deep Copies: Trip template cloner
// Read exercise.md first. Open index.html, then the console (F12).

// Returns a fresh, clean template (use it to start each task from zero)
const makeTemplate = () => ({
  city: 'Marrakech',
  nights: 3,
  activities: ['Jemaa el-Fna', 'Majorelle Garden'],
  price: { perNight: 800, currency: 'DH' },
});

let tripTemplate = makeTemplate();

// TODO Task 1 — no copy at all

// TODO Task 2 — a shallow copy

// TODO Task 3 — a deep copy

// TODO Task 4 — the table (comments)

// TODO Task 5 — what can't be cloned

// TODO Task 6 — a safe factory
