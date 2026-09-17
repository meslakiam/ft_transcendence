# JS Section 09 — Data Structures, Modern Operators & Strings (Quick Revision)

> Sources: my `Section-09` script, instructor's `09-Data-Structures-Operators/final/script.js`, `theory-lectures-v2.3.pdf`.

**Base data used everywhere in this section:**
```js
const weekdays = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];
const openingHours = {
  [weekdays[3]]: { open: 12, close: 22 }, // thu  ← computed property name
  [weekdays[4]]: { open: 11, close: 23 }, // fri
  [weekdays[5]]: { open: 0, close: 24 },  // sat
};

const restaurant = {
  name: 'Classico Italiano',
  location: 'Via Angelo Tavanti 23, Firenze, Italy',
  categories: ['Italian', 'Pizzeria', 'Vegetarian', 'Organic'],
  starterMenu: ['Focaccia', 'Bruschetta', 'Garlic Bread', 'Caprese Salad'],
  mainMenu: ['Pizza', 'Pasta', 'Risotto'],
  openingHours, // ES6 shorthand → openingHours: openingHours

  order(starterIndex, mainIndex) {
    return [this.starterMenu[starterIndex], this.mainMenu[mainIndex]];
  },
  orderDelivery({ starterIndex = 1, mainIndex = 0, time = '20:00', address }) {
    console.log(`Order received! ${this.starterMenu[starterIndex]} and ${this.mainMenu[mainIndex]} will be delivered to ${address} at ${time}`);
  },
  orderPasta(ing1, ing2, ing3) {
    console.log(`Here is your delicious pasta with ${ing1}, ${ing2} and ${ing3}`);
  },
  orderPizza(mainIngredient, ...otherIngredients) {
    console.log(mainIngredient);
    console.log(otherIngredients);
  },
};
```

---

## Table of Contents

