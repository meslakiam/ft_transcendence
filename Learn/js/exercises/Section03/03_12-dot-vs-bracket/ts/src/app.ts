// Exercise 03.12 TS — Keys TypeScript Knows: Phone shop product lookup, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 4 — the Phone type goes here

const phone = {
  name: 'Nova X2',
  brand: 'Atlas',
  priceMAD: 3999,
  priceEUR: 369,
  priceUSD: 399,
  colors: ['black', 'sand', 'mint'], // the first one is the most popular
  'screen-size': 6.4,
  discount: 0,
  inStock: true,
};

// TODO Task 1
// phone.colours →

// TODO Task 2
// phone.price + currency →
// phone['price' + currency] →
// priceIn('GBP') →

// TODO Task 3
// phone.screen-size → (how did TypeScript read it?)
// phone['screen-sise'] →

// TODO Task 4
// phone.warranty = 2 (before the Phone type) →
// phone['release-year'] = 2026 (before the Phone type) →

// TODO Task 5
// phone[key] with the select's value →
// isPhoneKey without the `key is …` return type →
