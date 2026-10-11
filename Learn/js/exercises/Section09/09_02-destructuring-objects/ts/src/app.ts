// Exercise 09.02 TS — Typed Objects You Take Apart: Guest profile & bookings, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Geo, Address and ApiUser types go here

// What the hotel's API sent for one guest
const apiUser = {
  id: 4812,
  fullName: 'Nadia Berrada',
  email: 'nadia@example.ma',
  address: {
    city: 'Tangier',
    zip: '90000',
    geo: { lat: 35.76, lng: -5.83 },
  },
  preferences: { language: 'fr', newsletter: false },
};

// TODO Task 1 — by name
// const { fullname } = apiUser →
// In the JS part, what would fullname have been?

// TODO Task 2 — rename
// const { id: number } = apiUser → what did tsc say? What is `number` here?
// Where does a type go in a destructuring line?

// TODO Task 3 — defaults and optional properties
// phone and role, before ApiUser has them →
// Hover over phone and role (with defaults) →          role without a default →
// Why wasn't the 'none' default used?

// TODO Task 4 — nested
// geo: { lat, lon } →

// TODO Task 5 — existing variables
// Without ( ) →

// TODO Task 6 — one options object, typed
// No guest →
// rooom: 'suite' →          what would the JS part have returned?
// room: 'penthouse' →
// 2 advantages over createBooking(guest, room, nights, breakfast):
