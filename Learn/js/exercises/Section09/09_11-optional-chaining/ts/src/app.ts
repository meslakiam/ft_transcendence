// Exercise 09.11 TS — ?. Where the Type Says "Maybe": Users with missing data, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Geo, Address and User types go here

// Users from an API: not every user has every field
const users = [
  {
    name: 'Sara',
    address: { city: 'Rabat', geo: { lat: 34.02, lng: -6.83 } },
    phones: ['0612345678'],
    greet() {
      return `Hi, I'm ${this.name}`;
    },
  },
  { name: 'Omar', address: { city: 'Fès' } },
  { name: 'Lina', phones: [] },
];

const days = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];

// A night pharmacy's hours (open at 0 = midnight)
const pharmacyHours = {
  thu: { open: 12, close: 22 },
  fri: { open: 11, close: 23 },
  sat: { open: 0, close: 24 },
};

// TODO Task 1 — the crash, found before the code runs
// users[1].address.geo.lat →
// Why don't you need try...catch here?

// TODO Task 2 — ?. on properties
// Hover over u.address?.geo?.lat →          with ?? 'no location' →

// TODO Task 3 — ?. on methods and arrays
// Hover over u.greet?.() →
// Why does Lina get 'no phone'?
// emptyList[0].name (no ?.): does it compile? What happens when it runs?

// TODO Task 4 — ?.[] with a dynamic key
// pharmacyHours[day] (as given) →
// With Record<string, Hours>: pharmacyHours[day].open →          when it runs →
// With Partial<Record<Day, Hours>>: pharmacyHours[day].open →
// What would || have shown for sat?

// TODO Task 5 — when not to use ?. (comments)
// Hover over users: can users?.length ever stop at ?.?
// users[1].address!.geo!.lat → does it compile? What happens when it runs?
// A rule for ?. :
