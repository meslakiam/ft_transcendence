'use strict';
// Exercise 09.11 — Optional Chaining (?.): Users with missing data
// Read exercise.md first. Open index.html, then the console (F12).

// Users from an API: not every user has every field
const users = [
  {
    name: 'Sara',
    address: { city: 'Rabat', geo: { lat: 34.02, lng: -6.83 } },
    phones: ['0612345678'],
    greet() {
      return `Hi, I'm ${this.name}`;
    },
  },
  { name: 'Omar', address: { city: 'Fès' } },
  { name: 'Lina', phones: [] },
];

const days = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];

// A night pharmacy's hours (open at 0 = midnight)
const pharmacyHours = {
  thu: { open: 12, close: 22 },
  fri: { open: 11, close: 23 },
  sat: { open: 0, close: 24 },
};

// TODO Task 1 — the crash, and the old way

// TODO Task 2 — ?. on properties

// TODO Task 3 — ?. on methods and arrays

// TODO Task 4 — ?.[] with a dynamic key

// TODO Task 5 — when not to use ?. (comments)
