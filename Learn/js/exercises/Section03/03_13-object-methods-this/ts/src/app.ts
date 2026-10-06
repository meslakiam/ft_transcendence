// Exercise 03.13 TS — A Type for `this`: Car rental contract, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Rental type goes here

const rental = {
  customer: 'Imane',
  car: 'Dacia Duster',
  pricePerDay: 350, // DH
  insurancePerDay: 50, // DH
  days: 4,
  hasInsurance: true,

  // TODO Task 1, 2, 3 and 4: add the methods here
};

// TODO Task 1
// calcTotal on the object with no type: the errors →
// Hover over `this` inside calcTotal (with the Rental type) →

// TODO Task 2
// this.calcTotl() →

// TODO Task 3
// The arrow getLabel: the errors →
// In the JS part, what did it log? Why is the TypeScript way better?

// TODO Task 4
// rental.days = 6: what did tsc say? Why can't it see the stale total?

// TODO Task 5
