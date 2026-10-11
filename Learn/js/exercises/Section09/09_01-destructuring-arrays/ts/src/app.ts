// Exercise 09.01 TS — Tuples: Ifrane weather station, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Reading, Coords, DayTemps and Station types go here

const station = {
  city: 'Ifrane',
  today: [6, -2, 'snow'], // [max, min, sky]
  location: [33.53, -5.11, 1665], // [latitude, longitude, altitude in m]
  week: [
    [6, -2], // Monday: [max, min]
    [8, 0],
    [11, 3],
    [9, 1],
    [7, -1],
  ],
};

const sensor2 = [12]; // a broken sensor: it only sent the max

// TODO Task 1 — unpack by position
// Hover over station.today (before your types) →
// max - min →
// Hover over max, min and sky (after your types) →

// TODO Task 2 — skip an element
// const [lat2, lng2, alt2, extra] = station.location →
// Would it compile with number[]? What would extra be?

// TODO Task 3 — swap
// [coldest, alt] = [alt, coldest] →

// TODO Task 4 — several return values
// Hover over extremes (no return type) →
// const [highest, lowest, third] = …, without the return type →          with it →

// TODO Task 5 — nested arrays

// TODO Task 6 — defaults
// sensor2 typed as Reading →
// const [m] = sensor2; m.toFixed(1) →
// Did destructuring change station.today?
