'use strict';
// Exercise 07.06 — Refactoring (DRY): Water tracker
// Read exercise.md first. Open index.html and click every button BEFORE you change anything.
//
// This code WORKS. Your job: make it short and clean, and keep EXACTLY the same behavior.

let water = 0;

document.querySelector('.btn-glass').addEventListener('click', function () {
  water = water + 250;
  document.querySelector('.amount').textContent = water + ' ml';
  if (water > 2000) {
    document.querySelector('.bar__fill').style.width = '100%';
  } else {
    document.querySelector('.bar__fill').style.width = (water / 2000) * 100 + '%';
  }
  if (water >= 2000) {
    document.querySelector('.message').textContent = '🎉 Goal reached!';
    document.querySelector('.bar__fill').style.backgroundColor = '#22c55e';
  } else if (water >= 1000) {
    document.querySelector('.message').textContent = '💪 Halfway there!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  } else if (water > 0) {
    document.querySelector('.message').textContent = 'Keep drinking!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  } else {
    document.querySelector('.message').textContent = 'Start drinking!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  }
});

document.querySelector('.btn-bottle').addEventListener('click', function () {
  water = water + 500;
  document.querySelector('.amount').textContent = water + ' ml';
  if (water > 2000) {
    document.querySelector('.bar__fill').style.width = '100%';
  } else {
    document.querySelector('.bar__fill').style.width = (water / 2000) * 100 + '%';
  }
  if (water >= 2000) {
    document.querySelector('.message').textContent = '🎉 Goal reached!';
    document.querySelector('.bar__fill').style.backgroundColor = '#22c55e';
  } else if (water >= 1000) {
    document.querySelector('.message').textContent = '💪 Halfway there!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  } else if (water > 0) {
    document.querySelector('.message').textContent = 'Keep drinking!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  } else {
    document.querySelector('.message').textContent = 'Start drinking!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  }
});

document.querySelector('.btn-undo').addEventListener('click', function () {
  if (water >= 250) {
    water = water - 250;
  }
  document.querySelector('.amount').textContent = water + ' ml';
  if (water > 2000) {
    document.querySelector('.bar__fill').style.width = '100%';
  } else {
    document.querySelector('.bar__fill').style.width = (water / 2000) * 100 + '%';
  }
  if (water >= 2000) {
    document.querySelector('.message').textContent = '🎉 Goal reached!';
    document.querySelector('.bar__fill').style.backgroundColor = '#22c55e';
  } else if (water >= 1000) {
    document.querySelector('.message').textContent = '💪 Halfway there!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  } else if (water > 0) {
    document.querySelector('.message').textContent = 'Keep drinking!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  } else {
    document.querySelector('.message').textContent = 'Start drinking!';
    document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
  }
});

document.querySelector('.btn-reset').addEventListener('click', function () {
  water = 0;
  document.querySelector('.amount').textContent = water + ' ml';
  document.querySelector('.bar__fill').style.width = '0%';
  document.querySelector('.message').textContent = 'Start drinking!';
  document.querySelector('.bar__fill').style.backgroundColor = '#3b82f6';
});

// TODO Task 1 — before you refactor:
// document.querySelector appears … times
// the number 2000 appears … times
// this file has … lines

// TODO Tasks 2–6: refactor the code above
