// Exercise 02.07 TS — Operators & Types: Rabat → Marrakech trip planner, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const distanceText = '320'; // typed by the user in a form: always a string

const trip = {
  from: 'Rabat',
  to: 'Marrakech',
  distanceKm: 320, // one way
  consumption: 5, // liters per 100 km
  fuelPrice: 14, // DH per liter
  tollPrice: 90, // DH, one way
  travelers: 4,
};
const trainTicket = 75; // DH per person, one way

// TODO Task 1 — predict ✅ (compiles) or ❌ (error), then check with tsc and write the code of each error
// 1. trip.distanceKm * trip.consumption / 100       →
// 2. distanceText * trip.consumption / 100          →
// 3. trip.distanceKm - distanceText                 →
// 4. distanceText + 30                              →
// 5. 'Distance: ' + trip.distanceKm + 30 + ' km'    →
// 6. trip.distanceKm > 300                          →
// 7. distanceText > 300                             →
// 8. distanceText > '300'                           →
// The rule: which mixes does TypeScript refuse, and which can it not see?

// TODO Task 2 — the error when tripCost returns a string:

// TODO Task 3 — the error for kmDriven += '120':

// TODO Task 4 — the error when you forget the () of fuelFor:
