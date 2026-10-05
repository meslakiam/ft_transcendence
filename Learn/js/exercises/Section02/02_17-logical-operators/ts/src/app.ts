// Exercise 02.17 TS — What && and || Return: Smart home panel, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const evening = { name: 'Evening', isHome: true, isNight: true, windowOpen: false, doorOpen: false, temperature: 17 };
const holiday = { name: 'Holiday', isHome: false, isNight: false, windowOpen: false, doorOpen: true, temperature: 22 };
const airing = { name: 'Airing', isHome: true, isNight: false, windowOpen: true, doorOpen: false, temperature: 15 };
const heatwave = { name: 'Heatwave', isHome: true, isNight: false, windowOpen: false, doorOpen: false, temperature: 30 };
const delivery = { name: 'Delivery', isHome: true, isNight: false, windowOpen: false, doorOpen: true, temperature: 22 };

// TODO Task 1 — the hover type of `evening.isHome && 'Welcome home'`:
// The error when lightsOn returns `… && s.temperature`:

// TODO Task 2 — why can't TypeScript find the alarm bug?

// TODO Task 3 — the error when `rules` misses a device:

// TODO Task 4
