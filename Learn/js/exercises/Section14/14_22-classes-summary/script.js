'use strict';
// Exercise 14.22 — ES6 classes summary: the barista
// Read exercise.md first. Open index.html, then the console (F12).

const CURRENT_YEAR = 2026; // fixed, so your output matches

class Employee {
  constructor(fullName, birthYear) {
    this.fullName = fullName;
    this.birthYear = birthYear;
  }

  calcAge() {
    return CURRENT_YEAR - this.birthYear;
  }
}

// TODO Task 1 — the Barista class (see the checklist)

// TODO Task 2 — use every feature

// TODO Task 3 — label the features (comments in your class)
