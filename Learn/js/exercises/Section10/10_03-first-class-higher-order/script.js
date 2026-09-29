'use strict';
// Exercise 10.03 — First-Class & Higher-Order Functions: Text effects toolbox
// Read exercise.md first. Open index.html, then the console (F12).

const shout = function (text) {
  return text.toUpperCase() + '!';
};
const whisper = text => text.toLowerCase() + '...';
const sparkle = (text, symbol = '✨') => `${symbol} ${text} ${symbol}`;

// TODO Task 1 — functions are objects

// TODO Task 2 — functions in arrays and objects

// TODO Task 3 — which ones are higher-order? (comments)

// TODO Task 4 — a function that receives a function

// TODO Task 5 — a function that returns a function

// TODO Task 6 — both at once
