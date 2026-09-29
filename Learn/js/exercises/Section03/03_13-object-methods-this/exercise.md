# 03.13 — Object Methods & `this`: Car rental contract

> **Main topic:** functions as object properties (methods), `this` = the object that calls the method, storing a computed value on the object, the shorthand syntax — [JS_S03.md §13](../../../md/JS_S03.md#13-object-methods--this)
> **Also uses:** ternary (S02 §21), arrow functions and `this` (S03 §4), DOM events and `textContent` (S07 §2–3)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A car rental agency keeps each contract as an object. The object computes its own total and writes its own summary with methods that use `this`. You see why a method should read its data from `this` and not ask for it again, how an arrow function breaks `this`, and how a stored ("cached") total can become wrong when the data changes. At the end, the page shows a live contract with a button and a checkbox.

## Revise first (10 min)

- [S03 §13 Object Methods & this](../../../md/JS_S03.md#13-object-methods--this): `calcAge`, `getSummary`, the bullet points, and the variant with the cache check.
- [S03 §4](../../../md/JS_S03.md#4-arrow-functions): "arrow functions have no own `this`".

## Starting point

- `script.js`: `'use strict';` and the `rental` object with 6 data properties. You add the methods **inside** this object literal.
- `index.html`: the contract card: `.c-customer`, `.c-car`, `.c-days`, `.c-total`, `.c-summary`, a `.btn-extend` button and an `#insurance` checkbox. It loads `script.js` with `defer`.
- `style.css`: finished.

**The price:** total = days × (price per day + insurance per day). The insurance per day counts only if `hasInsurance` is `true`.

## Tasks

### Task 1 — A method that stores its result

Add `calcTotal` to `rental`, with the syntax `calcTotal: function () { … }`. It computes the total from `this`, stores it in a new property `this.total`, and returns it.

Log these 4 lines, in this order:

```
undefined
1600
1600
1600
```

1. `rental.total` **before** any call
2. `rental.calcTotal()`
3. `rental.total` after the call
4. the same method called with **brackets**

Answer in a comment: a bad version would be `calcTotal(days, pricePerDay)`, with parameters. Why is it bad? And in `waitingList.push('Sara')`, which object is `this` inside `push`?

### Task 2 — A method that calls another method

Add `getSummary` with the **shorthand** syntax `getSummary() { … }`. It returns one sentence. It gets the total by calling `this.calcTotal()`, and uses a ternary for `with` / `without`:

```
Imane rents a Dacia Duster for 4 days: 1600 DH, with insurance.
```

### Task 3 — An arrow function as a method

Add `getLabel` as an **arrow** function: `getLabel: () => …`, which returns `` `${this.customer} · ${this.car}` ``. Log `rental.getLabel()`:

```
undefined · undefined
```

Write in a comment why, then rewrite it with the shorthand syntax:

```
Imane · Dacia Duster
```

### Task 4 — The stale cache

1. Change `calcTotal` to the lesson's cache version: it computes `this.total` **only if** it's still `undefined`, then returns it.
2. The customer keeps the car longer: set `rental.days = 6;` and log `getSummary()`:

```
Imane rents a Dacia Duster for 6 days: 1600 DH, with insurance.
```

6 days, but the price of 4! Write in a comment why.

3. Fix it the right way: add a method `extend(extraDays)` that adds the days **and** clears the stored total (sets it back to `undefined`). Delete the `rental.days = 6;` line and its log (they were only there to show the bug), then call `rental.extend(4)` and log `getSummary()`:

```
Imane rents a Dacia Duster for 8 days: 3200 DH, with insurance.
```

4. Add `setInsurance(value)` the same way: it sets `hasInsurance` and clears the stored total.

### Task 5 — The live contract

Write `render()`: it fills `.c-customer`, `.c-car`, `.c-days`, `.c-total` and `.c-summary` from `rental` (the total and the summary come from the methods), and sets the checkbox to `rental.hasInsurance`. Call it once at the end of the file.

- `.btn-extend`: `rental.extend(1)`, then `render()`
- `#insurance` (`change` event): `rental.setInsurance(…)` with the checkbox's `checked`, then `render()`

| Action | Days | Total | Summary ends with |
|---|---|---|---|
| Page load | 8 | 3200 DH | `with insurance.` |
| Click **+1 day** | 9 | 3600 DH | `with insurance.` |
| Untick **Insurance** | 9 | 3150 DH | `without insurance.` |

## Rules

- All methods are written **inside** the object literal.
- Methods read their data from `this`. Never write `rental.` inside a method.
- The data only changes through `extend` and `setInsurance` after Task 4 (no more `rental.days = …`).
- `getSummary` gets the total from `this.calcTotal()`, never from `this.total` directly.

## Expected result

**Console:**

```
undefined
1600
1600
1600
Imane rents a Dacia Duster for 4 days: 1600 DH, with insurance.
Imane · Dacia Duster
Imane rents a Dacia Duster for 8 days: 3200 DH, with insurance.
```

(The `undefined · undefined` line from Task 3 and the stale line from Task 4 step 2 are not in the final output.)

**Page:** the 3 rows of the Task 5 table.

## Done when

- [ ] Task 1: `calcTotal` stores and returns, the 4 lines, and the 2 answers
- [ ] Task 2: `getSummary` with the shorthand syntax, calling `this.calcTotal()`
- [ ] Task 3: the arrow `this` problem shown, explained and fixed
- [ ] Task 4: the stale cache explained, `extend` and `setInsurance` fix it
- [ ] Task 5: the contract updates with the button and the checkbox
- [ ] Rules: no `rental.` inside methods

## Bonus (optional)

Create a second contract `rental2` for `Hamza` (a `Kia Picanto`, 250 DH/day, insurance 30 DH/day, 3 days, no insurance) **without** copying the methods: give it the methods of `rental` by assignment (`rental2.getSummary = rental.getSummary;` and the others). Its summary must say `Hamza rents a Kia Picanto for 3 days: 750 DH, without insurance.` That works only because the methods use `this`. (The next exercise goes further.)

## Hints

<details><summary>Task 1</summary>

`this.total = this.days * (…);` then `return this.total;`. Inside the `( )`, a ternary picks `this.insurancePerDay` or `0`.
The data is already in the object. Asking for it again as parameters repeats it, and the two copies can disagree.

</details>

<details><summary>Task 3</summary>

An arrow function has no `this` of its own: it takes `this` from the code around it. Here that's the top level of the script, where `this` is `window`, and `window.customer` doesn't exist.

</details>

<details><summary>Task 4</summary>

The cache check says "compute only once". After the first call, `this.total` is `1600`, so changing `days` changes nothing. Any method that changes the data must also clear the stored result.

</details>

<details><summary>Task 5</summary>

`document.querySelector('#insurance').checked = rental.hasInsurance;` sets the box. In the `change` handler, read `.checked` from the same element.

</details>
