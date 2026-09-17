# JS Section 03 — Fundamentals Part 2 (Quick Revision)

> Sources: my `Section 03` code, instructor's `02-Fundamentals-Part-2/final/script.js`, `section-03-summary.pdf`, `theory-lectures-v2.3.pdf`.

---

## Table of Contents

1. [Strict Mode](#1-strict-mode)
2. [Functions](#2-functions)
3. [Function Declarations vs Expressions](#3-function-declarations-vs-expressions)
4. [Arrow Functions](#4-arrow-functions)
5. [Functions Calling Other Functions](#5-functions-calling-other-functions)
6. [Reviewing Functions](#6-reviewing-functions)
7. [Challenge #1 — Gymnastics (functions)](#7-challenge-1--gymnastics-functions)
8. [Arrays](#8-arrays)
9. [Basic Array Methods](#9-basic-array-methods)
10. [Challenge #2 — Tips with arrays](#10-challenge-2--tips-with-arrays)
11. [Objects](#11-objects)
12. [Dot vs Bracket Notation](#12-dot-vs-bracket-notation)
13. [Object Methods & this](#13-object-methods--this)
14. [Challenge #3 — BMI with objects](#14-challenge-3--bmi-with-objects)
15. [for Loop](#15-for-loop)
16. [Looping Arrays, break & continue](#16-looping-arrays-break--continue)
17. [Looping Backwards & Nested Loops](#17-looping-backwards--nested-loops)
18. [while Loop](#18-while-loop)
19. [Challenge #4 — Tips with loops](#19-challenge-4--tips-with-loops)
20. [Cheat Sheet](#20-cheat-sheet)

---

## 1. Strict Mode

Put `'use strict';` as the **first line** of the file (only comments may come before). It makes JS throw **visible errors** instead of failing silently.

```js
'use strict';

let hasDriversLicense = false;
const passTest = true;

if (passTest) hasDriverLicense = true; // typo (missing 's')
// without strict: silently creates a global var → bug is hidden
// with strict:    ReferenceError: hasDriverLicense is not defined

if (hasDriversLicense) console.log('I can drive :D');

// strict mode also reserves future keywords:
// const interface = 'Audio'; // SyntaxError
// const private = 534;       // SyntaxError
```

---

## 2. Functions

A function = a reusable piece of code. Follows **DRY** (Don't Repeat Yourself).

```js
function logger() {
  console.log('My name is Jonas');
}
logger(); // calling / running / invoking
logger();
```

**Anatomy:**
```js
//        name         parameters (placeholders, like local variables)
function fruitProcessor(apples, oranges) {
  const juice = `Juice with ${apples} apples and ${oranges} oranges.`; // body
  return juice; // output a value AND exit the function
}

//  variable saves output     arguments (actual values)
const appleJuice = fruitProcessor(5, 0);
console.log(appleJuice); // Juice with 5 apples and 0 oranges.
```

- **Parameters** = names in the definition (`apples`, `oranges`)
- **Arguments** = real values passed when calling (`5`, `0`)
- `return` ends the function immediately — code after it never runs
- A function with no `return` returns `undefined`
- Built-in functions work the same way: `Number('23')`

---

## 3. Function Declarations vs Expressions

```js
// Function DECLARATION
function calcAge1(birthYear) {
  return 2037 - birthYear;
}
const age1 = calcAge1(1991);

// Function EXPRESSION (a function value stored in a variable — an anonymous function)
const calcAge2 = function (birthYear) {
  return 2037 - birthYear;
};
const age2 = calcAge2(1991);

console.log(age1, age2); // 46 46
```

**Difference:** declarations are **hoisted** → can be called *before* they are defined. Expressions cannot.

```js
console.log(calcAge1(1991)); // ✅ works (declaration)

// console.log(calcAge2(1991)); // ❌ ReferenceError: Cannot access before initialization
const calcAge2 = function (birthYear) { return 2037 - birthYear; };
```

> In JS, **functions are values** (like numbers or strings). That's why we can store them in variables.

---

## 4. Arrow Functions

ES6 short form of a function expression. Best for quick one-liners.

```js
// 1 param, 1 line → no ( ), no { }, implicit return
const calcAge3 = birthYear => 2037 - birthYear;
console.log(calcAge3(1991)); // 46

// many params or many lines → ( ) and { } and explicit return
const yearsUntilRetirement = (birthYear, firstName) => {
  const age = 2037 - birthYear;
  const retirement = 65 - age;
  return `${firstName} retires in ${retirement} years`;
};
console.log(yearsUntilRetirement(1991, 'Jonas')); // Jonas retires in 19 years
console.log(yearsUntilRetirement(1980, 'Bob'));   // Bob retires in 8 years
```

| Form | Syntax |
|---|---|
| 0 params | `() => expr` |
| 1 param | `x => expr` |
| 2+ params | `(a, b) => expr` |
| multi-line | `(a, b) => { ...; return value; }` |

⚠️ Arrow functions have **no own `this` keyword** (important later, Section 08).

---

## 5. Functions Calling Other Functions

Break a big problem into small reusable functions. Data flows: args → inner function → return → outer function → return.

```js
function cutFruitPieces(fruit) {
  return fruit * 4;
}

function fruitProcessor(apples, oranges) {
  const applePieces = cutFruitPieces(apples);   // 2 → 8
  const orangePieces = cutFruitPieces(oranges); // 3 → 12
  return `Juice with ${applePieces} pieces of apple and ${orangePieces} pieces of orange.`;
}
console.log(fruitProcessor(2, 3));
```

If the cutting rule changes (e.g. 3 pieces instead of 4) we change it in **one** place only.

---

## 6. Reviewing Functions

**3 ways to write a function** — all do the same job: receive input → transform → output.

| Type | Key point |
|---|---|
| Declaration | Can be used before it's declared (hoisting) |
| Expression | A function value stored in a variable |
| Arrow | Short one-liners, no `this` |

```js
const calcAge = function (birthYear) {
  return 2037 - birthYear;
};

const yearsUntilRetirement = function (birthYear, firstName) {
  const age = calcAge(birthYear);
  const retirement = 65 - age;

  if (retirement > 0) {
    console.log(`${firstName} retires in ${retirement} years`);
    return retirement;
  } else {
    console.log(`${firstName} has already retired 🎉`);
    return -1;
  }
};

console.log(yearsUntilRetirement(1991, 'Jonas')); // 19
console.log(yearsUntilRetirement(1950, 'Mike'));  // -1
```

Points to remember:
- Parameters are **local** to the function — same names in different functions don't clash
- `return` exits at once; different branches can return different values
- Returning `-1` is a common way to signal "no valid result"

---

## 7. Challenge #1 — Gymnastics (functions)

> Team wins only with at least **double** the other team's average. `calcAverage` (arrow), `checkWinner(avgDolphins, avgKoalas)` logs e.g. "Koalas win (30 vs. 13)". Ignore draws.
> Data 1: D 44,23,71 / K 65,54,49. Data 2: D 85,54,41 / K 23,34,27.

```js
const calcAverage = (a, b, c) => (a + b + c) / 3;

const checkWinner = function (avgDolphins, avgKoalas) {
  if (avgDolphins >= 2 * avgKoalas) {
    console.log(`Dolphins win 🏆 (${avgDolphins} vs. ${avgKoalas})`);
  } else if (avgKoalas >= 2 * avgDolphins) {
    console.log(`Koalas win 🏆 (${avgKoalas} vs. ${avgDolphins})`);
  } else {
    console.log('No team wins...');
  }
};

let scoreDolphins = calcAverage(44, 23, 71); // 46
let scoreKoalas = calcAverage(65, 54, 49);   // 56
checkWinner(scoreDolphins, scoreKoalas);     // No team wins...

scoreDolphins = calcAverage(85, 54, 41);     // 60
scoreKoalas = calcAverage(23, 34, 27);       // 28
checkWinner(scoreDolphins, scoreKoalas);     // Dolphins win 🏆 (60 vs. 28)
```

---

## 8. Arrays

A data structure to hold **many values** in one variable. Ordered, **zero-based** index.

```js
// instead of friend1, friend2, friend3 ...
const friends = ['Michael', 'Steven', 'Peter']; // literal syntax (preferred)
const years = new Array(1991, 1984, 2008, 2020); // constructor syntax

console.log(friends[0]);  // Michael
console.log(friends[2]);  // Peter
console.log(friends.length);              // 3  (property, not a method → no ())
console.log(friends[friends.length - 1]); // Peter (last element)

// const array CAN be mutated (change elements) — only reassigning is forbidden
friends[2] = 'Jay';
console.log(friends); // ['Michael', 'Steven', 'Jay']
// friends = ['Bob', 'Alice']; // ❌ TypeError

// any type inside, even expressions and other arrays
const firstName = 'Jonas';
const jonas = [firstName, 'Schmedtmann', 2037 - 1991, 'teacher', friends];
```

Using arrays with functions:
```js
const calcAge = function (birthYear) { return 2037 - birthYear; };
const years = [1990, 1967, 2002, 2010, 2018];

// function calls can be used directly as array values
const ages = [calcAge(years[0]), calcAge(years[1]), calcAge(years[years.length - 1])];
console.log(ages); // [47, 70, 19]
```

Why `const` arrays can change: an array is an **object**, and only primitives are immutable (details in Section 08).

---

## 9. Basic Array Methods

| Method | Does | Returns |
|---|---|---|
| `push(x)` | add to **end** | new length |
| `unshift(x)` | add to **start** | new length |
| `pop()` | remove **last** | removed element |
| `shift()` | remove **first** | removed element |
| `indexOf(x)` | position of x | index or `-1` |
| `includes(x)` | is x inside? (ES6, strict `===`) | `true`/`false` |

```js
const friends = ['Michael', 'Steven', 'Peter'];

const newLength = friends.push('Jay'); // ['Michael','Steven','Peter','Jay']
console.log(newLength);                // 4

friends.unshift('John');               // ['John','Michael','Steven','Peter','Jay']

friends.pop();                         // removes 'Jay'
const popped = friends.pop();          // removes 'Peter'
console.log(popped);                   // Peter

friends.shift();                       // removes 'John' → ['Michael','Steven']

console.log(friends.indexOf('Steven')); // 1
console.log(friends.indexOf('Bob'));    // -1

friends.push(23);
console.log(friends.includes('Steven')); // true
console.log(friends.includes('Bob'));    // false
console.log(friends.includes(23));       // true
console.log(friends.includes('23'));     // false (no type coercion)

if (friends.includes('Steven')) console.log('You have a friend called Steven');
```

---

## 10. Challenge #2 — Tips with arrays

> `calcTip(bill)` → 15% if bill in [50, 300], else 20%. Arrays `bills`, `tips`, `totals`. Data: 125, 555, 44.

```js
const calcTip = bill => (bill >= 50 && bill <= 300 ? bill * 0.15 : bill * 0.2);

const bills = [125, 555, 44];
const tips = [calcTip(bills[0]), calcTip(bills[1]), calcTip(bills[2])];
const totals = [bills[0] + tips[0], bills[1] + tips[1], bills[2] + tips[2]];

console.log(bills, tips, totals);
// [125, 555, 44] [18.75, 111, 8.8] [143.75, 666, 52.8]
```

---

## 11. Objects

Arrays = ordered data accessed by **position**. Objects = **key: value** pairs accessed by **name**. Order does not matter.

```js
// array — must remember which index means what
const jonasArray = ['Jonas', 'Schmedtmann', 2037 - 1991, 'teacher', ['Michael', 'Peter', 'Steven']];

// object literal syntax
const jonas = {
  firstName: 'Jonas',
  lastName: 'Schmedtmann',
  age: 2037 - 1991,
  job: 'teacher',
  friends: ['Michael', 'Peter', 'Steven'],
};
```

Keys = **properties**. Values can be any type (strings, numbers, arrays, other objects, functions).

---

## 12. Dot vs Bracket Notation

```js
console.log(jonas.lastName);    // dot     → Schmedtmann
console.log(jonas['lastName']); // bracket → Schmedtmann

// bracket accepts ANY expression → build the key dynamically
const nameKey = 'Name';
console.log(jonas['first' + nameKey]); // Jonas
console.log(jonas['last' + nameKey]);  // Schmedtmann
// console.log(jonas.'last' + nameKey); // ❌ syntax error

// key only known at runtime → must use brackets
const interestedIn = prompt('What do you want to know about Jonas? Choose between firstName, lastName, age, job, and friends');

if (jonas[interestedIn]) {          // undefined is falsy
  console.log(jonas[interestedIn]);
} else {
  console.log('Wrong request!');
}

// add new properties (both ways)
jonas.location = 'Portugal';
jonas['twitter'] = '@jonasschmedtman';

// mini-challenge
console.log(`${jonas.firstName} has ${jonas.friends.length} friends, and his best friend is called ${jonas.friends[0]}`);
```

**Rule:** use dot when you know the key name; use brackets when the key is computed or comes from a variable. Accessing a missing property gives `undefined` (no error).

---

## 13. Object Methods & this

A function stored as a property is a **method**. Inside a method, `this` = the object that **calls** the method.

```js
const jonas = {
  firstName: 'Jonas',
  lastName: 'Schmedtmann',
  birthYear: 1991,
  job: 'teacher',
  friends: ['Michael', 'Peter', 'Steven'],
  hasDriversLicense: true,

  // bad: duplicates data → calcAge(birthYear) { return 2037 - birthYear; }
  // good: read from the object with `this`
  calcAge: function () {
    this.age = 2037 - this.birthYear; // compute once, store as new property
    return this.age;
  },

  getSummary: function () {
    return `${this.firstName} is a ${this.calcAge()}-year old ${this.job}, and he has ${
      this.hasDriversLicense ? 'a' : 'no'
    } driver's license.`;
  },
};

console.log(jonas.calcAge());    // 46
console.log(jonas['calcAge']()); // 46 (bracket works too)
console.log(jonas.age);          // 46 — property now exists
console.log(jonas.getSummary()); // Jonas is a 46-year old teacher, and he has a driver's license.
```

- ES6 shorthand: `calcAge() { ... }` is the same as `calcAge: function () { ... }`
- Store a computed value on the object (`this.age = ...`) so it's not recalculated each time
- Arrays are objects too → `push`, `pop`, ... are **methods** of the array

My variant with a cache check:
```js
calcAge: function () {
  if (this.age === undefined) this.age = new Date().getFullYear() - this.birthYear;
  return this.age;
}
```

---

## 14. Challenge #3 — BMI with objects

> Objects `mark` and `john` (fullName, mass, height) with method `calcBMI` that stores **and** returns the BMI. Log who is higher: "John Smith's BMI (28.3) is higher than Mark Miller's (23.9)!"
> Data: Mark 78 kg / 1.69 m, John 92 kg / 1.95 m.

```js
const mark = {
  fullName: 'Mark Miller',
  mass: 78,
  height: 1.69,
  calcBMI: function () {
    this.bmi = this.mass / this.height ** 2;
    return this.bmi;
  },
};

const john = {
  fullName: 'John Smith',
  mass: 92,
  height: 1.95,
  calcBMI: function () {
    this.bmi = this.mass / this.height ** 2;
    return this.bmi;
  },
};

mark.calcBMI();
john.calcBMI();

if (mark.bmi > john.bmi) {
  console.log(`${mark.fullName}'s BMI (${mark.bmi}) is higher than ${john.fullName}'s (${john.bmi})!`);
} else if (john.bmi > mark.bmi) {
  console.log(`${john.fullName}'s BMI (${john.bmi}) is higher than ${mark.fullName}'s (${mark.bmi})!`);
}
// Mark Miller's BMI (27.309...) is higher than John Smith's (24.194...)!
```

---

## 15. for Loop

Loops automate repetition. `for` = when you **know** how many times.

```js
for (let rep = 1; rep <= 10; rep++) {
  console.log(`Lifting weights repetition ${rep} 🏋️‍♀️`);
}
```

Three parts:
1. **Initialization** `let rep = 1` — runs once
2. **Condition** `rep <= 10` — checked before each iteration; loop runs while `true`
3. **Update** `rep++` — runs after each iteration

---

## 16. Looping Arrays, break & continue

```js
const jonas = ['Jonas', 'Schmedtmann', 2037 - 1991, 'teacher', ['Michael', 'Peter', 'Steven'], true];
const types = [];

// read every element: i from 0 to length - 1
for (let i = 0; i < jonas.length; i++) {
  console.log(jonas[i], typeof jonas[i]);
  types.push(typeof jonas[i]); // fill a new array (or: types[i] = typeof jonas[i])
}
console.log(types); // ['string','string','number','string','object','boolean']

// transform one array into another
const years = [1991, 2007, 1969, 2020];
const ages = [];
for (let i = 0; i < years.length; i++) ages.push(2037 - years[i]);
console.log(ages); // [46, 30, 68, 17]

// continue → skip current iteration, go to the next
console.log('--- ONLY STRINGS ---');
for (let i = 0; i < jonas.length; i++) {
  if (typeof jonas[i] !== 'string') continue;
  console.log(jonas[i]);
}

// break → stop the whole loop
console.log('--- BREAK WITH NUMBER ---');
for (let i = 0; i < jonas.length; i++) {
  if (typeof jonas[i] === 'number') break;
  console.log(jonas[i]); // prints Jonas, Schmedtmann then stops
}
```

---

## 17. Looping Backwards & Nested Loops

```js
// backwards: start at last index, go while i >= 0, decrease
for (let i = jonas.length - 1; i >= 0; i--) {
  console.log(i, jonas[i]);
}

// loop inside a loop: inner loop runs fully for EACH outer iteration → 3 × 5 = 15 lines
for (let exercise = 1; exercise < 4; exercise++) {
  console.log(`-------- Starting exercise ${exercise}`);
  for (let rep = 1; rep < 6; rep++) {
    console.log(`Exercise ${exercise}: Lifting weight repetition ${rep} 🏋️‍♀️`);
  }
}
```

---

## 18. while Loop

Only needs a **condition**. Use it when you **don't know** how many iterations there will be.

```js
// same as the for loop, but counter is managed by hand
let rep = 1;
while (rep <= 10) {
  console.log(`Lifting weights repetition ${rep} 🏋️‍♀️`);
  rep++; // don't forget → infinite loop otherwise
}

// roll a dice until we get 6 → unknown number of iterations
let dice = Math.trunc(Math.random() * 6) + 1; // random int 1..6

while (dice !== 6) {
  console.log(`You rolled a ${dice}`);
  dice = Math.trunc(Math.random() * 6) + 1;
  if (dice === 6) console.log('Loop is about to end...');
}
```

`Math.random()` → float in `[0, 1)`. `Math.random() * 6` → `[0, 6)`. `Math.trunc(...)` → `0..5`. `+ 1` → `1..6`.

| | `for` | `while` |
|---|---|---|
| use when | number of iterations is known | it's unknown |
| counter | built in the header | you manage it (if needed) |

---

## 19. Challenge #4 — Tips with loops

> 10 bills → `tips` and `totals` arrays via a `for` loop and `calcTip`. BONUS: `calcAverage(arr)`.
> Data: 22, 295, 176, 440, 37, 105, 10, 1100, 86, 52.

```js
const calcTip = bill => (bill >= 50 && bill <= 300 ? bill * 0.15 : bill * 0.2);

const bills = [22, 295, 176, 440, 37, 105, 10, 1100, 86, 52];
const tips = [];
const totals = [];

for (let i = 0; i < bills.length; i++) {
  const tip = calcTip(bills[i]);
  tips.push(tip);
  totals.push(tip + bills[i]);
}
console.log(bills, tips, totals);

// BONUS: sum all values then divide by length
const calcAverage = function (arr) {
  let sum = 0;
  for (let i = 0; i < arr.length; i++) {
    sum += arr[i]; // sum = sum + arr[i]
  }
  return sum / arr.length;
};
console.log(calcAverage([2, 3, 7])); // 4
console.log(calcAverage(totals));    // 271.06
console.log(calcAverage(tips));      // 38.76
```

---

## 20. Cheat Sheet

```js
'use strict'; // first line, always

// 3 function types
function decl(a) { return a; }          // hoisted
const expr = function (a) { return a; }; // not hoisted
const arrow = a => a;                    // no this, implicit return
const arrow2 = (a, b) => { return a + b; };

// arrays
const arr = ['a', 'b'];
arr[0]; arr.length; arr[arr.length - 1];
arr.push(x); arr.unshift(x);   // add end / start → new length
arr.pop(); arr.shift();        // remove end / start → removed element
arr.indexOf(x);                // index or -1
arr.includes(x);               // true / false (strict)

// objects
const obj = { key: 'value', method() { return this.key; } };
obj.key; obj['key']; obj['ke' + 'y'];  // dot = fixed name, bracket = any expression
obj.newKey = 1;                        // add property
obj.method();                          // this === obj

// loops
for (let i = 0; i < arr.length; i++) {}      // forward
for (let i = arr.length - 1; i >= 0; i--) {} // backward
while (cond) { ...; counter++; }
continue; // skip iteration
break;    // exit loop

// random int 1..6
Math.trunc(Math.random() * 6) + 1;
```
