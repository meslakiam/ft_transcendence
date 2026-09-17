# JS Section 10 — A Closer Look at Functions (Quick Revision)

> Sources: my `Section-10` script, instructor's `10-Functions/final/script.js`, `theory-lectures-v2.3.pdf`.

---

## Table of Contents

1. [Default Parameters](#1-default-parameters)
2. [Passing Arguments: Value vs Reference](#2-passing-arguments-value-vs-reference)
3. [First-Class & Higher-Order Functions](#3-first-class--higher-order-functions)
4. [Functions Accepting Callbacks](#4-functions-accepting-callbacks)
5. [Functions Returning Functions](#5-functions-returning-functions)
6. [call and apply](#6-call-and-apply)
7. [bind](#7-bind)
8. [Challenge #1 — Poll app](#8-challenge-1--poll-app)
9. [IIFE](#9-iife)
10. [Closures](#10-closures)
11. [More Closure Examples](#11-more-closure-examples)
12. [Challenge #2 — Closure thinking](#12-challenge-2--closure-thinking)
13. [Cheat Sheet](#13-cheat-sheet)

---

## 1. Default Parameters

ES6. Give parameters a default value used when the argument is **`undefined`** (missing).

```js
const bookings = [];

const createBooking = function (flightNum, numPassengers = 1, price = 199 * numPassengers) {
  // ES5 way: numPassengers = numPassengers || 1;  price = price || 199;

  const booking = { flightNum, numPassengers, price }; // enhanced literal
  console.log(booking);
  bookings.push(booking);
};

createBooking('LH123');              // { numPassengers: 1, price: 199 }
createBooking('LH123', 2, 800);      // { numPassengers: 2, price: 800 }
createBooking('LH123', 2);           // { numPassengers: 2, price: 398 }
createBooking('LH123', 5);           // price: 995

// skip a parameter: pass undefined explicitly → default kicks in
createBooking('LH123', undefined, 1000); // numPassengers: 1, price: 1000
```

- Defaults can be **any expression** and can use **previous** parameters (`price = 199 * numPassengers`) — order matters.
- You can't skip an argument by leaving it empty (`fn('a', , 3)` ❌) → pass `undefined`.

---

## 2. Passing Arguments: Value vs Reference

```js
const flight = 'LH234';                     // primitive
const jonas = { name: 'Jonas Schmedtmann', passport: 24739479284 }; // object

const checkIn = function (flightNum, passenger) {
  flightNum = 'LH999';                      // changes only the local copy
  passenger.name = 'Mr. ' + passenger.name; // changes the ORIGINAL object

  if (passenger.passport === 24739479284) alert('Checked in');
  else alert('Wrong passport!');
};

checkIn(flight, jonas);
console.log(flight); // LH234           ← unchanged
console.log(jonas);  // name: 'Mr. Jonas Schmedtmann' ← mutated

// passing is the same as:
// const flightNum = flight;   → copy of the value
// const passenger = jonas;    → copy of the reference (same object in heap)
```

Danger — two functions touching the same object:
```js
const newPassport = function (person) {
  person.passport = Math.trunc(Math.random() * 100000000000);
};
newPassport(jonas);   // mutates jonas
checkIn(flight, jonas); // "Wrong passport!" — the passport changed elsewhere
```

**Key rule:**
- Primitives → passed **by value** (a copy). Changes inside the function don't leak out.
- Objects → the **reference** (memory address) is passed by value. Changes inside the function **do** affect the original.
- ⚠️ JS has **no pass-by-reference**. Everything is pass-by-value; for objects that value *is* a reference. It only *feels* like pass-by-reference.

---

## 3. First-Class & Higher-Order Functions

**First-class functions** (a *feature* of the language):
- Functions are simply **values** — just another type of object.
- Store them in variables/properties, pass them as arguments, return them from functions, call methods on them (`fn.bind(...)`).

**Higher-order functions** (a *practice* made possible by first-class functions):
1. A function that **receives** another function as an argument → the passed function is the **callback** (called back later)
2. A function that **returns** a new function
3. Or both

```js
function test() { console.log('hello'); }
console.log(typeof test); // 'function' (functions are objects)
```

---

## 4. Functions Accepting Callbacks

```js
const oneWord = function (str) {
  return str.replace(/ /g, '').toLowerCase();
};

const upperFirstWord = function (str) {
  const [first, ...others] = str.split(' ');
  return [first.toUpperCase(), ...others].join(' ');
};

// higher-order function: receives a function (fn) and calls it
const transformer = function (str, fn) {
  console.log(`Original string: ${str}`);
  console.log(`Transformed string: ${fn(str)}`);
  console.log(`Transformed by: ${fn.name}`); // functions have properties → .name
};

transformer('JavaScript is the best!', upperFirstWord); // JAVASCRIPT is the best!
transformer('JavaScript is the best!', oneWord);        // javascriptisthebest!
// we pass the function VALUE, we do NOT call it: upperFirstWord, not upperFirstWord()

// JS uses callbacks all the time
const high5 = function () { console.log('👋'); };
document.body.addEventListener('click', high5);
['Jonas', 'Martha', 'Adam'].forEach(high5);
```

**Why callbacks?**
- Split code into small reusable parts
- **Abstraction**: `transformer` doesn't care *how* the string is transformed; it delegates that. Hides detail, lets us think at a higher level.

---

## 5. Functions Returning Functions

```js
const greet = function (greeting) {
  return function (name) {
    console.log(`${greeting} ${name}`);
  };
};

const greeterHey = greet('Hey'); // greeterHey is now a function
greeterHey('Jonas');   // Hey Jonas
greeterHey('Steven');  // Hey Steven

greet('Hello')('Jonas'); // call directly: Hello Jonas

// same with arrows (arrow returning an arrow)
const greetArr = greeting => name => console.log(`${greeting} ${name}`);
greetArr('Hi')('Jonas');
```

This works because of **closures** (section 10 below): the inner function still remembers `greeting` after `greet` has finished. Very useful in functional programming.

---

## 6. call and apply

Problem: a method copied out of its object loses `this`.

```js
const lufthansa = {
  airline: 'Lufthansa',
  iataCode: 'LH',
  bookings: [],
  book(flightNum, name) {
    console.log(`${name} booked a seat on ${this.airline} flight ${this.iataCode}${flightNum}`);
    this.bookings.push({ flight: `${this.iataCode}${flightNum}`, name });
  },
};
lufthansa.book(239, 'Jonas Schmedtmann');

const eurowings = { airline: 'Eurowings', iataCode: 'EW', bookings: [] };
const swiss = { airline: 'Swiss Air Lines', iataCode: 'LX', bookings: [] };

const book = lufthansa.book; // just a regular function now
// book(23, 'Sarah Williams'); // ❌ TypeError: this is undefined
```

**`call(thisArg, arg1, arg2, ...)`** → call the function and set `this` manually:
```js
book.call(eurowings, 23, 'Sarah Williams'); // this = eurowings
book.call(lufthansa, 239, 'Mary Cooper');
book.call(swiss, 583, 'Mary Cooper');
```

**`apply(thisArg, [argsArray])`** → same, but arguments come as an **array**:
```js
const flightData = [583, 'George Cooper'];
book.apply(swiss, flightData);

// modern JS: apply is rarely needed → use call + spread
book.call(swiss, ...flightData);
```

---

## 7. bind

`bind` does **not** call the function. It **returns a new function** with `this` permanently set (and optionally some arguments preset).

```js
const bookEW = book.bind(eurowings);
const bookLH = book.bind(lufthansa);
const bookLX = book.bind(swiss);

bookEW(23, 'Steven Williams'); // this = eurowings, no need to pass it each time

// preset arguments too → "partial application"
const bookEW23 = book.bind(eurowings, 23); // flightNum is fixed to 23
bookEW23('Jonas Schmedtmann');
bookEW23('Martha Cooper');
```

**With event listeners** — the classic use case:
```js
lufthansa.planes = 300;
lufthansa.buyPlane = function () {
  console.log(this);
  this.planes++;
  console.log(this.planes);
};

// ❌ in a handler, this = the DOM element (the button) → this.planes is NaN
document.querySelector('.buy').addEventListener('click', lufthansa.buyPlane);

// ✅ bind this to the object
document.querySelector('.buy').addEventListener('click', lufthansa.buyPlane.bind(lufthansa));
```

**Partial application** (preset args, don't care about `this` → pass `null`):
```js
const addTax = (rate, value) => value + value * rate;
console.log(addTax(0.1, 200)); // 220

const addVAT = addTax.bind(null, 0.23); // addVAT = value => value + value * 0.23
console.log(addVAT(100)); // 123
console.log(addVAT(23));  // 28.29

// same result with a function returning a function
const addTaxRate = function (rate) {
  return function (value) {
    return value + value * rate;
  };
};
const addVAT2 = addTaxRate(0.23);
console.log(addVAT2(100)); // 123
```

Preset argument order = parameter order, so put the argument you want to fix **first** in the parameter list.

| | `call` | `apply` | `bind` |
|---|---|---|---|
| calls the function? | ✅ now | ✅ now | ❌ returns new function |
| args | list | array | list (preset) |

---

## 8. Challenge #1 — Poll app

```js
const poll = {
  question: 'What is your favourite programming language?',
  options: ['0: JavaScript', '1: Python', '2: Rust', '3: C++'],
  answers: new Array(4).fill(0), // [0, 0, 0, 0]

  registerNewAnswer() {
    // 1.1 get answer
    const answer = Number(
      prompt(`${this.question}\n${this.options.join('\n')}\n(Write option number)`)
    );

    // 1.2 register (validate: is a number AND inside the array) → short circuit
    typeof answer === 'number' && answer < this.answers.length && this.answers[answer]++;

    // 4. display after each answer
    this.displayResults();
    this.displayResults('string');
  },

  // 3. type 'array' (default) or 'string'
  displayResults(type = 'array') {
    if (type === 'array') {
      console.log(this.answers);
    } else if (type === 'string') {
      console.log(`Poll results are ${this.answers.join(', ')}`);
    }
  },
};

// 2. on click → bind, otherwise this = button
document.querySelector('.poll').addEventListener('click', poll.registerNewAnswer.bind(poll));

// BONUS: call displayResults with a fake "this" that has only an answers property
poll.displayResults.call({ answers: [5, 2, 3] }, 'string');        // Poll results are 5, 2, 3
poll.displayResults.call({ answers: [1, 5, 3, 9, 6, 1] }, 'string');
poll.displayResults.call({ answers: [1, 5, 3, 9, 6, 1] });         // [1, 5, 3, 9, 6, 1]
```

---

## 9. IIFE

**Immediately Invoked Function Expression** — a function that runs **once** and disappears.

```js
// normal way: we could still call runOnce() again
const runOnce = function () { console.log('This will never run again'); };
runOnce();

// IIFE: wrap in ( ) so JS sees an expression, then call with ()
(function () {
  console.log('This will never run again');
  const isPrivate = 23; // encapsulated → not accessible outside
})();
// console.log(isPrivate); // ❌ ReferenceError

(() => console.log('This will ALSO never run again'))(); // arrow IIFE
```

**Why?** Data privacy / encapsulation — variables inside are hidden from the global scope (a "private" scope). Also good for code that runs one time only (e.g. async/await later).

Modern alternative: `let`/`const` are already block scoped, so a plain block does the same for data privacy:
```js
{
  const isPrivate = 23;  // ✅ hidden
  var notPrivate = 46;   // ❌ var ignores blocks
}
console.log(notPrivate); // 46
```

---

## 10. Closures

**Closure** = a function keeps access to the **variable environment (VE)** of the execution context in which it was **created**, even after that context is **gone** (popped off the stack).

```js
const secureBooking = function () {
  let passengerCount = 0; // "private" — only reachable through the returned function

  return function () {
    passengerCount++;
    console.log(`${passengerCount} passengers`);
  };
};

const booker = secureBooking(); // secureBooking runs, returns, its EC is popped off the stack

booker(); // 1 passengers  ← but passengerCount still exists and updates!
booker(); // 2 passengers
booker(); // 3 passengers

console.dir(booker); // → [[Scopes]] → Closure (secureBooking) { passengerCount: 3 }
```

**How it works (from the slides):**
1. `secureBooking()` runs → EC with `passengerCount = 0` on the call stack. The inner function is **born** inside this EC.
2. `secureBooking` returns → its EC pops off. Normally its VE would be garbage collected.
3. Because the inner function (`booker`) was created there, the VE is **kept in the heap** (not GC'd) and **attached to the function**.
4. `booker()` runs → its own EC is empty, `passengerCount` isn't there. But the closure gives it access → found in the closed-over VE. Closure has **priority over the scope chain**.

**Summary definitions (from formal to informal):**
- A closure is the closed-over VE of the EC in which a function was created, even after that EC is gone.
- A closure gives a function access to all the variables of its **parent function**, even after that parent has **returned**. The function keeps a reference to its outer scope, which preserves the scope chain through time.
- A closure makes sure a function doesn't lose connection to the variables that existed at its **birth place**.
- A closure is like a **backpack** a function carries everywhere, containing all the variables from the environment where it was created.

☝ We don't create closures manually — it happens **automatically**. We can't access the closed-over variables explicitly; a closure is not a tangible object (only visible via `console.dir` → `[[Scopes]]`).

---

## 11. More Closure Examples

Closures don't need a function returned from a function. Any function created in a scope closes over it.

**Example 1 — reassigning a global function variable:**
```js
let f;

const g = function () {
  const a = 23;
  f = function () { console.log(a * 2); }; // f created inside g → closes over a
};

const h = function () {
  const b = 777;
  f = function () { console.log(b * 2); }; // f re-created inside h → closes over b
};

g();
f();            // 46  → f has access to a even though g finished
console.dir(f); // Closure (g) { a: 23 }

h();
f();            // 1554 → old closure is gone, new one has b
console.dir(f); // Closure (h) { b: 777 }
```

**Example 2 — timer callback:**
```js
const boardPassengers = function (n, wait) {
  const perGroup = n / 3;

  setTimeout(function () {                 // runs AFTER boardPassengers has returned
    console.log(`We are now boarding all ${n} passengers`);
    console.log(`There are 3 groups, each with ${perGroup} passengers`);
  }, wait * 1000);

  console.log(`Will start boarding in ${wait} seconds`);
};

const perGroup = 1000; // global — ignored, closure wins over scope chain
boardPassengers(180, 3);
// Will start boarding in 3 seconds
// (3s later) We are now boarding all 180 passengers / 3 groups, each with 60 passengers
```

`setTimeout(callback, ms)` — runs the callback once after `ms` milliseconds; the code after it keeps running immediately.

---

## 12. Challenge #2 — Closure thinking

```js
(function () {
  const header = document.querySelector('h1');
  header.style.color = 'red';

  document.querySelector('body').addEventListener('click', function () {
    header.style.color = 'blue';
  });
})();
```

**Why it works:** the IIFE runs once and its EC is gone. But the click handler was *created* inside it, so it carries `header` in its closure backpack. Whenever the body is clicked (much later), the handler still finds `header` — no need to select the `h1` again.

---

## 13. Cheat Sheet

```js
// DEFAULT PARAMS
function f(a, b = 1, c = a * b) {}   // any expression, can use earlier params
f('x', undefined, 5)                 // skip → pass undefined

// PASSING ARGS
primitives → copy of value        (function can't change original)
objects    → copy of REFERENCE    (function CAN mutate original)
JS = always pass-by-value (the value of an object is its reference)

// FIRST-CLASS = functions are values → HIGHER-ORDER = fn that takes/returns a fn
fn.name            // property on a function
hof(str, callback) // pass the fn, don't call it: callback, not callback()
const outer = a => b => a + b;   outer(1)(2)

// SET this MANUALLY
fn.call(obj, a, b)        // call now, this = obj
fn.apply(obj, [a, b])     // call now, args as array  (≈ fn.call(obj, ...arr))
fn.bind(obj)              // returns NEW fn with this = obj  (don't call)
fn.bind(obj, a)           // + preset args = partial application
fn.bind(null, a)          // partial application, this not needed
el.addEventListener('click', obj.method.bind(obj)); // else this = el

// IIFE — run once, private scope
(function () { ... })();
(() => ...)();
{ const x = 1; }          // block also gives privacy (let/const)

// CLOSURE
// inner fn remembers the variables of the scope where it was CREATED,
// even after that scope's function returned. Automatic. Priority over scope chain.
console.dir(fn) → [[Scopes]] → Closure

// TIMER
setTimeout(() => {...}, ms);
```
