# 08.10 — Regular Functions vs Arrow Functions: Atlas FC scoreboard

> **Main topic:** when to use a regular function and when an arrow: arrows as methods (never), callbacks and helpers inside methods (arrows are perfect), the old `self = this` trick, and the `arguments` keyword — [JS_S08.md §10](../../../md/JS_S08.md#10-regular-functions-vs-arrow-functions)
> **Also uses:** `forEach` (S11 §3), rest parameters and `reduce` (S09 §4, S11 §11), `var` on `window` (S08 §7)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console (**not** Node: Task 1 needs `window`)

## Goal

A football club object shows its players, its top scorer and the goals of a match day. Each method hits one of the lesson's pitfalls: an arrow method that reads the **wrong object**, a `forEach` callback that loses `this`, and an arrow that has no `arguments`. You write the broken version first, read what goes wrong, then fix it the right way. At the end you fill the summary table yourself.

## Revise first (10 min)

- [S08 §10 Regular Functions vs Arrow Functions](../../../md/JS_S08.md#10-regular-functions-vs-arrow-functions): the 2 pitfalls, `arguments`, and the summary table.

## Starting point

- `script.js`: `'use strict';` and the `team` object (`club`, `players`, `goals` in the same order), with a TODO where the methods go.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Pitfall 1: an arrow as a method

1. Add `introArrow` as an **arrow** property: it returns `` `Welcome to ${this.club}` ``. Log `team.introArrow()`:

```
Welcome to undefined
```

2. At the **very top** of the file (under `'use strict';`), add `var club = 'Raja';` and reload:

```
Welcome to Raja
```

The method of **Atlas FC** now greets another club! Write in a comment where that `this` came from, and why the object literal `{ }` is not a scope for the arrow.

3. Add `intro()` as a **method** (shorthand syntax), same body. Remove the `var club` line.

```
Welcome to Atlas FC
```

### Task 2 — Pitfall 2: a callback inside a method

Add `printPlayersBroken()`: it calls `this.players.forEach(function (player) { … })` with a **regular** callback that logs `<player> plays for <this.club>`. Call it: write the error in a comment, and why `this` is `undefined` inside the callback. Comment the call out.

Then write 2 fixed versions:
- `printPlayersSelf()`: the pre-ES6 fix, `const self = this;` before `forEach`, and `self.club` in the callback
- `printPlayers()`: the modern fix, an **arrow** callback that uses `this.club`

Call both:

```
Hamza plays for Atlas FC
Yassine plays for Atlas FC
Reda plays for Atlas FC
Hamza plays for Atlas FC
Yassine plays for Atlas FC
Reda plays for Atlas FC
```

### Task 3 — Pitfall 2 again: a helper inside a method

Add `topScorer()`. Inside it:
- `let best = 0;` (the index of the best player so far)
- an inner **arrow** helper `check(i)` that sets `best = i` when `this.goals[i]` is bigger than `this.goals[best]`
- a `for` loop that calls `check(i)` for every index
- it returns `Top scorer: <player> (<goals> goals)`

```
Top scorer: Hamza (3 goals)
```

Change `check` to a regular function **expression** for a moment: write the error. Put the arrow back.

### Task 4 — The `arguments` keyword

A match day can have any number of games. Write `totalGoals` as a regular function **expression with no parameters**. It loops over `arguments` and returns the sum:

```
Match day 1: 6 goals
Match day 2: 16 goals
```

(`totalGoals(3, 1, 2)` and `totalGoals(4, 4, 4, 4)`.)

Then:
1. Write the same as an arrow `totalArrow`, call it, and write the error. Comment the call out.
2. Write the modern version `totalRest` as an arrow with a **rest parameter** `(...goals)` and `reduce`:

```
With rest: 16 goals
```

### Task 5 — The summary

Fill this table in a comment, from what **you** saw in Tasks 1–4:

| | Regular function | Arrow function |
|---|---|---|
| own `this`? | | |
| `arguments`? | | |
| as an object method? | | |
| as a callback inside a method? | | |

## Rules

- Methods use the shorthand syntax (`intro() {}`), never arrows.
- Callbacks and helpers **inside** methods are arrows (except the `self` version of Task 2).
- Every error test is commented out once written down: the final file runs with no red error.

## Expected result

```
Welcome to undefined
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
With rest: 16 goals
```

The errors you wrote down: `Cannot read properties of undefined (reading 'club')` (Task 2), `Cannot read properties of undefined (reading 'goals')` (Task 3), `arguments is not defined` (Task 4).

## Done when

- [ ] Task 1: `undefined`, then `Raja`, then the method fix, and where `this` came from
- [ ] Task 2: the broken callback explained, and the `self` and arrow fixes
- [ ] Task 3: an arrow helper inside a method
- [ ] Task 4: `arguments` in a regular function, the arrow error, and rest parameters
- [ ] Task 5: the table from your own tests

## Bonus (optional)

Add `celebrate(goalIndex)` that, 1 second later (`setTimeout`), logs `⚽ GOAL for <club>!`. Write it once with a regular callback and once with an arrow callback inside `setTimeout`. Which one works? Is it the same reason as Task 2?

## Hints

<details><summary>Task 1</summary>

An arrow takes `this` from the code **around** it. `const team = { … }` is just an expression at the top level: the arrow's parent scope is the global scope, where `this` is `window`. A top-level `var club` becomes `window.club`.

</details>

<details><summary>Task 2</summary>

`forEach` calls your callback as a simple function: no object before a dot, so `this` is `undefined` in strict mode. An arrow callback has no own `this`, so it uses the `this` of `printPlayers`, which is `team`.

</details>

<details><summary>Task 4</summary>

`for (let i = 0; i < arguments.length; i++) sum += arguments[i];`. Arrows have no `arguments`. Rest parameters (`...goals`) give a **real array**, so `reduce` works on it ([S09 §4](../../../md/JS_S09.md#4-rest-pattern--parameters)).

</details>
