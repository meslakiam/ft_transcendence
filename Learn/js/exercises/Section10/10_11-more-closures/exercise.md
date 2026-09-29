# 10.11 — More Closure Examples: Airport announcements

> **Main topic:** closures happen whenever a function is **created** inside another scope, even without returning it: a global variable reassigned from 2 functions, a timer callback that runs after its function returned, and the classic `var` vs `let` loop with `setTimeout` — [JS_S10.md §11](../../../md/JS_S10.md#11-more-closure-examples)
> **Also uses:** `setTimeout` / `clearTimeout` (S12 §11), `var` vs `let` scope (S08 §4–5), `console.dir` (S10 §10)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

An airport screen makes announcements. You see 3 more closure situations from real code: one variable that holds different functions over time (each with its own backpack), a boarding announcement that runs seconds after its function finished, and the famous loop bug where every timer says the same number. At the end, you build a reminder that returns its own **cancel** function.

## Revise first (10 min)

- [S10 §11 More Closure Examples](../../../md/JS_S10.md#11-more-closure-examples): example 1 (`f` reassigned) and example 2 (`boardPassengers`).
- [S10 §10](../../../md/JS_S10.md#10-closures): the definitions.

## Starting point

- `script.js`: `let announce;` (a variable that will hold a function) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — One variable, 2 closures

1. `setupGate()`: declares `const gate = 'B12';` and **assigns** to `announce` a function that logs `📢 Please go to gate <gate>`.
2. `setupDelay()`: declares `const minutes = 45;` and **reassigns** `announce` to a function that logs `📢 Your flight is delayed by <minutes> min`.

Call `setupGate()`, `announce()`, `setupDelay()`, `announce()`:

```
📢 Please go to gate B12
📢 Your flight is delayed by 45 min
```

After each `announce()`, `console.dir(announce)`: write in a comment which variable is in its closure each time, and what happened to `gate` after the reassignment.

### Task 2 — A timer callback

Declare a global `const perGroup = 1000;`. Write `boardFlight(passengers, wait)`:
- `const perGroup = passengers / 3;`
- a `setTimeout` that logs `✈️ Boarding all <passengers> passengers: 3 groups of <perGroup>` after `wait` seconds
- right after, it logs `Boarding starts in <wait> s`

Call `boardFlight(180, 1)`. Write in a comment: when the timer fires, `boardFlight` has returned. How does the callback still know `passengers` and `perGroup`, and why doesn't it use the global `perGroup`?

### Task 3 — `var` vs `let` in a loop with timers

1. A loop `for (var i = 1; i <= 3; i++)` that schedules, for each turn, a `setTimeout` logging `var gate: <i>` (use `1500 + i * 100` ms).
2. The same loop with `let j`, logging `let gate: <j>` (use `2000 + j * 100` ms).

```
var gate: 4
var gate: 4
var gate: 4
let gate: 1
let gate: 2
let gate: 3
```

Explain in a comment why the `var` version says `4` three times, and what `let` changes (how many variables each loop creates).

### Task 4 — A cancel function

Write `remindLater(message, seconds)`: it starts a `setTimeout` that logs `⏰ <message>` after `seconds` seconds, and **returns** a function that cancels that timer (`clearTimeout`) and logs `🚫 Cancelled: <message>`.

```js
const cancelTaxi = remindLater('Book a taxi', 3);
remindLater('Drink water', 2.5);
cancelTaxi();
```

The taxi reminder never shows; the water one shows after 2.5 s. How does the returned function know **which** timer to cancel?

## Rules

- Task 1: `gate` and `minutes` are local to their function; `announce` is the only global involved.
- Task 3: the same callback body in both loops; only `var` / `let` differs.
- `remindLater` keeps the timer id in a local `const`.

## Expected result

In this order (the timers decide the order):

```
📢 Please go to gate B12
📢 Your flight is delayed by 45 min
Boarding starts in 1 s
🚫 Cancelled: Book a taxi
✈️ Boarding all 180 passengers: 3 groups of 60
var gate: 4
var gate: 4
var gate: 4
let gate: 1
let gate: 2
let gate: 3
⏰ Drink water
```

## Done when

- [ ] Task 1: 2 closures on one variable, read with `console.dir`
- [ ] Task 2: a timer closure that ignores the global
- [ ] Task 3: `var` vs `let` in loops explained
- [ ] Task 4: a returned cancel function

## Bonus (optional)

Fix the `var` loop **without** changing `var` to `let`: wrap the `setTimeout` in an IIFE that receives `i` as a parameter (the pre-ES6 fix). Why does that work?

## Hints

<details><summary>Task 1</summary>

The function stored in `announce` was created inside `setupGate`, so it closes over `gate`. When `setupDelay` puts a **new** function in `announce`, nothing references the old one anymore: its closure (with `gate`) can be garbage collected.

</details>

<details><summary>Task 3</summary>

`var` makes **one** `i` for the whole loop. When the timers fire, the loop is done and `i` is `4`. `let` makes a **new** `j` for each turn, and each callback closes over its own.

</details>

<details><summary>Task 4</summary>

`const id = setTimeout(…);` then `return function () { clearTimeout(id); … };`: the returned function closes over `id` and `message`.

</details>
