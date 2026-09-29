'use strict';
// Exercise 16.14 — Building a simple promise: the café dice game
// Read exercise.md first. Open index.html in Chrome, and the console (F12).

const dice = document.querySelector('.dice');
const btnRoll = document.querySelector('.btn-roll');
const result = document.querySelector('.result');

const faces = ['⚀', '⚁', '⚂', '⚃', '⚄', '⚅']; // faces[0] is a 1, faces[5] is a 6
const randomInt = (min, max) => Math.floor(Math.random() * (max - min + 1)) + min;

// TODO Task 1 — rollDice returns a promise

// TODO Task 2 — consume it on a click

// TODO Task 3 — the executor runs right away

// TODO Task 4 — a promise settles once

// TODO Task 5 — already settled promises

// TODO Task 6 — reject with an Error, not a string
