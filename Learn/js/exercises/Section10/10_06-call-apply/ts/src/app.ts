// Exercise 10.06 TS — call and apply, Checked: Bus seat booking, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Booking, Company and BookingCompany types go here

const ctm = {
  company: 'CTM',
  code: 'CT',
  bookings: [],
  // TODO Task 1: the book method goes here
};

const supratours = { company: 'Supratours', code: 'ST', bookings: [] };
const pullman = { company: 'Pullman du Sud', code: 'PS', bookings: [] };

// TODO Task 1 — the book method, with a this parameter
// Hover over this inside book →

// TODO Task 2 — the method taken out
// book(45, 'Omar') →          when did the JS part find it?

// TODO Task 3 — call
// book.call(supratours, '45', 'Omar') →
// book.call({ company: 'Test Bus' }, 1, 'Tester') →
// book.call(supratours, 45) →
// With "strictBindCallApply": false, which of these 3 still fail?

// TODO Task 4 — apply, and the modern way
// book.apply(supratours, tripData) with tripData = [12, 'Karim'] →
// book.call(pullman, ...hindData) without a tuple type →

// TODO Task 5 — every company's bookings
// How did supratours get its bookings?

// TODO Task 6 — apply with a built-in function
// Math.max.apply(null, ['180']) →
