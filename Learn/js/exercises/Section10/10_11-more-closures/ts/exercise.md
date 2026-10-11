# 10.11 TS — Function Variables and Timers, Typed: Airport announcements, typed

> **TS part of:** [10.11 — More Closure Examples](../exercise.md) (the same announcements, boarding and reminders; do the JS part first)
> **Main topic:** a variable that holds a function needs a function type, and `| undefined` until something assigns it; TypeScript reads the code from top to bottom and doesn't see what **other functions** assign to it, so the call needs `?.()`; the types of timer code are right but blind to **when** it runs (the `var` loop's `i` is a `number`, just the wrong one); and a returned cancel function is a typed `() => void` — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining)
> **Also uses:** union with `undefined` (TS_S02 §11), `var` vs `let` (TS_S05 §2), return types & argument count (TS_S02 §10)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You run the airport's announcements again, with types. The global `announce` variable turns out to be the hard part: the compiler can't see that `setupGate()` put a function into it, so it refuses the call until you handle "maybe not assigned". The timer callbacks and the `var` loop compile without a word: their types are correct, and the bug of the `var` loop is about **time**, which types don't describe. The reminder returns a typed cancel function. You train typing variables that hold functions, and knowing what the compiler can't follow.

## Revise first (10 min)

- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types).
- [TS_S02 §11 The `?.` operator](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining).
- [TS_S05 §2 `var`: only global & function scope](../../../../../ts/md/TS_S05.md#var-only-global--function-scope).
- [JS S10 §11 More Closure Examples](../../../../md/JS_S10.md#11-more-closure-examples).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `let announce;` and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the airport page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_11-more-closures/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — One variable, 2 closures

1. Write `setupGate(): void` and `setupDelay(): void` like the JS part (each one assigns a new function to `announce`). Call `setupGate()`, then `announce()`: write the error.
2. Hover over `announce` on the line of the call: what does TypeScript think it is there? Why didn't it notice what `setupGate()` did?
3. Give it a type: `let announce: (() => void) | undefined;`. Run `tsc`: is the error gone? Call it with `?.()` instead:

```
📢 Please go to gate B12
📢 Your flight is delayed by 45 min
```

4. `console.dir(announce)` after each call, like the JS part. Answer in a comment: what would be a safer design than 2 functions assigning one global? (Think of 10.05.)

### Task 2 — A timer callback

Write `boardFlight(passengers: number, wait: number): void` like the JS part, with the global `const perGroup = 1000;` and a local `perGroup`. Hover over `perGroup` inside the `setTimeout` callback: does TypeScript resolve it to the same variable as JavaScript?

```
Boarding starts in 1 s
✈️ Boarding all 180 passengers: 3 groups of 60
```

### Task 3 — `var` vs `let` in a loop with timers

Write both loops like the JS part. Hover over `i` inside the `var` callback. Answer in a comment: the type is right (`number`), so why is the value wrong? Can a type describe **when** a callback runs?

```
var gate: 4
var gate: 4
var gate: 4
let gate: 1
let gate: 2
let gate: 3
```

### Task 4 — A cancel function

Create `type Cancel = () => void;` and write `remindLater(message: string, seconds: number): Cancel` like the JS part. Hover over the timer id that `setTimeout` returns. Write `cancelTaxi('now')` once: write the error.

```
🚫 Cancelled: Book a taxi
⏰ Drink water
```

## Rules

- No `any`, no `as`, no `!`.
- `gate` and `minutes` are local; `announce` is the only global involved, and it has a type.
- Task 3: the same callback body in both loops; only `var` / `let` differs. `remindLater` keeps the timer id in a local `const`.

## Expected result

`tsc` prints nothing. **Console**, in this order (the timers decide the order):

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

- [ ] Task 1: the `announce()` error, what TypeScript thinks, the typed variable and `?.()`
- [ ] Task 2: the timer closure, and the inner `perGroup`
- [ ] Task 3: the `var` bug that types can't show
- [ ] Task 4: `Cancel`, the timer id's type, the `'now'` error
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Rewrite Task 1 without the global: `setupGate(): () => void` **returns** the announcer, and so does `setupDelay`. Store them in 2 constants and call them. Do you still need `?.()`? Why?

## Hints

<details><summary>Task 1</summary>

TypeScript checks the file from top to bottom. A function call like `setupGate()` may change outer variables, but TypeScript doesn't look inside it for that: at the call `announce()`, the last assignment it can see is the declaration, with no value.

</details>

<details><summary>Task 3</summary>

Both loops are valid code for TypeScript. The `var` loop has one `i` for all its turns, and the callbacks read it later, after the loop. The type says what kind of value `i` holds, not which value it will have when the timer fires.

</details>

<details><summary>Task 4</summary>

In the browser, `setTimeout` returns a `number`: the timer's id. The returned arrow closes over `id` and `message`, and `Cancel` says it takes no arguments.

</details>
