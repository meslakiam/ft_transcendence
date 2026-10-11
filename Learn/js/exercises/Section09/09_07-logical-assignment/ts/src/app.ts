// Exercise 09.07 TS — Logical Assignment and Narrowing: Clean up shop records, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Shop type goes here

// Returns 3 fresh shop records, as they arrived from 3 different sources
const makeShops = () => [
  { name: 'Dar Salam', rating: 0, owner: 'Youssef Amrani' },
  { name: 'Café Luna', rating: null, owner: 'Salma Idrissi', tags: ['coffee'] },
  { name: 'Riad Tea' },
];

// One line per shop (the tags are joined, or 'none')
// TODO Task 1 — uncomment, then type it
// const describe = shop =>
//   `${shop.name} · rating ${shop.rating} · owner ${shop.owner} · tags ${shop.tags ? shop.tags.join(', ') : 'none'}`;

let shops = makeShops();

// TODO Task 1 — ||=
// Hover over makeShops (before your type) →
// describe without a parameter type →
// Can TypeScript see that Dar Salam lost its 0? Why not?

// TODO Task 2 — ??=
// Hover over s.rating before the ??= line →          after it →

// TODO Task 3 — &&=
// Hover over s.owner after the &&= line →

// TODO Task 4 — ??= before using an array
// s.tags.push('new') without ??= →          what did the JS part do here?
// Hover over s.tags after s.tags ??= [] →
// Why wasn't Café Luna's array replaced?

// TODO Task 5 — the long forms (comments)
// x ||= v is like x = …
// x ??= v is like x = …
// x &&= v is like x = …
