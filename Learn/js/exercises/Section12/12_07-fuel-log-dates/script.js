'use strict';
// Exercise 12.07 — Bankist step: dates in a fuel log
// Read exercise.md first. Open index.html in Chrome.

const car = {
  owner: 'Nadia',
  fillUps: [320, 450, 280, 510, 390], // DH
  fillUpDates: [
    '2026-08-02T11:15:00.000Z',
    '2026-08-09T12:40:00.000Z',
    '2026-08-15T10:05:00.000Z',
    '2026-08-24T11:30:00.000Z',
    '2026-09-01T12:10:00.000Z',
  ],
};

const labelToday = document.querySelector('.today');
const labelSpent = document.querySelector('.spent__value');
const containerFills = document.querySelector('.fills');
const btnSort = document.querySelector('.btn-sort');
const formAdd = document.querySelector('.add');
const inputAmount = document.querySelector('.add__amount');

// TODO Task 1 — formatDate

// TODO Task 2 — today's label

// TODO Task 3 — keep amounts and dates together

// TODO Task 4 — render the list

// TODO Task 5 — sort without breaking the pairs

// TODO Task 6 — add a fill-up with today's date
