// Exercise 10.07 TS — bind, Typed: Café Luna loyalty card, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Card type goes here

const loyalty = {
  shop: 'Café Luna',
  stamps: 0,
  max: 5,
  // TODO Task 1: render, addStamps and reset go here
};

// TODO Task 1 — the card's methods, and the page elements

// TODO Task 2 — the listener bug
// addEventListener('click', loyalty.addStamps) →          what did the JS part do?

// TODO Task 3 — bind with preset arguments
// Hover over loyalty.addStamps.bind(loyalty, 1) →
// bind(loyalty, '1') →          bind(null, 1) →
// Where does the browser's event object go now?

// TODO Task 4 — partial application with null
// Hover over addVAT →
// Why must rate be the first parameter?

// TODO Task 5 — the same with a function that returns a function
// Hover over addVAT2: same type as addVAT?

// TODO Task 6 — call vs apply vs bind (comments)