1. [Destructuring Arrays](#1-destructuring-arrays)
2. [Destructuring Objects](#2-destructuring-objects)
3. [Spread Operator (...)](#3-spread-operator-)
4. [Rest Pattern & Parameters](#4-rest-pattern--parameters)
5. [Short Circuiting (&& and ||)](#5-short-circuiting--and-)
6. [Nullish Coalescing (??)](#6-nullish-coalescing-)
7. [Logical Assignment Operators](#7-logical-assignment-operators)
8. [Challenge #1 — Football (destructuring)](#8-challenge-1--football-destructuring)
9. [for-of Loop](#9-for-of-loop)
10. [Enhanced Object Literals](#10-enhanced-object-literals)
11. [Optional Chaining (?.)](#11-optional-chaining-)
12. [Looping Objects: keys, values, entries](#12-looping-objects-keys-values-entries)
13. [Challenge #2 — Football (loops)](#13-challenge-2--football-loops)
14. [Sets](#14-sets)
15. [New Set Operations](#15-new-set-operations)
16. [Maps: Fundamentals](#16-maps-fundamentals)
17. [Maps: Iteration](#17-maps-iteration)
18. [Which Data Structure to Use?](#18-which-data-structure-to-use)
19. [Challenge #3 — Football (Map)](#19-challenge-3--football-map)
20. [Strings — Part 1](#20-strings--part-1)
21. [Strings — Part 2](#21-strings--part-2)
22. [Strings — Part 3](#22-strings--part-3)
23. [Challenge #4 — camelCase](#23-challenge-4--camelcase)
24. [String Methods Practice](#24-string-methods-practice)
25. [Cheat Sheet](#25-cheat-sheet)

---

## 1. Destructuring Arrays

ES6 way to **unpack** values from an array into separate variables.

```js
const arr = [2, 3, 4];
const [x, y, z] = arr;      // x=2, y=3, z=4   (arr is NOT changed)

// skip elements with an empty slot
let [main, , secondary] = restaurant.categories; // Italian, Vegetarian

// swap variables (no temp needed)
[main, secondary] = [secondary, main];

// receive multiple return values from a function
const [starter, mainCourse] = restaurant.order(2, 0); // Garlic Bread, Pizza

// nested
const nested = [2, 4, [5, 6]];
const [i, , [j, k]] = nested;   // i=2, j=5, k=6

// default values (useful when length is unknown)
const [p = 1, q = 1, r = 1] = [8, 9]; // p=8, q=9, r=1
```

---

## 2. Destructuring Objects

Use `{ }` and the **property names** (order doesn't matter).

```js
const { name, openingHours, categories } = restaurant;

// rename: property: newName
const { name: restaurantName, openingHours: hours, categories: tags } = restaurant;

// default values (for missing properties)
const { menu = [], starterMenu: starters = [] } = restaurant; // menu=[] (didn't exist)

// mutate existing variables → wrap in ( ) or JS thinks { } is a code block
let a = 111, b = 999;
const obj = { a: 23, b: 7, c: 14 };
({ a, b } = obj); // a=23, b=7

// nested objects
const { fri: { open: o, close: c } } = openingHours; // o=11, c=23

// function parameters: pass ONE object, destructure in the parameter list
// order doesn't matter, defaults possible, the caller doesn't need to remember param order
restaurant.orderDelivery({ time: '22:30', address: 'Via del Sole, 21', mainIndex: 2, starterIndex: 2 });
restaurant.orderDelivery({ address: 'Via del Sole, 21', starterIndex: 1 }); // uses defaults
```

---

## 3. Spread Operator (...)

**Expands** an iterable into its individual elements. Works on the **right** side of `=`, in array literals, and in function arguments.

```js
const arr = [7, 8, 9];
const newArr = [1, 2, ...arr];   // [1, 2, 7, 8, 9]
console.log(...newArr);          // 1 2 7 8 9  (same as passing 5 args)

const newMenu = [...restaurant.mainMenu, 'Gnocci']; // add at the end (new array)

// shallow copy
const mainMenuCopy = [...restaurant.mainMenu];

// join arrays
const menu = [...restaurant.starterMenu, ...restaurant.mainMenu];

// works on ALL iterables: arrays, strings, maps, sets — NOT objects (but see below)
const str = 'Jonas';
const letters = [...str, ' ', 'S.']; // ['J','o','n','a','s',' ','S.']
// `${...str}` ❌ → not allowed inside template literal (needs comma-separated context)

// pass all elements as arguments
const ingredients = ['mushrooms', 'asparagus', 'cheese'];
restaurant.orderPasta(...ingredients); // instead of ingredients[0], ingredients[1], ...

// since ES2018: spread on OBJECTS too
const newRestaurant = { foundedIn: 1998, ...restaurant, founder: 'Giuseppe' };

const restaurantCopy = { ...restaurant }; // shallow copy
restaurantCopy.name = 'Ristorante Roma';
console.log(restaurant.name);            // Classico Italiano (unchanged)
```

My real-world example: collect all `.ingredient` input values with `forEach` into an array, then `restaurant.orderPasta(...ingredientsArray)`.

---

## 4. Rest Pattern & Parameters

Same `...` syntax but does the **opposite** of spread: **collects** many elements into one array. Used on the **left** side of `=` (destructuring) or in **function parameters**.

```js
// SPREAD → right side of =
const arr = [1, 2, ...[3, 4]];

// REST → left side of =   (must be the LAST element, only one allowed)
const [a, b, ...others] = [1, 2, 3, 4, 5]; // a=1, b=2, others=[3, 4, 5]

// skipped elements are NOT included in rest
const [pizza, , risotto, ...otherFood] = [...restaurant.mainMenu, ...restaurant.starterMenu];
// pizza='Pizza', risotto='Risotto', otherFood=['Focaccia', 'Bruschetta', 'Garlic Bread', 'Caprese Salad']

// objects
const { sat, ...weekdays } = restaurant.openingHours; // weekdays = { thu, fri }

// REST PARAMETERS → function accepts any number of args, packed in a real array
const add = function (...numbers) {
  let sum = 0;
  for (let i = 0; i < numbers.length; i++) sum += numbers[i];
  console.log(sum);
};
add(2, 3);            // 5
add(5, 3, 7, 2);      // 17
const x = [23, 5, 7];
add(...x);            // 35  → spread to call, rest to receive

restaurant.orderPizza('mushrooms', 'onion', 'olives', 'spinach'); // 'mushrooms', ['onion','olives','spinach']
restaurant.orderPizza('mushrooms');                               // 'mushrooms', []
```

| | Spread `...` | Rest `...` |
|---|---|---|
| where | right of `=`, array literal, function **call** | left of `=`, function **parameters** |
| does | unpack array → elements | pack elements → array |

---

## 5. Short Circuiting (&& and ||)

Logical operators can use **any** data type, return **any** data type, and **short-circuit**.

**`||` (OR)** → returns the **first truthy** value, or the last value if all are falsy.
```js
console.log(3 || 'Jonas');       // 3
console.log('' || 'Jonas');      // Jonas
console.log(true || 0);          // true
console.log(undefined || null);  // null  (all falsy → last one)
console.log(undefined || 0 || '' || 'Hello' || 23 || null); // Hello

// set default values
restaurant.numGuests = 0;
const guests1 = restaurant.numGuests ? restaurant.numGuests : 10; // 10
const guests2 = restaurant.numGuests || 10;                        // 10 ⚠️ but 0 was a real value!
```

**`&&` (AND)** → returns the **first falsy** value, or the last value if all are truthy.
```js
console.log(0 && 'Jonas');                    // 0
console.log(7 && 'Jonas');                    // Jonas
console.log('Hello' && 23 && null && 'jonas'); // null

// run code only if something exists (replaces an if)
if (restaurant.orderPizza) restaurant.orderPizza('mushrooms', 'spinach');
restaurant.orderPizza && restaurant.orderPizza('mushrooms', 'spinach'); // same
```

---

## 6. Nullish Coalescing (??)

ES2020. Like `||` but only treats **`null` and `undefined`** as "missing" — **not** `0` or `''` (nullish values, not falsy).

```js
restaurant.numGuests = 0;
const guests = restaurant.numGuests || 10;        // 10 ❌ wrong
const guestCorrect = restaurant.numGuests ?? 10;  // 0  ✅ correct
```

---

## 7. Logical Assignment Operators

ES2021. Combine a logical operator with assignment.

```js
const rest1 = { name: 'Capri', numGuests: 0 };
const rest2 = { name: 'La Piazza', owner: 'Giovanni Rossi' };

// OR assignment: assign if current value is falsy
rest1.numGuests ||= 10;   // rest1.numGuests = rest1.numGuests || 10 → 10 (0 is falsy ⚠️)

// nullish assignment: assign only if null/undefined
rest1.numGuests ??= 10;   // stays 0
rest2.numGuests ??= 10;   // 10

// AND assignment: assign only if current value is truthy
rest1.owner &&= '<ANONYMOUS>'; // owner undefined → nothing happens
rest2.owner &&= '<ANONYMOUS>'; // had a value → replaced
```

---

## 8. Challenge #1 — Football (destructuring)

```js
const game = {
  team1: 'Bayern Munich',
  team2: 'Borrussia Dortmund',
  players: [
    ['Neuer', 'Pavard', 'Martinez', 'Alaba', 'Davies', 'Kimmich', 'Goretzka', 'Coman', 'Muller', 'Gnarby', 'Lewandowski'],
    ['Burki', 'Schulz', 'Hummels', 'Akanji', 'Hakimi', 'Weigl', 'Witsel', 'Hazard', 'Brandt', 'Sancho', 'Gotze'],
  ],
  score: '4:0',
  scored: ['Lewandowski', 'Gnarby', 'Lewandowski', 'Hummels'],
  date: 'Nov 9th, 2037',
  odds: { team1: 1.33, x: 3.25, team2: 6.5 },
};

// 1. one array per team
const [players1, players2] = game.players;

// 2. goalkeeper + field players
const [gk, ...fieldPlayers] = players1;

// 3. all 22 players
const allPlayers = [...players1, ...players2];

// 4. team1 + 3 substitutes
const players1Final = [...players1, 'Thiago', 'Coutinho', 'Perisic'];

// 5. one variable per odd (nested destructuring + rename)
const { odds: { team1, x: draw, team2 } } = game;

// 6. any number of names (rest parameters)
const printGoals = function (...players) {
  console.log(players);
  console.log(`${players.length} goals were scored`);
};
printGoals('Davies', 'Muller', 'Lewandowski', 'Kimmich');
printGoals(...game.scored);

// 7. lower odd wins — no if/else, no ternary → short circuit
team1 < team2 && console.log('Team 1 is more likely to win');
team1 > team2 && console.log('Team 2 is more likely to win');
```

---

## 9. for-of Loop

ES6 loop over any **iterable**. No index needed; `continue` and `break` still work.

```js
const menu = [...restaurant.starterMenu, ...restaurant.mainMenu];

for (const item of menu) console.log(item);

// need the index? → .entries() gives [index, element] pairs → destructure
for (const [i, el] of menu.entries()) {
  console.log(`${i + 1}: ${el}`);
}
```

---

## 10. Enhanced Object Literals

Three ES6 improvements to writing objects:

```js
const openingHours = { thu: {...}, fri: {...}, sat: {...} };

const restaurant = {
  // 1. property shorthand: variable name = property name
  openingHours,                          // instead of openingHours: openingHours

  // 2. method shorthand: no "function" keyword
  order(starterIndex, mainIndex) { ... }, // instead of order: function (...) {...}
};

// 3. computed property names: any expression inside [ ]
const weekdays = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];
const hours = {
  [weekdays[3]]: { open: 12, close: 22 },
  [`day-${2 + 4}`]: { open: 0, close: 24 }, // "day-6"
};
```

---

## 11. Optional Chaining (?.)

ES2020. If the property before `?.` is `null` or `undefined`, return `undefined` **immediately** instead of throwing an error.

```js
// old way
if (restaurant.openingHours && restaurant.openingHours.mon)
  console.log(restaurant.openingHours.mon.open);

// console.log(restaurant.openingHours.mon.open); // ❌ TypeError: cannot read 'open' of undefined

// with optional chaining
console.log(restaurant.openingHours.mon?.open);   // undefined (no error)
console.log(restaurant.openingHours?.mon?.open);  // chain many

// combine with ?? for a default
for (const day of weekdays) {
  const open = restaurant.openingHours[day]?.open ?? 'closed';
  console.log(`On ${day}, we open at ${open}`);
}

// methods: check if the method exists before calling
console.log(restaurant.order?.(0, 1) ?? 'Method does not exist');         // ['Focaccia', 'Pasta']
console.log(restaurant.orderRisotto?.(0, 1) ?? 'Method does not exist');  // Method does not exist

// arrays: check if empty
const users = [{ name: 'Jonas', email: 'hello@jonas.io' }];
console.log(users[0]?.name ?? 'User array empty');
```

---

## 12. Looping Objects: keys, values, entries

Objects are **not iterable** → convert to an array first.

```js
// property NAMES
const properties = Object.keys(openingHours);   // ['thu', 'fri', 'sat']
let openStr = `We are open on ${properties.length} days: `;
for (const day of properties) openStr += `${day}, `;

// property VALUES
const values = Object.values(openingHours);     // [{open:12,close:22}, ...]

// ENTRIES → [key, value] pairs
const entries = Object.entries(openingHours);   // [['thu', {open:12, close:22}], ...]

for (const [day, { open, close }] of entries) { // destructure key AND nested value
  console.log(`On ${day} we open at ${open} and close at ${close}`);
}
```

---

## 13. Challenge #2 — Football (loops)

```js
// 1. "Goal 1: Lewandowski" ...
for (const [i, player] of game.scored.entries())
  console.log(`Goal ${i + 1}: ${player}`);

// 2. average odd
const odds = Object.values(game.odds);
let average = 0;
for (const odd of odds) average += odd;
average /= odds.length;
console.log(average); // 3.69

// 3. formatted odds — team names read from game[team] (same property names!)
for (const [team, odd] of Object.entries(game.odds)) {
  const teamStr = team === 'x' ? 'draw' : `victory ${game[team]}`;
  console.log(`Odd of ${teamStr}: ${odd}`);
}
// Odd of victory Bayern Munich: 1.33
// Odd of draw: 3.25
// Odd of victory Borrussia Dortmund: 6.5

// BONUS: count goals per player → { Lewandowski: 2, Gnarby: 1, Hummels: 1 }
const scorers = {};
for (const player of game.scored) {
  scorers[player] ? scorers[player]++ : (scorers[player] = 1);
}
```

---

## 14. Sets

ES6. A collection of **unique** values. No order, no index. Iterable.

```js
const ordersSet = new Set(['Pasta', 'Pizza', 'Pizza', 'Risotto', 'Pasta', 'Pizza']);
console.log(ordersSet);           // Set(3) {'Pasta', 'Pizza', 'Risotto'}
console.log(new Set('Jonas'));    // Set(5) {'J','o','n','a','s'} — any iterable
console.log(new Set());           // empty set

ordersSet.size;                   // 3   (not .length)
ordersSet.has('Pizza');           // true
ordersSet.has('Bread');           // false
ordersSet.add('Garlic Bread');
ordersSet.add('Garlic Bread');    // ignored (already exists)
ordersSet.delete('Risotto');
// ordersSet.clear();
// ordersSet[0] ❌ no indexes → no way to get a single value (you don't need to)

for (const order of ordersSet) console.log(order);

// MAIN USE CASE: remove duplicates from an array
const staff = ['Waiter', 'Chef', 'Waiter', 'Manager', 'Chef', 'Waiter'];
const staffUnique = [...new Set(staff)];  // ['Waiter', 'Chef', 'Manager']
console.log(new Set(staff).size);         // 3 — how many different positions
console.log(new Set('jonasschmedtmann').size); // 11 different letters
```

---

## 15. New Set Operations

ES2025 methods (modern browsers). All return a **new Set**.

```js
const italianFoods = new Set(['pasta', 'gnocchi', 'tomatoes', 'olive oil', 'garlic', 'basil']);
const mexicanFoods = new Set(['tortillas', 'beans', 'rice', 'tomatoes', 'avocado', 'garlic']);

italianFoods.intersection(mexicanFoods);        // {'tomatoes', 'garlic'}  → in both
italianFoods.union(mexicanFoods);               // all 10 unique foods
// old way: [...new Set([...italianFoods, ...mexicanFoods])]
italianFoods.difference(mexicanFoods);          // only italian: pasta, gnocchi, olive oil, basil
mexicanFoods.difference(italianFoods);          // only mexican
italianFoods.symmetricDifference(mexicanFoods); // in one but not both (8 items)
italianFoods.isDisjointFrom(mexicanFoods);      // false (they share items)
// also: isSubsetOf, isSupersetOf
```

---

## 16. Maps: Fundamentals

A Map = key → value store where **keys can be ANY type** (objects use only strings).

```js
const rest = new Map();
rest.set('name', 'Classico Italiano');
rest.set(1, 'Firenze, Italy');
console.log(rest.set(2, 'Lisbon, Portugal')); // set returns the map → chainable

rest
  .set('categories', ['Italian', 'Pizzeria', 'Vegetarian', 'Organic'])
  .set('open', 11)
  .set('close', 23)
  .set(true, 'We are open :D')
  .set(false, 'We are closed :(');

rest.get('name');   // Classico Italiano
rest.get(true);     // We are open :D
rest.get(1);        // Firenze, Italy   (key type matters: get('1') → undefined)

// clever: compute a boolean, use it as the key
const time = 21;
rest.get(time > rest.get('open') && time < rest.get('close')); // We are open :D

rest.has('categories'); // true
rest.delete(2);
rest.size;              // 7
// rest.clear();

// objects / arrays / DOM elements as keys
const arr = [1, 2];
rest.set(arr, 'Test');
rest.set(document.querySelector('h1'), 'Heading');
rest.get(arr);      // Test  ✅ same reference
rest.get([1, 2]);   // undefined ❌ different array in the heap
```

---

## 17. Maps: Iteration

```js
// create with an array of [key, value] arrays (no .set() chain needed)
const question = new Map([
  ['question', 'What is the best programming language in the world?'],
  [1, 'C'],
  [2, 'Java'],
  [3, 'JavaScript'],
  ['correct', 3],
  [true, 'Correct 🎉'],
  [false, 'Try again!'],
]);

// object → map (Object.entries gives the same [key, value] structure)
const hoursMap = new Map(Object.entries(openingHours));

// maps are iterable → for-of with destructuring
console.log(question.get('question'));
for (const [key, value] of question) {
  if (typeof key === 'number') console.log(`Answer ${key}: ${value}`);
}
const answer = 3; // Number(prompt('Your answer'))
console.log(question.get(question.get('correct') === answer)); // Correct 🎉

// map → array
console.log([...question]);          // array of [key, value]
console.log([...question.keys()]);
console.log([...question.values()]);
// question.entries() → iterator, same as [...question]
```

---

## 18. Which Data Structure to Use?

**Sources of data:**
1. From the program itself (written in the code, e.g. status messages)
2. From the UI (user input, DOM)
3. From external sources (web API → usually **JSON** = text that looks like JS objects/arrays)

**Decision:**

```
Simple list of values?   → Arrays or Sets
Key/value pairs?         → Objects or Maps   (keys describe the values)
```

| **Arrays** | **Sets** |
|---|---|
| ordered list, duplicates allowed | unique values only |
| when you need to manipulate data (many methods) | when high performance matters |
| | to remove duplicates from arrays |

| **Objects** | **Maps** |
|---|---|
| traditional key/value store ("abused" for everything) | better performance |
| easy to write & access with `.` and `[]` | keys can be **any type** |
| when you need **methods** (functions as values) | easy to iterate, easy `.size` |
| when working with **JSON** (can convert to map) | when you just need to map keys → values |
| | when keys are not strings |

Other built-in: WeakMap, WeakSet. Non-built-in (you'd write them): stacks, queues, linked lists, trees, hash tables.

---

## 19. Challenge #3 — Football (Map)

```js
const gameEvents = new Map([
  [17, '⚽️ GOAL'], [36, '🔁 Substitution'], [47, '⚽️ GOAL'], [61, '🔁 Substitution'],
  [64, '🔶 Yellow card'], [69, '🔴 Red card'], [70, '🔁 Substitution'], [72, '🔁 Substitution'],
  [76, '⚽️ GOAL'], [80, '⚽️ GOAL'], [92, '🔶 Yellow card'],
]);

// 1. unique events
const events = [...new Set(gameEvents.values())];

// 2. remove the unfair yellow card
gameEvents.delete(64);

// 3. average time between events
console.log(`An event happened, on average, every ${90 / gameEvents.size} minutes`);
const time = [...gameEvents.keys()].pop(); // last key = 92 (bonus: real game length)
console.log(`An event happened, on average, every ${time / gameEvents.size} minutes`);

// 4. first / second half
for (const [min, event] of gameEvents) {
  const half = min <= 45 ? 'FIRST' : 'SECOND';
  console.log(`[${half} HALF] ${min}: ${event}`);
}
```

---

## 20. Strings — Part 1

Strings are primitives, but JS **boxes** them into a `String` object when you call a method (then converts back). That's why `'abc'.length` works.

```js
const airline = 'TAP Air Portugal';
const plane = 'A320';

plane[0];              // 'A'   (zero-based, like arrays)
'B737'[0];             // 'B'
airline.length;        // 16

airline.indexOf('r');       // 6   (first occurrence)
airline.lastIndexOf('r');   // 10
airline.indexOf('portugal'); // -1 (case sensitive)

// slice(start, end) → end NOT included; returns a NEW string (strings are immutable)
airline.slice(4);       // 'Air Portugal'
airline.slice(4, 7);    // 'Air'
airline.slice(0, airline.indexOf(' '));          // 'TAP'  (first word)
airline.slice(airline.lastIndexOf(' ') + 1);     // 'Portugal' (last word)
airline.slice(-2);      // 'al'  (negative = from the end)
airline.slice(1, -1);   // 'AP Air Portuga'

const checkMiddleSeat = function (seat) {
  const s = seat.slice(-1);       // last char
  if (s === 'B' || s === 'E') console.log('You got the middle seat 😬');
  else console.log('You got lucky 😎');
};
checkMiddleSeat('11B'); // middle
checkMiddleSeat('23C'); // lucky

console.log(new String('jonas'));               // String object
console.log(typeof new String('jonas'));        // 'object'
console.log(typeof new String('jonas').slice(1)); // 'string' (methods return primitives)
```

---

## 21. Strings — Part 2

```js
airline.toLowerCase(); // 'tap air portugal'
airline.toUpperCase(); // 'TAP AIR PORTUGAL'

// fix capitalization
const passenger = 'jOnAS';
const passengerLower = passenger.toLowerCase();
const passengerCorrect = passengerLower[0].toUpperCase() + passengerLower.slice(1); // 'Jonas'

// compare emails: normalize first
const email = 'hello@jonas.io';
const loginEmail = '  Hello@Jonas.Io \n';
const normalizedEmail = loginEmail.toLowerCase().trim(); // trim removes whitespace + newlines
console.log(email === normalizedEmail); // true
// also: trimStart(), trimEnd()

// replace (first occurrence) / replaceAll
const priceGB = '288,97£';
const priceUS = priceGB.replace('£', '$').replace(',', '.'); // '288.97$'

const announcement = 'All passengers come to boarding door 23. Boarding door 23!';
announcement.replace('door', 'gate');      // only the FIRST 'door'
announcement.replaceAll('door', 'gate');   // all
announcement.replace(/door/g, 'gate');     // regex with g flag = same as replaceAll
// replace is case sensitive: 'Boarding' ≠ 'boarding'

// booleans
const plane = 'Airbus A320neo';
plane.includes('A320');    // true
plane.includes('Boeing');  // false
plane.startsWith('Airb');  // true
plane.endsWith('neo');     // true

// practice
const checkBaggage = function (items) {
  const baggage = items.toLowerCase(); // ALWAYS lowercase user input before checking
  if (baggage.includes('knife') || baggage.includes('gun')) console.log('You are NOT allowed on board');
  else console.log('Welcome aboard!');
};
checkBaggage('I have a laptop, some Food and a pocket Knife'); // NOT allowed
checkBaggage('Socks and camera');                              // Welcome
```

---

## 22. Strings — Part 3

```js
// split → string to array ; join → array to string
'a+very+nice+string'.split('+');   // ['a', 'very', 'nice', 'string']
const [firstName, lastName] = 'Jonas Schmedtmann'.split(' ');
const newName = ['Mr.', firstName, lastName.toUpperCase()].join(' '); // 'Mr. Jonas SCHMEDTMANN'

const capitalizeName = function (name) {
  const names = name.split(' ');
  const namesUpper = [];
  for (const n of names) {
    // namesUpper.push(n[0].toUpperCase() + n.slice(1));
    namesUpper.push(n.replace(n[0], n[0].toUpperCase()));
  }
  console.log(namesUpper.join(' '));
};
capitalizeName('jessica ann smith davis'); // Jessica Ann Smith Davis

// padding → add chars until the string reaches a length
const message = 'Go to gate 23!';
message.padStart(20, '+').padEnd(30, '+'); // '++++++Go to gate 23!++++++++++'

const maskCreditCard = function (number) {
  const str = number + '';            // number → string (coercion trick, or String(number))
  const last = str.slice(-4);
  return last.padStart(str.length, '*');
};
maskCreditCard(64637836);             // '****7836'
maskCreditCard('334859493847755774747'); // '*****************4747'

// repeat
const message2 = 'Bad weather... All Departures Delayed... ';
message2.repeat(5);

const planesInLine = function (n) {
  console.log(`There are ${n} planes in line ${'🛩'.repeat(n)}`);
};
planesInLine(5);
```

---

## 23. Challenge #4 — camelCase

> Convert `underscore_case` names from a textarea to `camelCase`, one per line, with ✅ × line number.

```js
document.body.append(document.createElement('textarea'));
document.body.append(document.createElement('button'));

document.querySelector('button').addEventListener('click', function () {
  const text = document.querySelector('textarea').value;
  const rows = text.split('\n'); // textarea lines are separated by \n

  for (const [i, row] of rows.entries()) {
    const [first, second] = row.toLowerCase().trim().split('_');
    const output = `${first}${second.replace(second[0], second[0].toUpperCase())}`;
    console.log(`${output.padEnd(20)}${'✅'.repeat(i + 1)}`);
  }
});
// underscoreCase      ✅
// firstName           ✅✅
// someVariable        ✅✅✅
```

---

## 24. String Methods Practice

Parse a flights string into a readable list.

```js
const flights = '_Delayed_Departure;fao93766109;txl2133758440;11:25+_Arrival;bru0943384722;fao93766109;11:45+_Delayed_Arrival;hel7439299980;fao93766109;12:05+_Departure;fao93766109;lis2323639855;12:30';

const getCode = str => str.slice(0, 3).toUpperCase();

for (const flight of flights.split('+')) {
  const [type, from, to, time] = flight.split(';');
  const output = `${type.startsWith('_Delayed') ? '🔴' : ''}${type.replaceAll('_', ' ')} ${getCode(from)} ${getCode(to)} (${time.replace(':', 'h')})`.padStart(36);
  console.log(output);
}
// 🔴 Delayed Departure FAO TXL (11h25)
//              Arrival BRU FAO (11h45)
//   🔴 Delayed Arrival HEL FAO (12h05)
//            Departure FAO LIS (12h30)
```

---

## 25. Cheat Sheet

```js
// DESTRUCTURING
const [a, , b = 1, ...rest] = arr;           // skip, default, rest
const { x, y: newName, z = 0, ...others } = obj;
[a, b] = [b, a];                             // swap
({ a, b } = obj);                            // assign to existing vars
const { k: { inner } } = obj;                // nested
fn({ a, b = 2 })                             // destructure params

// SPREAD (unpack) vs REST (pack)
[...arr1, ...arr2]  { ...obj }  fn(...args)  [...str]  [...map]  [...set]
const [first, ...rest] = arr;  function f(...nums) {}

// LOGICAL
a || b    // first truthy  (0 and '' count as falsy!)
a && b    // first falsy
a ?? b    // first non-nullish (only null / undefined)
x ||= v;  x &&= v;  x ??= v;
obj?.prop  obj?.[key]  obj.method?.()  → undefined instead of error

// OBJECT LITERALS
{ name, method() {}, [computed + key]: v }
Object.keys(o) / Object.values(o) / Object.entries(o) → arrays
for (const [k, v] of Object.entries(o)) {}
for (const [i, el] of arr.entries()) {}

// SET (unique, no index)
new Set(iterable) .size .has() .add() .delete() .clear()
[...new Set(arr)]  → dedupe
.union() .intersection() .difference() .symmetricDifference() .isDisjointFrom()

// MAP (any key type)
new Map([[k, v], ...])  .set(k, v) (chainable)  .get(k)  .has()  .delete()  .size  .clear()
new Map(Object.entries(obj))   [...map] [...map.keys()] [...map.values()]
for (const [k, v] of map) {}

// STRINGS (immutable → methods return new strings)
s[i]  s.length  s.indexOf()  s.lastIndexOf()
s.slice(start, end)  s.slice(-n)
s.toLowerCase()  s.toUpperCase()  s.trim()
s.replace(a, b)  s.replaceAll(a, b)  s.replace(/a/g, b)
s.includes()  s.startsWith()  s.endsWith()
s.split(sep) → array   arr.join(sep) → string
s.padStart(len, ch)  s.padEnd(len, ch)  s.repeat(n)
```
