# JS Section 11 — Working With Arrays (Bankist Project) (Quick Revision)

> Sources: my `Section-11` scripts, instructor's `11-Arrays-Bankist/final/script.js`, `theory-lectures-v2.3.pdf`.

**Data used in the lectures:**
```js
const movements = [200, 450, -400, 3000, -650, -130, 70, 1300];
const account1 = { owner: 'Jonas Schmedtmann', movements: [200, 450, -400, 3000, -650, -130, 70, 1300], interestRate: 1.2, pin: 1111, type: 'premium' };
const account2 = { owner: 'Jessica Davis', movements: [5000, 3400, -150, -790, -3210, -1000, 8500, -30], interestRate: 1.5, pin: 2222, type: 'standard' };
const account3 = { owner: 'Steven Thomas Williams', movements: [200, -200, 340, -300, -20, 50, 400, -460], interestRate: 0.7, pin: 3333, type: 'premium' };
const account4 = { owner: 'Sarah Smith', movements: [430, 1000, 700, 50, 90], interestRate: 1, pin: 4444, type: 'basic' };
const accounts = [account1, account2, account3, account4];
```

---

## Table of Contents

1. [Simple Array Methods](#1-simple-array-methods)
2. [The at Method](#2-the-at-method)
3. [forEach](#3-foreach)
4. [forEach with Maps and Sets](#4-foreach-with-maps-and-sets)
5. [Bankist: DOM Setup & displayMovements](#5-bankist-dom-setup--displaymovements)
6. [Challenge #1 — Dogs (slice/splice/forEach)](#6-challenge-1--dogs-slicespliceforeach)
7. [Data Transformations: map, filter, reduce](#7-data-transformations-map-filter-reduce)
8. [map](#8-map)
9. [Bankist: createUsernames](#9-bankist-createusernames)
10. [filter](#10-filter)
11. [reduce](#11-reduce)
12. [Bankist: calcDisplayBalance](#12-bankist-calcdisplaybalance)
13. [Challenge #2 — Dog ages](#13-challenge-2--dog-ages)
14. [Chaining Methods](#14-chaining-methods)
15. [Bankist: calcDisplaySummary](#15-bankist-calcdisplaysummary)
16. [Challenge #3 — Chained](#16-challenge-3--chained)
17. [find, findLast, findIndex, findLastIndex](#17-find-findlast-findindex-findlastindex)
18. [Bankist: Login, Transfer, Loan, Close](#18-bankist-login-transfer-loan-close)
19. [some and every](#19-some-and-every)
20. [flat and flatMap](#20-flat-and-flatmap)
21. [Challenge #4 — Dog breeds](#21-challenge-4--dog-breeds)
22. [Sorting Arrays](#22-sorting-arrays)
23. [Array Grouping](#23-array-grouping)
24. [Creating & Filling Arrays](#24-creating--filling-arrays)
25. [Non-Destructive Alternatives](#25-non-destructive-alternatives)
26. [Which Array Method to Use?](#26-which-array-method-to-use)
27. [Array Methods Practice](#27-array-methods-practice)
28. [Challenge #5 — Dog food](#28-challenge-5--dog-food)
29. [Cheat Sheet](#29-cheat-sheet)

---

## 1. Simple Array Methods

Arrays are objects → they get methods from `Array.prototype`.

```js
let arr = ['a', 'b', 'c', 'd', 'e'];

// SLICE (start, end) → NEW array, end not included, does NOT mutate
arr.slice(2);       // ['c', 'd', 'e']
arr.slice(2, 4);    // ['c', 'd']
arr.slice(-2);      // ['d', 'e']
arr.slice(-1);      // ['e']  (last element)
arr.slice(1, -2);   // ['b', 'c']
arr.slice();        // shallow copy  (same as [...arr])

// SPLICE (start, deleteCount) → MUTATES, returns the removed elements
arr.splice(-1);     // removes last → arr = ['a','b','c','d']
arr.splice(1, 2);   // removes 2 elements from index 1 → arr = ['a','d']

// REVERSE → MUTATES
arr = ['a', 'b', 'c', 'd', 'e'];
const arr2 = ['j', 'i', 'h', 'g', 'f'];
arr2.reverse();     // ['f','g','h','i','j']  and arr2 is changed

// CONCAT → new array, no mutation
const letters = arr.concat(arr2);   // same as [...arr, ...arr2]

// JOIN → string
letters.join(' - ');  // 'a - b - c - d - e - f - g - h - i - j'
```

---

## 2. The at Method

ES2022. Like `[]` but accepts **negative** indexes. Works on strings too.

```js
const arr = [23, 11, 64];
arr.at(0);   // 23   (= arr[0])

// last element — old ways vs at
arr[arr.length - 1];  // 64
arr.slice(-1)[0];     // 64
arr.at(-1);           // 64  ✅ cleanest, great for method chaining

'jonas'.at(0);   // 'j'
'jonas'.at(-1);  // 's'
```

---

## 3. forEach

Loop over an array with a **callback**. `forEach` calls the callback for each element with `(element, index, array)`.

```js
// for-of version
for (const [i, movement] of movements.entries()) {
  if (movement > 0) console.log(`Movement ${i + 1}: You deposited ${movement}`);
  else console.log(`Movement ${i + 1}: You withdrew ${Math.abs(movement)}`);
}

// forEach version — order of params is fixed: (current, index, array)
movements.forEach(function (mov, i, arr) {
  if (mov > 0) console.log(`Movement ${i + 1}: You deposited ${mov}`);
  else console.log(`Movement ${i + 1}: You withdrew ${Math.abs(mov)}`);
});
// iteration 0: fn(200, 0, movements) / iteration 1: fn(450, 1, movements) ...
```

| | `for-of` | `forEach` |
|---|---|---|
| `break` / `continue` | ✅ | ❌ never — always loops the whole array |
| index | via `.entries()` | second parameter |
| returns | — | `undefined` |

---

## 4. forEach with Maps and Sets

```js
// Map → callback(value, key, map)
const currencies = new Map([['USD', 'United States dollar'], ['EUR', 'Euro'], ['GBP', 'Pound sterling']]);
currencies.forEach(function (value, key, map) {
  console.log(`${key}: ${value}`);
});

// Set → callback(value, value, set) — sets have no keys; 2nd param = same value
// use _ as a throwaway name
const currenciesUnique = new Set(['USD', 'GBP', 'USD', 'EUR', 'EUR']);
currenciesUnique.forEach(function (value, _, set) {
  console.log(`${value}: ${value}`);
});
```

---

## 5. Bankist: DOM Setup & displayMovements

```js
const displayMovements = function (movements, sort = false) {
  containerMovements.innerHTML = ''; // clear the hard-coded HTML first

  // sort without mutating → slice() copy
  const movs = sort ? movements.slice().sort((a, b) => a - b) : movements;

  movs.forEach(function (mov, i) {
    const type = mov > 0 ? 'deposit' : 'withdrawal';

    const html = `
      <div class="movements__row">
        <div class="movements__type movements__type--${type}">${i + 1} ${type}</div>
        <div class="movements__value">${mov}€</div>
      </div>
    `;

    // insert the HTML string as real elements
    containerMovements.insertAdjacentHTML('afterbegin', html);
  });
};
```

- `el.innerHTML` — read/write the HTML **inside** an element (vs `textContent` = text only). `innerHTML = ''` empties it.
- `el.insertAdjacentHTML(position, htmlString)` — positions: `'beforebegin'`, `'afterbegin'` (first child), `'beforeend'` (last child), `'afterend'`. `afterbegin` keeps newest movements on top.
- Pass **data** into functions instead of using globals → reusable.

---

## 6. Challenge #1 — Dogs (slice/splice/forEach)

```js
const checkDogs = function (dogsJulia, dogsKate) {
  // 1. copy (don't mutate a parameter), remove first and last two
  const dogsJuliaCorrected = dogsJulia.slice();
  dogsJuliaCorrected.splice(0, 1);
  dogsJuliaCorrected.splice(-2);
  // or: dogsJulia.slice(1, 3)

  // 2. join
  const dogs = dogsJuliaCorrected.concat(dogsKate);

  // 3. adult (>= 3) or puppy
  dogs.forEach(function (dog, i) {
    if (dog >= 3) console.log(`Dog number ${i + 1} is an adult, and is ${dog} years old`);
    else console.log(`Dog number ${i + 1} is still a puppy 🐶`);
  });
};
checkDogs([3, 5, 2, 12, 7], [4, 1, 15, 8, 3]);
checkDogs([9, 16, 6, 8, 3], [10, 5, 6, 1, 4]);
```

---

## 7. Data Transformations: map, filter, reduce

The 3 most important array methods. All take a callback; **none mutate** the original.

```
original   [3, 1, 4, 3, 2]

MAP        current * 2        →  [6, 2, 8, 6, 4]   new array, SAME length, each element transformed
FILTER     current > 2        →  [3, 4, 3]         new array with elements that PASS the test
REDUCE     acc + current      →  13                ONE single value (the "snowball" accumulator)
```

---

## 8. map

```js
const eurToUsd = 1.1;

const movementsUSD = movements.map(mov => mov * eurToUsd);
// same with a loop:
const movementsUSDfor = [];
for (const mov of movements) movementsUSDfor.push(mov * eurToUsd);

// same (current, index, array) params as forEach; the RETURN value fills the new array
const movementsDescriptions = movements.map(
  (mov, i) => `Movement ${i + 1}: You ${mov > 0 ? 'deposited' : 'withdrew'} ${Math.abs(mov)}`
);
```

`map` vs `forEach`: `forEach` runs a **side effect** each iteration (e.g. `console.log`); `map` **returns** a new array — functional style.

---

## 9. Bankist: createUsernames

Username = initials, lower case ("Steven Thomas Williams" → "stw"). Side effect on each account → `forEach`, not `map`.

```js
const createUsernames = function (accs) {
  accs.forEach(function (acc) {
    acc.username = acc.owner
      .toLowerCase()
      .split(' ')
      .map(name => name[0])
      .join('');
  });
};
createUsernames(accounts); // mutates each account object → adds .username
```

---

## 10. filter

```js
const deposits = movements.filter(function (mov, i, arr) {
  return mov > 0;         // return a BOOLEAN → true keeps the element
});
// [200, 450, 3000, 70, 1300]

const withdrawals = movements.filter(mov => mov < 0); // [-400, -650, -130]

// loop equivalent
const depositsFor = [];
for (const mov of movements) if (mov > 0) depositsFor.push(mov);
```

---

## 11. reduce

Boils the array down to **one value**. Callback: `(accumulator, current, index, array)`. Second argument = **initial value** of the accumulator.

```js
const balance = movements.reduce(function (acc, cur, i, arr) {
  console.log(`Iteration ${i}: ${acc}`);
  return acc + cur;   // returned value becomes acc in the next iteration
}, 0);                // start at 0
// 3840

const balance2 = movements.reduce((acc, cur) => acc + cur, 0);

// loop equivalent
let balance3 = 0;
for (const mov of movements) balance3 += mov;

// maximum value — acc holds the current max; start with the first element (NOT 0!)
const max = movements.reduce((acc, mov) => (acc > mov ? acc : mov), movements[0]); // 3000
```

Always set the initial value. Without it, reduce starts with the first element as `acc` (works for sums, but not for objects/other types).

---

## 12. Bankist: calcDisplayBalance

```js
const calcDisplayBalance = function (acc) {
  acc.balance = acc.movements.reduce((acc, mov) => acc + mov, 0); // store on the account for later use (transfer check)
  labelBalance.textContent = `${acc.balance}€`;
};
```

---

## 13. Challenge #2 — Dog ages

> dog ≤ 2 → human = 2 × age; else 16 + age × 4. Keep ≥ 18. Average.

```js
const calcAverageHumanAge = function (ages) {
  const humanAges = ages.map(age => (age <= 2 ? 2 * age : 16 + age * 4));
  const adults = humanAges.filter(age => age >= 18);

  // const average = adults.reduce((acc, age) => acc + age, 0) / adults.length;
  // trick: divide each element by length inside reduce (2+3)/2 === 2/2 + 3/2
  const average = adults.reduce((acc, age, i, arr) => acc + age / arr.length, 0);
  return average;
};
calcAverageHumanAge([5, 2, 4, 1, 15, 8, 3]);   // 44
calcAverageHumanAge([16, 6, 10, 5, 6, 1, 4]);  // 47.33
```

---

## 14. Chaining Methods

Chain when a method **returns an array** (`filter`, `map`, ...). `reduce` returns a value → must be **last**.

```js
const eurToUsd = 1.1;

// PIPELINE: filter → map → reduce
const totalDepositsUSD = movements
  .filter(mov => mov > 0)
  .map((mov, i, arr) => {
    // console.log(arr); // debugging tip: the 3rd param shows the array at this stage
    return mov * eurToUsd;
  })
  .reduce((acc, mov) => acc + mov, 0);
console.log(totalDepositsUSD); // 5522
```

Notes:
- Debug a chain by logging the `arr` parameter of the **next** method.
- Don't over-chain huge arrays (performance). Try to merge steps.
- **Bad practice** to chain methods that mutate (`splice`, `reverse`, `sort`) — mutation in the middle of a pipeline is confusing.

---

## 15. Bankist: calcDisplaySummary

```js
const calcDisplaySummary = function (acc) {
  const incomes = acc.movements
    .filter(mov => mov > 0)
    .reduce((acc, mov) => acc + mov, 0);
  labelSumIn.textContent = `${incomes}€`;

  const out = acc.movements
    .filter(mov => mov < 0)
    .reduce((acc, mov) => acc + mov, 0);
  labelSumOut.textContent = `${Math.abs(out)}€`;

  // interest: paid on each deposit, only if the interest is >= 1€
  const interest = acc.movements
    .filter(mov => mov > 0)
    .map(deposit => (deposit * acc.interestRate) / 100)
    .filter((int, i, arr) => int >= 1)
    .reduce((acc, int) => acc + int, 0);
  labelSumInterest.textContent = `${interest}€`;
};

// update everything at once (called after login, transfer, loan)
const updateUI = function (acc) {
  displayMovements(acc.movements);
  calcDisplayBalance(acc);
  calcDisplaySummary(acc);
};
```

---

## 16. Challenge #3 — Chained

```js
const calcAverageHumanAge = ages =>
  ages
    .map(age => (age <= 2 ? 2 * age : 16 + age * 4))
    .filter(age => age >= 18)
    .reduce((acc, age, i, arr) => acc + age / arr.length, 0);
```

---

## 17. find, findLast, findIndex, findLastIndex

**`find`** → the **first element** that passes the test (not an array). `undefined` if none.

```js
const firstWithdrawal = movements.find(mov => mov < 0); // -400  (filter would give [-400, -650, -130])

// most common use: find an object in an array of objects
const account = accounts.find(acc => acc.owner === 'Jessica Davis'); // account2 object
```

**`findLast`** (ES2023) → same but from the **end**.
```js
const lastWithdrawal = movements.findLast(mov => mov < 0); // -130
```

**`findIndex`** / **`findLastIndex`** → the **index** of the first/last element passing the test, or `-1`. (Like `indexOf`, but with a condition instead of a value.)
```js
const latestLargeMovementIndex = movements.findLastIndex(mov => Math.abs(mov) > 1000); // 7
console.log(`Your latest large movement was ${movements.length - latestLargeMovementIndex} movements ago`);
```

---

## 18. Bankist: Login, Transfer, Loan, Close

```js
let currentAccount; // state: who is logged in

// LOGIN
btnLogin.addEventListener('click', function (e) {
  e.preventDefault(); // button in a <form> → stop the page reload

  currentAccount = accounts.find(acc => acc.username === inputLoginUsername.value);

  // ?. → if no account found, currentAccount is undefined → no error, just false
  if (currentAccount?.pin === Number(inputLoginPin.value)) {
    labelWelcome.textContent = `Welcome back, ${currentAccount.owner.split(' ')[0]}`;
    containerApp.style.opacity = 1;

    inputLoginUsername.value = inputLoginPin.value = ''; // assignment is right-to-left
    inputLoginPin.blur();                                 // remove focus (cursor)

    updateUI(currentAccount);
  }
});

// TRANSFER
btnTransfer.addEventListener('click', function (e) {
  e.preventDefault();
  const amount = Number(inputTransferAmount.value);
  const receiverAcc = accounts.find(acc => acc.username === inputTransferTo.value);
  inputTransferAmount.value = inputTransferTo.value = '';

  if (
    amount > 0 &&
    receiverAcc &&
    currentAccount.balance >= amount &&
    receiverAcc?.username !== currentAccount.username
  ) {
    currentAccount.movements.push(-amount);
    receiverAcc.movements.push(amount);
    updateUI(currentAccount);
  }
});

// LOAN: granted if at least one deposit >= 10% of the request → some()
btnLoan.addEventListener('click', function (e) {
  e.preventDefault();
  const amount = Number(inputLoanAmount.value);

  if (amount > 0 && currentAccount.movements.some(mov => mov >= amount * 0.1)) {
    currentAccount.movements.push(amount);
    updateUI(currentAccount);
  }
  inputLoanAmount.value = '';
});

// CLOSE ACCOUNT: findIndex + splice
btnClose.addEventListener('click', function (e) {
  e.preventDefault();

  if (
    inputCloseUsername.value === currentAccount.username &&
    Number(inputClosePin.value) === currentAccount.pin
  ) {
    const index = accounts.findIndex(acc => acc.username === currentAccount.username);
    accounts.splice(index, 1);      // delete from the array
    containerApp.style.opacity = 0; // hide UI (log out)
  }
  inputCloseUsername.value = inputClosePin.value = '';
});

// SORT: state variable toggled on each click
let sorted = false;
btnSort.addEventListener('click', function (e) {
  e.preventDefault();
  displayMovements(currentAccount.movements, !sorted);
  sorted = !sorted;
});
```

Key ideas: `e.preventDefault()` for form buttons (also makes Enter key submit work); `find` for lookups; keep app **state** (`currentAccount`, `sorted`) in variables.

---

## 19. some and every

Return a **boolean**.

```js
// includes → EQUALITY only
movements.includes(-130);              // true

// some → any element passes the CONDITION?
movements.some(mov => mov === -130);   // true (same as includes)
movements.some(mov => mov > 0);        // true — any deposit?

// every → ALL elements pass?
movements.every(mov => mov > 0);           // false
account4.movements.every(mov => mov > 0);  // true

// reuse a callback (DRY)
const deposit = mov => mov > 0;
movements.some(deposit);
movements.every(deposit);
movements.filter(deposit);
```

---

## 20. flat and flatMap

ES2019. **`flat(depth = 1)`** removes nesting.

```js
const arr = [[1, 2, 3], [4, 5, 6], 7, 8];
arr.flat();     // [1, 2, 3, 4, 5, 6, 7, 8]

const arrDeep = [[[1, 2], 3], [4, [5, 6]], 7, 8];
arrDeep.flat(2); // [1, 2, 3, 4, 5, 6, 7, 8]  → depth 2

// all movements of all accounts summed
const overalBalance = accounts
  .map(acc => acc.movements)   // [[...], [...], [...], [...]]
  .flat()                      // [...]
  .reduce((acc, mov) => acc + mov, 0);

// flatMap = map + flat(1) in one step (better performance). Only ONE level deep.
const overalBalance2 = accounts
  .flatMap(acc => acc.movements)
  .reduce((acc, mov) => acc + mov, 0);
```

---

## 21. Challenge #4 — Dog breeds

```js
const breeds = [
  { breed: 'German Shepherd', averageWeight: 32, activities: ['fetch', 'swimming'] },
  { breed: 'Dalmatian', averageWeight: 24, activities: ['running', 'fetch', 'agility'] },
  { breed: 'Labrador', averageWeight: 28, activities: ['swimming', 'fetch'] },
  { breed: 'Beagle', averageWeight: 12, activities: ['digging', 'fetch'] },
  { breed: 'Husky', averageWeight: 26, activities: ['running', 'agility', 'swimming'] },
  { breed: 'Bulldog', averageWeight: 36, activities: ['sleeping'] },
  { breed: 'Poodle', averageWeight: 18, activities: ['agility', 'fetch'] },
];

// 1.
const huskyWeight = breeds.find(breed => breed.breed === 'Husky').averageWeight; // 26

// 2.
const dogBothActivities = breeds.find(
  breed => breed.activities.includes('fetch') && breed.activities.includes('running')
).breed; // Dalmatian

// 3.
const allActivities = breeds.flatMap(breed => breed.activities);

// 4.
const uniqueActivities = [...new Set(allActivities)];

// 5. other activities of swimming breeds
const swimmingAdjacent = [
  ...new Set(
    breeds
      .filter(breed => breed.activities.includes('swimming'))
      .flatMap(breed => breed.activities)
      .filter(activity => activity !== 'swimming')
  ),
]; // ['fetch', 'running', 'agility']

// 6.
console.log(breeds.every(breed => breed.averageWeight > 10)); // true

// 7. "active" = 3+ activities
console.log(breeds.some(breed => breed.activities.length >= 3)); // true

// BONUS
const fetchWeights = breeds
  .filter(breed => breed.activities.includes('fetch'))
  .map(breed => breed.averageWeight);
const heaviestFetchBreed = Math.max(...fetchWeights); // 32
```

---

## 22. Sorting Arrays

`sort()` **mutates** the array and sorts as **strings** by default.

```js
// strings → alphabetical, fine
const owners = ['Jonas', 'Zach', 'Adam', 'Martha'];
owners.sort(); // ['Adam', 'Jonas', 'Martha', 'Zach']  (owners is changed)

// numbers → WRONG by default (compares "-130" vs "1300" as strings)
movements.sort(); // [-130, -400, -650, 1300, 200, 3000, 450, 70]

// pass a compare function (a, b) → a = current, b = next
//   return < 0 → a before b (keep order)
//   return > 0 → b before a (switch)
movements.sort((a, b) => {
  if (a > b) return 1;
  if (a < b) return -1;
});

// shorthand — works because the SIGN of a - b is what matters
movements.sort((a, b) => a - b); // ascending  [-650, -400, -130, 70, 200, 450, 1300, 3000]
movements.sort((a, b) => b - a); // descending
```

Mixed arrays (strings + numbers) → don't sort them.

---

## 23. Array Grouping

ES2024. `Object.groupBy(array, callback)` → an **object** whose keys are the returned group names.

```js
const groupedMovements = Object.groupBy(movements, movement =>
  movement > 0 ? 'deposits' : 'withdrawals'
);
// { deposits: [200, 450, 3000, 70, 1300], withdrawals: [-400, -650, -130] }

const groupedByActivity = Object.groupBy(accounts, account => {
  const movementCount = account.movements.length;
  if (movementCount >= 8) return 'very active';
  if (movementCount >= 4) return 'active';
  if (movementCount >= 1) return 'moderate';
  return 'inactive';
});

// group by a property (destructure the param)
const groupedAccounts = Object.groupBy(accounts, ({ type }) => type);
// { premium: [acc1, acc3], standard: [acc2], basic: [acc4] }
```

---

## 24. Creating & Filling Arrays

```js
const arr = [1, 2, 3, 4, 5, 6, 7];
new Array(1, 2, 3, 4, 5, 6, 7); // same

// ⚠️ ONE number argument → empty array of that LENGTH (weird behaviour)
const x = new Array(7);   // [empty × 7]
// x.map(() => 5)         // ❌ does nothing on empty slots

// fill(value, start, end) → MUTATES
x.fill(1, 3, 5);          // [empty, empty, empty, 1, 1, empty, empty]
x.fill(1);                // [1, 1, 1, 1, 1, 1, 1]
arr.fill(23, 2, 6);       // [1, 2, 23, 23, 23, 23, 7]

// Array.from(iterableOrArrayLike, mapFn) → the clean way to build arrays
const y = Array.from({ length: 7 }, () => 1);         // [1, 1, 1, 1, 1, 1, 1]
const z = Array.from({ length: 7 }, (_, i) => i + 1); // [1, 2, 3, 4, 5, 6, 7]

// real use: NodeList (array-like) → real array, with a map step
labelBalance.addEventListener('click', function () {
  const movementsUI = Array.from(
    document.querySelectorAll('.movements__value'),
    el => Number(el.textContent.replace('€', ''))
  );
  console.log(movementsUI);

  const movementsUI2 = [...document.querySelectorAll('.movements__value')]; // also works, but then map separately
});
```

---

## 25. Non-Destructive Alternatives

ES2023. Same as the mutating methods but return a **new array** and leave the original alone.

| mutating | non-destructive |
|---|---|
| `reverse()` | `toReversed()` |
| `sort()` | `toSorted()` |
| `splice()` | `toSpliced()` |
| `arr[i] = v` | `with(i, v)` |

```js
const reversedMov = movements.toReversed();
const sortedMov = movements.toSorted((a, b) => a - b);
const spliced = movements.toSpliced(1);       // removes from index 1 → new array
const newMovements = movements.with(1, 2000); // replace index 1 → new array
console.log(movements); // unchanged
```

---

## 26. Which Array Method to Use?

Ask: **"I want..."**

| Goal | Method |
|---|---|
| **Mutate original** — add | `push` (end), `unshift` (start) |
| — remove | `pop` (end), `shift` (start), `splice` (any) |
| — others (⚠️ usually avoid) | `reverse`, `sort`, `fill` |
| **New array** — same length, transformed | `map` |
| — filtered by condition | `filter` |
| — portion of original | `slice` |
| — one item replaced | `with` |
| — reversed / sorted / with deleted items | `toReversed` / `toSorted` / `toSpliced` |
| — flattened | `flat`, `flatMap` |
| — joined with another | `concat` (or `[...a, ...b]`) |
| **An index** — by value | `indexOf` |
| — by condition | `findIndex`, `findLastIndex` |
| **An element** — by condition | `find`, `findLast` |
| — by position | `at` |
| **Know if includes** — by value | `includes` |
| — by condition | `some` (any), `every` (all) |
| **A string** | `join` |
| **A single value** (number, string, object, even a new array) | `reduce` |
| **Just loop** (no new array) | `forEach` |

**More tools:**
- Group by category → `Object.groupBy(arr, fn)`
- New array from scratch → `Array.from({ length: n }, fn)`
- n empty positions → `new Array(n)` + `.fill()`
- Join arrays → `[...arr1, ...arr2]`
- Unique values → `[...new Set(arr)]`
- Unique values in both → `[...new Set(arr1).intersection(new Set(arr2))]`

---

## 27. Array Methods Practice

```js
// 1. total deposits across all accounts
const bankDepositSum = accounts
  .flatMap(acc => acc.movements)
  .filter(mov => mov > 0)
  .reduce((sum, cur) => sum + cur, 0);

// 2. count deposits >= 1000 — with reduce as a counter
// const numDeposits1000 = accounts.flatMap(acc => acc.movements).filter(mov => mov >= 1000).length;
const numDeposits1000 = accounts
  .flatMap(acc => acc.movements)
  .reduce((count, cur) => (cur >= 1000 ? ++count : count), 0);
// ⚠️ count++ returns the OLD value → use ++count (prefix) or count + 1

// 3. reduce to an OBJECT, then destructure
const { deposits, withdrawals } = accounts
  .flatMap(acc => acc.movements)
  .reduce(
    (sums, cur) => {
      sums[cur > 0 ? 'deposits' : 'withdrawals'] += cur; // bracket notation with a computed key
      return sums;                                       // must return the accumulator!
    },
    { deposits: 0, withdrawals: 0 }
  );

// 4. title case: "this is a nice title" → "This Is a Nice Title"
const convertTitleCase = function (title) {
  const capitalize = str => str[0].toUpperCase() + str.slice(1);
  const exceptions = ['a', 'an', 'and', 'the', 'but', 'or', 'on', 'in', 'with'];

  const titleCase = title
    .toLowerCase()
    .split(' ')
    .map(word => (exceptions.includes(word) ? word : capitalize(word)))
    .join(' ');

  return capitalize(titleCase); // first word always capitalized
};
convertTitleCase('and here is another title with an EXAMPLE'); // And Here Is Another Title with an Example
```

---

## 28. Challenge #5 — Dog food

> recFood = weight ** 0.75 * 28. "Okay" = within ±10% of recFood.

```js
const dogs = [
  { weight: 22, curFood: 250, owners: ['Alice', 'Bob'] },
  { weight: 8, curFood: 200, owners: ['Matilda'] },
  { weight: 13, curFood: 275, owners: ['Sarah', 'John', 'Leo'] },
  { weight: 18, curFood: 244, owners: ['Joe'] },
  { weight: 32, curFood: 340, owners: ['Michael'] },
];

// 1. add a property to each object → forEach (no new array)
dogs.forEach(dog => (dog.recFood = Math.floor(dog.weight ** 0.75 * 28)));

// 2. Sarah's dog (owners is an array → includes)
const dogSarah = dogs.find(dog => dog.owners.includes('Sarah'));
console.log(`Sarah's dog eats too ${dogSarah.curFood > dogSarah.recFood ? 'much' : 'little'}`);

// 3. owners arrays
const ownersTooMuch = dogs.filter(dog => dog.curFood > dog.recFood).flatMap(dog => dog.owners);
const ownersTooLittle = dogs.filter(dog => dog.curFood < dog.recFood).flatMap(dog => dog.owners);

// 4.
console.log(`${ownersTooMuch.join(' and ')}'s dogs eat too much!`);
console.log(`${ownersTooLittle.join(' and ')}'s dogs eat too little!`);

// 5. any exact?
console.log(dogs.some(dog => dog.curFood === dog.recFood));

// 6. all okay? (reusable callback)
const checkEatingOkay = dog => dog.curFood < dog.recFood * 1.1 && dog.curFood > dog.recFood * 0.9;
console.log(dogs.every(checkEatingOkay));

// 7.
const dogsEatingOkay = dogs.filter(checkEatingOkay);

// 8. group by portion
const dogsGroupedByPortion = Object.groupBy(dogs, dog => {
  if (dog.curFood > dog.recFood) return 'too-much';
  else if (dog.curFood < dog.recFood) return 'too-little';
  else return 'exact';
});

// 9. group by number of owners
const dogsGroupedByOwners = Object.groupBy(dogs, dog => `${dog.owners.length}-owners`);

// 10. sort without mutating
const dogsSorted = dogs.toSorted((a, b) => a.recFood - b.recFood);
```

---

## 29. Cheat Sheet

```js
// callbacks get (element, index, array)  — reduce gets (acc, element, index, array)

// NO mutation → new array
arr.slice(s, e)  arr.concat(b)  arr.map(fn)  arr.filter(fn)  arr.flat(d)  arr.flatMap(fn)
arr.toReversed()  arr.toSorted(cmp)  arr.toSpliced(s, n)  arr.with(i, v)

// MUTATE
arr.push/pop/shift/unshift  arr.splice(s, n)  arr.reverse()  arr.sort(cmp)  arr.fill(v, s, e)

// single value
arr.reduce((acc, cur) => ..., init)   // ALWAYS give init
arr.find(fn) / findLast(fn)           // element or undefined
arr.findIndex(fn) / findLastIndex(fn) // index or -1
arr.indexOf(v)  arr.includes(v)       // by value
arr.some(fn)  arr.every(fn)           // booleans
arr.at(-1)                            // last element
arr.join(sep)                         // string

// loop
arr.forEach((el, i) => ...)           // no break, no return value
for (const [i, el] of arr.entries())  // break/continue OK

// sort numbers
arr.sort((a, b) => a - b)   // asc
arr.sort((a, b) => b - a)   // desc

// build / group
Array.from({ length: n }, (_, i) => i + 1)
Array.from(nodeList, el => ...)   or   [...nodeList]
new Array(n).fill(0)
Object.groupBy(arr, el => 'groupName')
[...new Set(arr)]   Math.max(...arr)

// DOM used in Bankist
el.innerHTML = ''                              // clear
el.insertAdjacentHTML('afterbegin', html)      // add HTML
e.preventDefault()                             // form button
input.blur()                                   // lose focus
el.style.opacity = 1 / 0                       // show / hide
```
