# 17.11 — Review: writing clean and modern JavaScript

> **Main topic:** the course's good practices in one list: **readable code** (descriptive names for what variables contain and what functions do, no "clever" code); **general** (DRY, don't pollute the global scope, no `var`, `===`); **functions** (one job, max 3 parameters, default parameters, same return type, arrows when clearer); **OOP** (classes, encapsulation, chaining, no arrow functions as methods); **avoid nesting** (guard clauses, ternaries / logical operators, array methods instead of `for`); **async** (async/await, parallel, handle errors) — [JS_S17.md §11](../../../md/JS_S17.md#11-review-writing-clean-and-modern-javascript)
> **Also uses:** everything of the course: destructuring (S09), array methods (S11), classes and private fields (S14)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console

## Goal

Do a code review like on a team: 8 short snippets that **work**, but each breaks at least one rule from the lesson. Name the rule, then rewrite the snippet so it's clean and gives the same result (one of them has a real bug to fix too).

## Revise first (10 min)

- [S17 §11 Review: Writing Clean and Modern JavaScript](../../../md/JS_S17.md#11-review-writing-clean-and-modern-javascript): the 6 groups of rules.

## Starting point

- `script.js`: 8 numbered snippets, each logging one line.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Snippets 1 and 2: names, `var`, `==`

Snippet 1: which rules? Rewrite it with names that say what the numbers are (a tea price and a number of cups). Snippet 2: rewrite it with a strong check (convert `guests` first).

### Task 2 — Snippet 3: one job per function

`doStuff` has a bad name, a `var`, a `for` loop, and does 2 jobs (it computes **and** logs). Split it into a pure `getPaidTotal(orders)` (array methods, no loop) and a log line outside it.

### Task 3 — Snippet 4: too many parameters

6 parameters, manual defaults, and `+` string building. Rewrite `bookTable` to take **one** object (destructured in the parameter, with default values) and return a template literal. Call it with an object.

### Task 4 — Snippet 5: nesting

Rewrite `canServe` with a guard clause and no `else`: 2 lines in the function body.

### Task 5 — Snippet 6: `if` / `else` for a value

One `const` with a ternary.

### Task 6 — Snippet 7: an arrow function as a method

It logs `7: Welcome to ` with nothing after it. Why? (What is `this` in an arrow function here?) Fix it with a real method.

### Task 7 — Snippet 8: mutation from outside

The balance went negative because any code can change it. Rewrite it as a `Wallet` class with a **private** balance and a `withdraw(amount)` method that refuses when there's not enough money (it logs `Not enough money` and changes nothing), and a getter or method to read the balance.

### Task 8 — Run and compare

Your clean versions must log:

```
1: 36
2: Table for 4
3: Paid total: 27 DH
4: Salma (0612345678) · 2026-10-02 20:00 · 2 guests · terrace
5: true false false
6: 3 items
7: Welcome to Café Atlas
8: Not enough money · balance 100
```

## Rules

- No `var`, no `==`, no `for` loops, no `+` string building in your versions.
- Keep each old snippet as a comment above its new version.

## Expected result

The old snippets log `7: Welcome to ` (nothing after "to": in a browser script, `this` there is `window`, and `window.name` is an empty string) and `8: balance -50`. Your versions log the 8 lines of Task 8.

## Done when

- [ ] Task 1: descriptive names, `const`, `===`
- [ ] Task 2: a function with one job, array methods
- [ ] Task 3: one object parameter with defaults
- [ ] Task 4: a guard clause
- [ ] Task 5: a ternary
- [ ] Task 6: the arrow-method bug explained and fixed
- [ ] Task 7: encapsulated balance
- [ ] Task 8: the same results, the 2 bugs fixed

## Bonus (optional)

Find the rule that none of the 8 snippets broke (look at the **Asynchronous code** group), and write a 9th snippet that breaks it, with its clean version.

## Hints

<details><summary>Task 3</summary>

Destructuring in the parameter list can give defaults: `{ name, phone, date, time, guests = 2, terrace = false }`.

</details>

<details><summary>Task 6</summary>

An arrow function has no `this` of its own: it uses the `this` of the code around the object literal (the top level of the script), not the object.

</details>
