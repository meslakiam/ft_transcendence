// Exercise 08.12 TS — Copies the Types Can't See: Trip template cloner, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Trip type goes here

// Returns a fresh, clean template (use it to start each task from zero)
const makeTemplate = () => ({
  city: 'Marrakech',
  nights: 3,
  activities: ['Jemaa el-Fna', 'Majorelle Garden'],
  price: { perNight: 800, currency: 'DH' },
});

let tripTemplate = makeTemplate();

// TODO Task 1 — no copy at all
// personalize with a Readonly<Trip> parameter →

// TODO Task 2 — a shallow copy, and a shallow Readonly
// Hover over omarTrip →          can the type tell a copy from the template?
// locked.nights = 5 →          locked.activities.push(…) →          locked.price.perNight = 1 →

// TODO Task 3 — a deep copy
// Hover over linaTrip →

// TODO Task 4 — the table (comments): the JS part's 3 rows + Readonly<Trip>

// TODO Task 5 — what can't be cloned
// What did tsc say about structuredClone(withMethod)? Why?

// TODO Task 6 — a safe factory
