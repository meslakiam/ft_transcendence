// Exercise 09.24 TS — Parse Once, Then Use Types: Train departures board, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 and 2 — the StationCode and Train types go here

// From the station system: trains separated by '+', fields by ';'
// type;from;to;time
const departures =
  '_Delayed_Departure;rab4412;cas9921;07:40+_Departure;cas9921;mar3310;09:15+_Delayed_Arrival;tng7701;rab4412;11:05+_Arrival;fes5540;cas9921;13:30';

// Station codes → city names
const stations = { RAB: 'Rabat', CAS: 'Casablanca', MAR: 'Marrakech', TNG: 'Tangier', FES: 'Fès' };

// TODO Task 1 — station codes, typed
// stations[getCode('rab4412')] →
// Why can't TypeScript use the result of getCode as a key?

// TODO Task 2 — parse each train once
// parseTrain without the delayed property →
// What if a train had only 3 fields? Does the Train type know?

// TODO Task 3 — the board

// TODO Task 4 — count and collect
// Hover over the Set of codes →

// TODO Task 5 — the passenger version
