// Exercise 10.03 TS — Function Types: Text effects toolbox, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Effect type goes here

// TODO Task 1 — uncomment the 3 effects, run tsc, then type them
// const shout = function (text) {
//   return text.toUpperCase() + '!';
// };
// const whisper = text => text.toLowerCase() + '...';
// const sparkle = (text, symbol = '✨') => `${symbol} ${text} ${symbol}`;

// TODO Task 1 — functions are objects
// The errors after uncommenting →
// Hover over text inside whisper (typed with Effect) →
// shout.uses with shout typed as Effect →          with a typed parameter instead →

// TODO Task 2 — functions in arrays and objects
// Does sparkle fit in an Effect[]? Why?
// add = (a: number, b: number) => a + b in the array →

// TODO Task 3 — which ones are higher-order? (comments)
// 1. addEventListener
// 2. Math.max
// 3. setTimeout
// 4. [].forEach
// 5. shout
// 6. fn.bind

// TODO Task 4 — a function that receives a function
// applyTwice(shout(), 'hey') →
// Hover over T in applyTwice((n: number) => n * 2, 5) →

// TODO Task 5 — a function that returns a function
// Hover over makeRepeater →

// TODO Task 6 — both at once
// Which parts of compose "receive", which part "returns"?
