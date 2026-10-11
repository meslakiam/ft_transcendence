// Exercise 11.04 TS — forEach Callbacks of Maps and Sets: Travel log, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the CountryCode type goes here

const dialCodes = new Map([
  ['MA', '+212'],
  ['FR', '+33'],
  ['ES', '+34'],
  ['SN', '+221'],
]);

const trips = ['MA', 'FR', 'MA', 'SN', 'FR', 'ES', 'MA']; // one entry per trip

// TODO Task 1 — forEach on a Map
// 'MAR' in trips →
// (country, code) in the wrong order, then dialCodes.get(country) →
// Hover over the 3 parameters in the right order →

// TODO Task 2 — forEach on a Set: the 2nd parameter
// Hover over the 2 parameters →
// Why keep a 2nd parameter for Sets?

// TODO Task 3 — the throwaway name _
// With "noUnusedParameters": true, a named 2nd parameter →          with _ →

// TODO Task 4 — count with a Map, then loop over it

// TODO Task 5 — the 3 callback signatures (comments, with types)
// Array:
// Map:
// Set:
