// Exercise 10.02 TS — What a Signature Promises: Gym check-in, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Member type goes here

const VALID_CARD = 4821;
const className = 'Yoga';
const member = { name: 'Sara Idrissi', cardNumber: 4821, visits: 12 };

// TODO Task 1 — checkIn
// Hover over VALID_CARD →

// TODO Task 2 — what changed outside?
// const cls = …
// const person = …
// In the signature of checkIn, what tells the caller that member may change?

// TODO Task 3 — 2 functions, 1 object
// Why is this bug hard to find in a big app?

// TODO Task 4 — proof: JS has no pass-by-reference
// Did tsc complain about person = { … }? Why not?
// With pass-by-reference, what would outside show?

// TODO Task 5 — a safe version
// person.visits++ with a Readonly<Member> parameter →

// TODO Task 6 — what Readonly doesn't stop
// renewCard(lina) with lina: Readonly<Member>: does it compile? What happens? Why?
// lina.cardNumber = 1 →
