# 08.10 TS — The Compiler Knows the Pitfalls: Atlas FC scoreboard, typed

> **TS part of:** [08.10 — Regular Functions vs Arrow Functions](../exercise.md) (the same club and methods; do the JS part first)
> **Main topic:** both pitfalls of the lesson are compile errors with `noImplicitThis`: an arrow used as a method (`TS7041`, "captures the global value of `this`") and a regular callback inside a method (`TS2683`); and `arguments` makes TypeScript blind, so a **typed rest parameter** replaces it — [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), [TS_S05.md §6](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list)
> **Also uses:** arrow functions (TS_S05 §3), argument count (TS_S05 §4), `any` (TS_S02 §5), regular vs arrow (JS S08 §10)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part, each pitfall needed a run to show up, and the arrow method even greeted the wrong club once a global `var club` existed. Here you write the same broken methods and TypeScript stops each one before the page loads, with a message that explains it. You fix them the same way as the JS part (shorthand methods, `self`, arrow callbacks), and you find out that TypeScript doesn't accept the old `arguments` trick at the call site: the typed rest parameter is the only version that both compiles and keeps its types. You train recognizing the 2 `this` errors as the 2 pitfalls.

## Revise first (10 min)

- [JS S08 §10 Regular Functions vs Arrow Functions](../../../../md/JS_S08.md#10-regular-functions-vs-arrow-functions): the 2 pitfalls and `arguments`.
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `noImplicitThis`.
- [TS_S05 §6 Rest Parameters](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list): `(...numbers: number[])`.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `team` object of the JS part (`club`, `players`, `goals`), with a TODO where the methods go, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_10-regular-vs-arrow/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Pitfall 1: an arrow as a method

1. Add ``introArrow: () => `Welcome to ${this.club}` ``, like the JS part. Run `tsc` and write the errors. What does the first message say about where the arrow's `this` comes from? (In the JS part, a global `var club` made it greet another club.)
2. Delete it, and write `intro()` with the shorthand syntax:

```
Welcome to Atlas FC
```

### Task 2 — Pitfall 2: a callback inside a method

1. Add `printPlayersBroken()` with a **regular** `forEach` callback that reads `this.club`. Run `tsc`: write the error. Why can't TypeScript type `this` there? Delete the method.
2. Write `printPlayersSelf()` (`const self = this;`) and `printPlayers()` (an arrow callback). Hover over `self`, and over `this` inside the arrow: what type do they have?

```
Hamza plays for Atlas FC
Yassine plays for Atlas FC
Reda plays for Atlas FC
Hamza plays for Atlas FC
Yassine plays for Atlas FC
Reda plays for Atlas FC
```

### Task 3 — Pitfall 2 again: a helper inside a method

Write `topScorer()` with an **arrow** helper `check(i: number)`, like the JS part:

```
Top scorer: Hamza (3 goals)
```

Change `check` to a regular function expression for a moment: write the error. Put the arrow back.

### Task 4 — `arguments` vs a typed rest parameter

1. Write `totalGoals` like the JS part: a regular function expression with **no parameters** that loops over `arguments`. Call `totalGoals(3, 1, 2)`: run `tsc` and write the error. Why does TypeScript refuse a call that works in JavaScript?
2. Hover over `arguments[i]` inside the loop: what type? What does that do to the sum's type?
3. Write the arrow `totalArrow` with `arguments`: write the error.
4. Delete these 2, and write `totalGoals` as an arrow with a typed rest parameter `(...goals: number[])` and `reduce`. Hover over it. Log:

```
Match day 1: 6 goals
Match day 2: 16 goals
```

### Task 5 — The summary

Fill the table of the JS part in a comment, with one more row: **What TypeScript says** when you use each kind of function in the wrong place.

## Rules

- Methods use the shorthand syntax, never arrows.
- Callbacks and helpers **inside** methods are arrows (except the `self` version).
- No `any`, no `arguments`. Every error test is deleted once written down.

## Expected result

`tsc` prints nothing. **Console:**

```
Welcome to Atlas FC
Hamza plays for Atlas FC
Yassine plays for Atlas FC
Reda plays for Atlas FC
Hamza plays for Atlas FC
Yassine plays for Atlas FC
Reda plays for Atlas FC
Top scorer: Hamza (3 goals)
Match day 1: 6 goals
Match day 2: 16 goals
```

(`Welcome to undefined` and the `arguments` versions of the JS part don't compile here.)

## Done when

- [ ] Task 1: `TS7041` read and explained, and `intro()`
- [ ] Task 2: `TS2683` for the regular callback, the `self` and arrow fixes, and their types
- [ ] Task 3: an arrow helper inside a method, and the error with a regular one
- [ ] Task 4: the `arguments` call error, `any` from `arguments`, the arrow error, and the typed rest version
- [ ] Task 5: the table with TypeScript's row
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add `celebrate()`: 1 second later (`setTimeout`), it logs `⚽ GOAL for <club>!`. Write it once with a regular callback inside `setTimeout` and once with an arrow. Which one does `tsc` accept? Is it the same error as Task 2?

## Hints

<details><summary>Task 1</summary>

An arrow takes `this` from around it: around `team` is the top level of the file. TypeScript names it: "the global value of `this`" ([TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), `noImplicitThis`).

</details>

<details><summary>Task 2</summary>

`forEach` calls the callback as a plain function, so its `this` has no type (`TS2683`). In a method of `team`, `this` is the object; `const self = this;` and an arrow both keep that type.

</details>

<details><summary>Task 4</summary>

TypeScript reads the parameter list to know how many arguments a function takes: none here, so 3 is too many (`TS2554`). `arguments` holds values of **any** type, so TypeScript can't check them. `(...goals: number[]) => goals.reduce(…)` says "any number of numbers" ([TS_S05 §6](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list)).

</details>
