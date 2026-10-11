// Exercise 09.21 TS — Typed String Methods: Shop signup & search, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const typedName = 'nADIA';
const savedEmail = 'nadia@example.ma';
const loginEmail = '  Nadia@Example.MA \n'; // what the user typed at login

const priceFR = '1 299,90 €'; // a price copied from a French website

const announcement = 'Flash sale: all phones -20%! Flash sale ends at midnight. flash deals everywhere.';

const products = ['Phone Case Leather', 'phone charger USB-C', 'Laptop Stand', 'Smart Phone X2'];

// TODO Task 1 — fix the capitals
// name.toLowercase() →          what would the JS part have done?
// capitalize(42) →
// Hover over CategoryTitle →
// const title: CategoryTitle = capitalize('phones') →          why?

// TODO Task 2 — normalize an email
// loginEmail.trim(); alone, then compare: what did tsc say? What did the page say? Why?
// Can a type tell a normalized email from a raw one?

// TODO Task 3 — turn a price text into a number
// parsePrice returning the clean text (no Number) →
// parsePrice('12 abc') → which type? Which value?

// TODO Task 4 — replace vs replaceAll
// replace('Flash sale', 2026) →
// Why is 'flash deals' never changed?

// TODO Task 5 — search products
// product.startWith('Smart') →

// TODO Task 6 — a spam filter
