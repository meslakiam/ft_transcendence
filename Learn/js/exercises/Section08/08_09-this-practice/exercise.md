# 08.09 — `this` in Practice: Library members

> **Main topic:** `this` in real code: a method reading its own object, method borrowing, and the 3 everyday ways to **lose** `this`: taking the method out, passing it to a timer, passing it to an event listener — [JS_S08.md §9](../../../md/JS_S08.md#9-this-in-practice)
> **Also uses:** `bind` (S10 §7), `setTimeout` (S12 §11), click events (S07 §3)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A library app stores members as objects with methods. The methods work when you call them normally, and break as soon as you hand them to someone else: another variable, a timer, a button. You reproduce each break, read the error, and fix it in 2 ways (an arrow wrapper and `bind`). This is the `this` bug you will meet most often in real apps.

## Revise first (10 min)

- [S08 §9 this in Practice](../../../md/JS_S08.md#9-this-in-practice): method borrowing (`matilda`), and `const f = jonas.calcAge; f();`.
- [S08 §8](../../../md/JS_S08.md#8-the-this-keyword): the table.
- [S10 §7 bind](../../../md/JS_S10.md#7-bind): `bind` returns a new function with `this` fixed.

## Starting point

- `index.html`: a member card with `.m-name`, `.m-status` and a `.btn-renew` button. It loads `script.js` with `defer`.
- `script.js`: `'use strict';`, `CURRENT_YEAR`, the `sara` object (data only, with a TODO where the methods go), and the `omar` object.
- `style.css`: finished.

## Tasks

### Task 1 — 3 methods

Add to `sara`:
- `calcYears` (with the syntax `calcYears: function () {…}`): returns `CURRENT_YEAR - this.joined`
- `greet()`: logs `Hi <name>, member for <years> years`, getting the years from `this.calcYears()`
- `renew()`: adds 1 to `this.renewals`, then writes `<name>: renewed <renewals>×` into `.m-status`

Log `` `${sara.name}: ${sara.calcYears()} years` ``:

```
Sara: 7 years
```

### Task 2 — Borrowing

Give `calcYears` to `omar` by assignment (no copy of the code), and log his years. Then check it's the **same** function:

```
Omar: 2 years
Same function: true
```

Write in a comment: one function, 2 results. What decided `this` each time?

### Task 3 — Lost #1: the method taken out

1. `const years = sara.calcYears;` then call `years()` and write the error in a comment. Comment the call out.
2. Fix it with `bind`: create `saraYears` from `sara.calcYears` with `this` fixed to `sara`, and log:

```
Bound: 7 years
```

### Task 4 — Lost #2: a timer callback

1. Write `setTimeout(sara.greet, 1000);`. After 1 second, the console shows a red error. Write it in a comment. Why? You didn't call `greet()` yourself: who did, and how?
2. Fix it with an **arrow wrapper**: the timer calls an arrow, and the arrow calls `sara.greet()` normally.

```
Hi Sara, member for 7 years
```

(1 second after the other lines.)

### Task 5 — Lost #3: an event listener

1. Attach `sara.renew` **directly**: `btn.addEventListener('click', sara.renew);`. Click the button: the card says `: renewed NaN×`. Write in a comment what `this` was inside `renew`, and why every part of the text is wrong.
2. Fix it (arrow wrapper **or** `bind`, your choice). Click twice: `Sara: renewed 2×`.

## Rules

- Methods read their data with `this`, never with `sara.`.
- `omar` never gets a copy of the code: only the assignment of the same function.
- Every error test is commented out once written down: the final file runs with no red error.

## Expected result

**Console:**

```
Sara: 7 years
Omar: 2 years
Same function: true
Bound: 7 years
Hi Sara, member for 7 years
```

**Page:** 2 clicks on **Renew membership** → `Sara: renewed 2×`.

The errors you wrote down:
- Task 3: `TypeError: Cannot read properties of undefined (reading 'joined')`
- Task 4: `TypeError: this.calcYears is not a function`
- Task 5: no error, just `: renewed NaN×` on the card

## Done when

- [ ] Task 1: 3 methods with `this`
- [ ] Task 2: the borrowed method, and what decides `this`
- [ ] Task 3: the extracted method error, and the `bind` fix
- [ ] Task 4: the timer error explained, and the arrow wrapper fix
- [ ] Task 5: the listener bug explained, and fixed
- [ ] Rules: the final file runs with no error

## Bonus (optional)

Why does the timer error say `this.calcYears is not a function`, and not "Cannot read properties of undefined"? Log `this` inside a plain `setTimeout(function () { console.log(this); }, 0)` in the browser, then in Node (`node script.js`). The browser's timer calls your callback with `this = window`, even in strict mode.

## Hints

<details><summary>Task 3</summary>

`years()` is a simple call: in strict mode `this` is `undefined`. `sara.calcYears.bind(sara)` returns a **new** function whose `this` is always `sara`.

</details>

<details><summary>Task 4</summary>

`setTimeout(sara.greet, …)` passes the function **value** only; the link to `sara` is lost. Later, the timer calls it as a plain function. `setTimeout(() => sara.greet(), 1000)` calls it **as a method** again.

</details>

<details><summary>Task 5</summary>

In a listener, `this` is the element the listener is attached to: the button. `button.name` is an empty string, and `button.renewals` doesn't exist: `undefined + 1` is `NaN`.

</details>
