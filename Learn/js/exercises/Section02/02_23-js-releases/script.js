// Exercise 02.23 — JS Releases: Modernize an old shop script
// Read exercise.md first. Open index.html, then the console (F12).
// old-shop.js runs before this file.

// TODO Task 1 — version + transpile or polyfill
// 1.  let / const          →
// 2.  template literals    →
// 3.  arrow functions      →
// 4.  classes              →
// 5.  async / await        →
// 6.  spread on objects    →
// 7.  flat                 →
// 8.  ??                   →
// 9.  ?.                   →
// 10. 1_000_000            →
// 11. at                   →
// 12. Object.groupBy       →

// TODO Task 2

// TODO Task 3 — modern snippet: rewrite it in ES5 below, inside an IIFE
const order = { id: 2048, delivery: { city: 'Fès' } };
const getCity = o => o.delivery?.city ?? 'unknown city';
const fee = 2 ** 3 * 5;
console.log(`Order #${order.id} → ${getCity(order)} · fee ${fee} DH`);
console.log(`Order #${2049} → ${getCity({ id: 2049 })} · fee ${fee} DH`);

// TODO Task 4 — these 2 lines act like an old browser: arrays have no .at()
const realAt = Array.prototype.at;
delete Array.prototype.at;

// TODO Task 5
// 1.
// 2.
// 3.
// 4.
