# JS Section 12 — Numbers, Dates, Intl & Timers (Bankist) (Quick Revision)

> Sources: my `Section-12/script2.js`, instructor's `12-Numbers-Dates-Timers-Bankist/final/script.js`.

---

## Table of Contents

1. [Converting & Checking Numbers](#1-converting--checking-numbers)
2. [Math & Rounding](#2-math--rounding)
3. [Remainder Operator (%)](#3-remainder-operator-)
4. [Numeric Separators](#4-numeric-separators)
5. [BigInt](#5-bigint)
6. [Creating Dates](#6-creating-dates)
7. [Bankist: Adding Dates](#7-bankist-adding-dates)
8. [Operations with Dates](#8-operations-with-dates)
9. [Internationalizing Dates (Intl)](#9-internationalizing-dates-intl)
10. [Internationalizing Numbers (Intl)](#10-internationalizing-numbers-intl)
11. [Timers: setTimeout & setInterval](#11-timers-settimeout--setinterval)
12. [Bankist: Logout Timer](#12-bankist-logout-timer)
13. [Cheat Sheet](#13-cheat-sheet)

---

## 1. Converting & Checking Numbers

In JS **all numbers are floating point** (64-bit binary). No separate int / float.

```js
console.log(23 === 23.0);   // true

// binary can't represent some decimals exactly (like 1/3 in base 10)
console.log(0.1 + 0.2);         // 0.30000000000000004
console.log(0.1 + 0.2 === 0.3); // false  → don't do precise financial math in JS

// conversion
Number('23');   // 23
+'23';          // 23  → unary + coerces to number (shorter, used a lot)

// parsing → reads the number at the START of a string, ignores the rest
Number.parseInt('30px', 10);    // 30   (2nd arg = radix/base, always pass 10)
Number.parseInt('e23', 10);     // NaN  (must start with a number)
Number.parseInt('  2.5rem  ');  // 2    (integer only)
Number.parseFloat('  2.5rem  ');// 2.5  ✅ use this for CSS values
// parseInt / parseFloat also exist as globals, but Number.parseFloat is the modern way

// check if a value is NaN
Number.isNaN(20);      // false
Number.isNaN('20');    // false (it's a string, not NaN)
Number.isNaN(+'20X');  // true
Number.isNaN(23 / 0);  // false → Infinity is not NaN

// ✅ BEST way to check "is this a real number?"
Number.isFinite(20);      // true
Number.isFinite('20');    // false
Number.isFinite(+'20X');  // false
Number.isFinite(23 / 0);  // false (Infinity)

Number.isInteger(23);     // true
Number.isInteger(23.0);   // true
Number.isInteger(23 / 0); // false
```

---

## 2. Math & Rounding

```js
Math.sqrt(25);      // 5
25 ** (1 / 2);      // 5   (same)
8 ** (1 / 3);       // 2   (cubic root — only way)

Math.max(5, 18, 23, 11, 2);     // 23
Math.max(5, 18, '23', 11, 2);   // 23  (does coercion)
Math.max(5, 18, '23px', 11, 2); // NaN (no parsing)
Math.min(5, 18, 23, 11, 2);     // 2

Math.PI * Number.parseFloat('10px') ** 2; // area of a circle with 10px radius

// random int between min and max (inclusive)
Math.trunc(Math.random() * 6) + 1;  // dice 1..6
const randomInt = (min, max) => Math.floor(Math.random() * (max - min + 1)) + min;
// Math.random() → 0...1 → * (max-min+1) → 0...(max-min+1) → floor → 0...(max-min) → + min → min...max

// rounding integers (all do type coercion)
Math.round(23.3);   // 23   nearest
Math.round(23.9);   // 24
Math.ceil(23.3);    // 24   up
Math.floor(23.3);   // 23   down
Math.floor('23.9'); // 23
Math.trunc(23.3);   // 23   cut decimals

// trunc vs floor with NEGATIVES
Math.trunc(-23.3);  // -23
Math.floor(-23.3);  // -24  → floor is safer for the randomInt function

// rounding decimals → toFixed returns a STRING
(2.7).toFixed(0);      // '3'
(2.7).toFixed(3);      // '2.700'
(2.345).toFixed(2);    // '2.35'
+(2.345).toFixed(2);   // 2.35  (number)
```

> `(2.7).toFixed()` — the parentheses are needed because a number primitive gets boxed into a `Number` object to call methods (same as strings).

---

## 3. Remainder Operator (%)

Returns the **remainder** of a division.

```js
5 % 2;  // 1   (5 = 2 * 2 + 1)
8 % 3;  // 2   (8 = 2 * 3 + 2)
6 % 2;  // 0   → even
7 % 2;  // 1   → odd

const isEven = n => n % 2 === 0;
isEven(8);   // true
isEven(23);  // false

// "every Nth" pattern — color every 2nd / 3rd row
labelBalance.addEventListener('click', function () {
  [...document.querySelectorAll('.movements__row')].forEach(function (row, i) {
    if (i % 2 === 0) row.style.backgroundColor = 'orangered'; // 0, 2, 4, 6
    if (i % 3 === 0) row.style.backgroundColor = 'blue';      // 0, 3, 6, 9
  });
});
```

---

## 4. Numeric Separators

ES2021. Use `_` inside number literals to make them readable. The engine ignores it.

```js
const diameter = 287_460_000_000; // 287460000000
const price = 345_99;             // 34599  (meaning is up to you)
const transferFee1 = 15_00;       // 1500
const transferFee2 = 1_500;       // 1500  (same number)

// rules: only between digits — not at start/end, not next to the dot, not two in a row
// const PI = 3._1415; ❌   const x = _1000; ❌   const y = 1__000; ❌

// ⚠️ does NOT work in strings → conversion fails
Number('230_000');    // NaN
parseInt('230_000');  // 230
```

---

## 5. BigInt

ES2020. Numbers are 64-bit, but only 53 bits store digits → max safe integer is `2 ** 53 - 1`.

```js
console.log(2 ** 53 - 1);               // 9007199254740991
console.log(Number.MAX_SAFE_INTEGER);   // same
console.log(2 ** 53 + 1);               // 9007199254740992 ← WRONG (precision lost)

// BigInt: add n at the end, or use BigInt()
console.log(4838430248342043823408394839483204n);
console.log(BigInt(48384302)); // use only with small numbers (must fit a Number first)

// operations work the same
10000n + 10000n;
36286372637263726376237263726372632n * 10000000n;
// Math.sqrt(16n); ❌ Math methods don't work

// ❌ cannot mix BigInt and Number
const huge = 20289830237283728378237n;
const num = 23;
// huge * num;         // TypeError
huge * BigInt(num);    // ✅

// exceptions: comparison and string concat work
20n > 15;      // true
20n === 20;    // false (different types)
20n == '20';   // true  (loose → coercion)
typeof 20n;    // 'bigint'
huge + ' is REALLY big!!!'; // '20289830237283728378237 is REALLY big!!!'

// division cuts the decimal part
11n / 3n;  // 3n
10 / 3;    // 3.333...
```

---

## 6. Creating Dates

4 ways to create a date — `new Date()` always.

```js
const now = new Date();                          // current date & time
new Date('Aug 02 2020 18:05:41');                // parse a string (unreliable, avoid)
new Date('December 24, 2015');
new Date(account1.movementsDates[0]);            // ISO string from an API ✅ safe: '2019-11-18T21:31:17.178Z'
new Date(2037, 10, 19, 15, 23, 5);               // year, month(0-based!), day, h, m, s → Nov 19 2037
new Date(2037, 10, 31);                          // Nov has 30 days → autocorrects to Dec 1
new Date(0);                                     // Jan 1 1970 (Unix epoch)
new Date(3 * 24 * 60 * 60 * 1000);               // 3 days after epoch  → timestamp in ms
```

**Working with dates (getters / setters):**

```js
const future = new Date(2037, 10, 19, 15, 23);
future.getFullYear();  // 2037   (never use getYear)
future.getMonth();     // 10     → 0-based → November
future.getDate();      // 19     → day of the month
future.getDay();       // 4      → day of the WEEK (0 = Sunday)
future.getHours();     // 15
future.getMinutes();   // 23
future.getSeconds();   // 0
future.toISOString();  // '2037-11-19T15:23:00.000Z'  (international standard)
future.getTime();      // 2142256980000 → timestamp: ms since Jan 1 1970

new Date(2142256980000); // back from a timestamp
Date.now();              // current timestamp

future.setFullYear(2040); // setters exist for every getter (setMonth, setDate, ...) and autocorrect
```

⚠️ Month is **0-based**, `getDate()` = day of month, `getDay()` = weekday.

---

## 7. Bankist: Adding Dates

The account data now has `movementsDates` (ISO strings), `currency`, `locale`.

```js
// keep movement + date together so sorting doesn't break the pairing
const displayMovements = function (acc, sort = false) {
  containerMovements.innerHTML = '';

  const combinedMovsDates = acc.movements.map((mov, i) => ({
    movement: mov,
    movementDate: acc.movementsDates.at(i),
  }));

  if (sort) combinedMovsDates.sort((a, b) => a.movement - b.movement);

  combinedMovsDates.forEach(function (obj, i) {
    const { movement, movementDate } = obj;
    const type = movement > 0 ? 'deposit' : 'withdrawal';

    const date = new Date(movementDate);
    const displayDate = formatMovementDate(date, acc.locale);
    const formattedMov = formatCur(movement, acc.locale, acc.currency);

    const html = `
      <div class="movements__row">
        <div class="movements__type movements__type--${type}">${i + 1} ${type}</div>
        <div class="movements__date">${displayDate}</div>
        <div class="movements__value">${formattedMov}</div>
      </div>`;
    containerMovements.insertAdjacentHTML('afterbegin', html);
  });
};

// on transfer / loan → also push the date
currentAccount.movementsDates.push(new Date().toISOString());
receiverAcc.movementsDates.push(new Date().toISOString());

// manual formatting (before Intl) — padStart for leading zeros
const day = `${now.getDate()}`.padStart(2, 0);
const month = `${now.getMonth() + 1}`.padStart(2, 0);
const year = now.getFullYear();
const hour = `${now.getHours()}`.padStart(2, 0);
const min = `${now.getMinutes()}`.padStart(2, 0);
labelDate.textContent = `${day}/${month}/${year}, ${hour}:${min}`; // 17/09/2026, 10:04
```

Useful trick while developing: fake a logged-in user so you don't log in on every reload.
```js
// currentAccount = account1;  updateUI(currentAccount);  containerApp.style.opacity = 100;
```

---

## 8. Operations with Dates

Converting a date to a number gives its **timestamp** (ms) → we can subtract dates.

```js
const future = new Date(2037, 10, 19, 15, 23);
console.log(+future); // 2142256980000

// days between two dates: ms → /1000 (s) → /60 (min) → /60 (h) → /24 (days)
const calcDaysPassed = (date1, date2) => Math.abs(date2 - date1) / (1000 * 60 * 60 * 24);
calcDaysPassed(new Date(2037, 3, 4), new Date(2037, 3, 14)); // 10
// Math.round(...) if the dates include hours/minutes
```

My helpers: `secToMs = s => s * 1000`, `minToMs`, `hourToMs`, `dayToMs = d => d * 24 * 60 * 60 * 1000`; add days with `new Date(now.getTime() + dayToMs(4))`.

**Bankist — relative dates:**
```js
const formatMovementDate = function (date, locale) {
  const calcDaysPassed = (date1, date2) => Math.round(Math.abs(date2 - date1) / (1000 * 60 * 60 * 24));
  const daysPassed = calcDaysPassed(new Date(), date);

  if (daysPassed === 0) return 'Today';
  if (daysPassed === 1) return 'Yesterday';
  if (daysPassed <= 7) return `${daysPassed} days ago`;
  return new Intl.DateTimeFormat(locale).format(date);
};
```

For complex date math (time zones, DST, etc.) use a library like **date-fns** or **moment.js**.

---

## 9. Internationalizing Dates (Intl)

**Intl** = the internationalization API. Formats dates/numbers for any language + country (a **locale** = `language-COUNTRY`, e.g. `en-US`, `pt-PT`, `de-DE`, `ar-SY`). Locale codes: search "ISO language code table" (lingoes.net).

```js
const now = new Date();

new Intl.DateTimeFormat('en-US').format(now);   // 9/17/2026
new Intl.DateTimeFormat('pt-PT').format(now);   // 17/09/2026

// options object customizes the output
const options = {
  hour: 'numeric',
  minute: 'numeric',
  day: 'numeric',    // 'numeric' | '2-digit'
  month: 'numeric',  // 'numeric' | '2-digit' | 'long' | 'short' | 'narrow'
  year: 'numeric',   // 'numeric' | '2-digit'
  // weekday: 'long', // 'long' | 'short' | 'narrow'
};
labelDate.textContent = new Intl.DateTimeFormat(currentAccount.locale, options).format(now);
// pt-PT → 17/09/2026, 10:04     en-US → 9/17/2026, 10:04 AM

// get the locale from the browser
const locale = navigator.language; // e.g. 'en-US'
```

---

## 10. Internationalizing Numbers (Intl)

```js
const num = 3884764.23;

const options = {
  style: 'currency',      // 'decimal' (default) | 'percent' | 'currency' | 'unit'
  unit: 'celsius',        // when style = 'unit' → 'mile-per-hour', 'celsius', ...
  currency: 'EUR',        // when style = 'currency' — REQUIRED, not derived from the locale
  // useGrouping: false,  // no thousand separators
};

new Intl.NumberFormat('en-US', options).format(num); // €3,884,764.23
new Intl.NumberFormat('de-DE', options).format(num); // 3.884.764,23 €
new Intl.NumberFormat('ar-SY', options).format(num); // ٣٬٨٨٤٬٧٦٤٫٢٣ €
new Intl.NumberFormat(navigator.language, options).format(num);
```

**Bankist helper:**
```js
const formatCur = function (value, locale, currency) {
  return new Intl.NumberFormat(locale, { style: 'currency', currency: currency }).format(value);
};
labelBalance.textContent = formatCur(acc.balance, acc.locale, acc.currency);
// same in calcDisplaySummary and displayMovements
```

---

## 11. Timers: setTimeout & setInterval

**`setTimeout(callback, ms, ...args)`** → runs the callback **once** after `ms`. Code after it does **not** wait (asynchronous).

```js
const ingredients = ['olives', 'spinach'];

const pizzaTimer = setTimeout(
  (ing1, ing2) => console.log(`Here is your pizza with ${ing1} and ${ing2} 🍕`),
  3000,
  ...ingredients            // extra args are passed to the callback
);
console.log('Waiting...'); // printed FIRST

// cancel before it fires → clearTimeout(timerId)
if (ingredients.includes('spinach')) clearTimeout(pizzaTimer);
```

**`setInterval(callback, ms)`** → runs the callback **every** `ms` until cleared with `clearInterval(id)`.

```js
setInterval(function () {
  const now = new Date();
  console.log(`${now.getHours()}:${now.getMinutes()}:${now.getSeconds()}`);
}, 1000); // a clock
```

Bankist: the loan is approved after a delay to simulate a bank check:
```js
btnLoan.addEventListener('click', function (e) {
  e.preventDefault();
  const amount = Math.floor(inputLoanAmount.value); // round down (floor coerces the string)

  if (amount > 0 && currentAccount.movements.some(mov => mov >= amount * 0.1)) {
    setTimeout(function () {
      currentAccount.movements.push(amount);
      currentAccount.movementsDates.push(new Date().toISOString());
      updateUI(currentAccount);
      clearInterval(timer);
      timer = startLogOutTimer();
    }, 2500);
  }
  inputLoanAmount.value = '';
});
```

---

## 12. Bankist: Logout Timer

Count down from 2 min; log out at 0; reset on every user action; only one timer alive when switching accounts.

```js
const startLogOutTimer = function () {
  const tick = function () {
    const min = String(Math.trunc(time / 60)).padStart(2, 0);
    const sec = String(time % 60).padStart(2, 0);

    labelTimer.textContent = `${min}:${sec}`;

    if (time === 0) {
      clearInterval(timer);
      labelWelcome.textContent = 'Log in to get started';
      containerApp.style.opacity = 0;
    }

    time--; // decrease AFTER the check, so 00:00 is displayed
  };

  let time = 120; // seconds

  tick();                                 // call once now (setInterval waits 1s before the first call)
  const timer = setInterval(tick, 1000);
  return timer;                           // so the caller can clear it
};

// in the login handler
let currentAccount, timer;
if (timer) clearInterval(timer);   // kill the previous user's timer
timer = startLogOutTimer();

// in transfer & loan → reset
clearInterval(timer);
timer = startLogOutTimer();
```

Why `tick` is a separate function: `setInterval` only starts after the first interval, so we call `tick()` immediately, then hand the same function to `setInterval`.

---

## 13. Cheat Sheet

```js
// NUMBERS
0.1 + 0.2 !== 0.3                  // binary floating point
+'23'  Number('23')                // convert
Number.parseFloat('2.5rem')        // 2.5   parseInt('30px', 10) → 30
Number.isFinite(x)                 // ✅ is a real number?
Number.isNaN(x)  Number.isInteger(x)
1_000_000                          // separator (not in strings)
123n  BigInt(123)                  // bigint; can't mix with Number, no Math

// MATH
Math.sqrt  Math.max(...arr)  Math.min  Math.PI  Math.random()
Math.round  Math.ceil  Math.floor  Math.trunc     (floor ≠ trunc for negatives)
(2.345).toFixed(2) → '2.35' (string)  +(...) → number
n % 2 === 0  → even
const randomInt = (min, max) => Math.floor(Math.random() * (max - min + 1)) + min;

// DATES
new Date()  new Date(isoString)  new Date(y, m0, d, h, min, s)  new Date(ms)
d.getFullYear() .getMonth() (0-11) .getDate() (1-31) .getDay() (0=Sun) .getHours() ...
d.toISOString()  d.getTime()  +d  Date.now()  d.setFullYear(y)
(date2 - date1) / (1000 * 60 * 60 * 24)   → days

// INTL
new Intl.DateTimeFormat(locale, { day, month, year, hour, minute, weekday }).format(date)
new Intl.NumberFormat(locale, { style: 'currency', currency: 'EUR' }).format(num)
navigator.language

// TIMERS (async)
const id = setTimeout(fn, ms, ...args);  clearTimeout(id);
const id = setInterval(fn, ms);          clearInterval(id);
```
