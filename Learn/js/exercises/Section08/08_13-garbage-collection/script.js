'use strict';
// Exercise 08.13 — Memory: Garbage Collection: GC lab
// Read exercise.md first. Open index.html, then the console (F12).

// ---------- Part 1: a pretend heap ----------
// Each key is an object in the heap; its array lists the objects it references.
const heap = {
  A: ['B', 'C'],
  B: ['D'],
  C: [],
  D: ['B'],
  E: ['F'],
  F: ['E'],
  G: [],
};
const roots = ['A']; // what the running program can reach directly

// TODO Task 1 — mark

// TODO Task 2 — sweep

// TODO Task 3 — cut a reference

// ---------- Part 2: the stopwatch widget (it leaks) ----------
const widget = document.querySelector('.widget');
const secondsEl = document.querySelector('.seconds');
const timersEl = document.querySelector('.timers');
let runningTimers = 0;

// TODO Task 4 — the leaking version

// TODO Task 5 — the fix
