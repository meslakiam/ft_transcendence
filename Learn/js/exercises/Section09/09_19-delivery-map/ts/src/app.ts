// Exercise 09.19 TS — Challenge #3, Typed: Delivery timeline, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the TripEvent type goes here

// minute of the trip → what happened
const trip = new Map([
  [0, '📦 Picked up'],
  [12, '🚚 On the way'],
  [25, '⛽ Fuel stop'],
  [31, '🚚 On the way'],
  [44, '🚦 Traffic jam'],
  [52, '🚚 On the way'],
  [58, '⛽ Fuel stop'],
  [67, '🚦 Traffic jam'],
  [75, '🚚 On the way'],
  [88, '✅ Delivered'],
]);

// TODO Task 1 — kinds of events
// Hover over trip (before TripEvent) →
// A misspelled event →
// Hover over the array of event types →

// TODO Task 2 — fix a wrong event
// trip.delete('58') →

// TODO Task 3 — how often?
// Hover over the last key →
// last / trip.size →          why?

// TODO Task 4 — first or second half

// TODO Task 5 — count each event
// Hover over new Map() →
