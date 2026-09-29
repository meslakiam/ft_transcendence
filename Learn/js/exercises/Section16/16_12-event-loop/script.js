'use strict';
// Exercise 16.12 — The event loop: asynchronous behind the scenes
// Read exercise.md first. Read this code, PREDICT the console, then open the console (F12).

const img = document.querySelector('.photo');
const btn = document.querySelector('.btn');

// ---- The code to study (don't change it before Task 3) ----
console.log('A: start');

setTimeout(() => console.log('B: timer (0 ms)'), 0);

img.addEventListener('load', () => console.log('C: image loaded'));
img.src = 'img/tea.svg';

Promise.resolve('D: promise callback').then(msg => console.log(msg));

btn.addEventListener('click', () => console.log('E: button clicked'));

console.log('F: end');
// ---- end of the code to study ----

// TODO Task 1 — the pieces of the runtime (in comments)

// TODO Task 2 — follow each line (in comments)

// TODO Task 3 — predict, then check

// TODO Task 4 — true or false (in comments)
