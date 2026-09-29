# 16.13 — The event loop in practice

> **Main topic:** synchronous code runs first; then **all** microtasks (promise callbacks), even slow ones; only then the callback queue (timers): a "0 second" timer can come last and much later than 0 ms, so timers are not for high-precision work; microtasks that keep adding microtasks **starve** the callback queue — [JS_S16.md §13](../../../md/JS_S16.md#13-the-event-loop-in-practice)
> **Also uses:** `Promise.resolve` (S16 §14), `setTimeout` (S12 §11), `Date.now` (S12 §6), recursion (S16 §5)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Prove with timings what the event loop does: promise callbacks jump ahead of timers, a slow promise callback delays a 0 ms timer, and a chain of 1000 promise callbacks runs before a single timer.

## Revise first (10 min)

- [S16 §13 The Event Loop in Practice](../../../md/JS_S16.md#13-the-event-loop-in-practice): the output, the 3 bullet points, and "my experiment".

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Who comes first?

Write the lesson's test (with your own 2 texts): `Test start`, a 0 ms timer, 2 already-fulfilled promises, `Test end`. The 2nd promise callback runs a long empty loop (300 million turns) before logging. **Predict** the order in a comment, then run:

```
Test start
Test end
Resolved promise 1
Resolved promise 2
0 sec timer
```

Did you feel the pause? Which line waited for it?

### Task 2 — A slow microtask

Comment out Task 1. Now measure it: save `Date.now()`, start a 0 ms timer that logs how many ms really passed, then add a promise callback that **busy-waits** 500 ms (a `while` loop that checks `Date.now()`).

```
0 ms timer ran after 500 ms
```

(Your number may be 500–510.)

### Task 3 — How late is a 0 ms timer? (in comments)

In your own words: why did a timer of **0** ms wait 500 ms? What does this mean if you wanted to build a stopwatch that must be exact to the millisecond?

### Task 4 — Starving the callback queue

Comment out Task 2. Start a 0 ms timer that logs how many promise callbacks have run so far. Then start a **recursive** chain: a function `runPromise(n)` that makes an already-fulfilled promise whose callback adds 1 to a counter and calls `runPromise(n - 1)`, until `n` is 0. Call `runPromise(1000)`:

```
first timer ran after 1000 promise callbacks
```

Why couldn't the timer squeeze in between 2 promise callbacks? What would happen with `runPromise(Infinity)`? (Don't try it: think.)

## Rules

- Tasks 2 and 4 **measure** (the numbers are computed, not typed).
- Run one task at a time (comment out the others).

## Expected result

```
Test start
Test end
Resolved promise 1
Resolved promise 2
0 sec timer
```

```
0 ms timer ran after 500 ms
```

```
first timer ran after 1000 promise callbacks
```

## Done when

- [ ] Task 1: the order predicted and explained
- [ ] Task 2: the 0 ms timer delayed by a slow microtask, measured
- [ ] Task 3: why timers aren't precise
- [ ] Task 4: starvation measured and explained

## Bonus (optional)

Swap Task 4: 1000 recursive **timers** and one promise. How many timers run before the promise callback?

## Hints

<details><summary>Task 2</summary>

A busy wait: remember the start time, then loop `while` the difference with `Date.now()` is less than 500. It blocks the thread on purpose.

</details>

<details><summary>Task 4</summary>

Each promise callback **adds** the next one to the microtasks queue. The event loop empties that queue completely before it looks at the callback queue, so the next one always wins.

</details>
