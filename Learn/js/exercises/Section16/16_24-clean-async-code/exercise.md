# 16.24 — Clean asynchronous code: refactor the old code

> **Main topic:** the 4 rules of modern, clean async code: consume promises with **async / await**; run independent promises **in parallel**; **handle errors** (check `response.ok`, throw, `try...catch`, re-throw from functions others use); **avoid callback-based APIs** by promisifying them — [JS_S16.md §24](../../../md/JS_S16.md#24-clean-asynchronous-code)
> **Also uses:** everything of S16: `fetch`, `getJSON`, `wait`, `Promise.all`, `try...catch`, async IIFE
> **Time:** ~40 min · **Run:** start the API, open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root); it answers after **about 10 seconds**, on purpose.

## Goal

The page has an old function that loads Morocco and Spain. It works, but it takes 20 seconds, crashes on a wrong country, and is full of callbacks. Refactor it with the 4 rules until it takes about 10 seconds and fails politely.

## Revise first (5 min)

- [S16 §24 Clean Asynchronous Code](../../../md/JS_S16.md#24-clean-asynchronous-code): the 4 rules.
- [S16 §25 Cheat Sheet](../../../md/JS_S16.md#25-cheat-sheet): all the tools you'll need.

## Starting point

- `index.html` / `style.css`: finished. A **Load 2 countries** button, `.message`, `.countries`.
- `script.js`: `API`, the elements, `renderCountry`, the **old code** (`showTwoCountries` and its click listener), and `// TODO` markers.

## Tasks

### Task 1 — Find what's wrong (in comments)

Click the button and time it. Then list, for **each** of the 4 rules, where the old code breaks it (line or part). What happens with `showTwoCountries('morocco', 'atlantis')`?

### Task 2 — Promisify

Write `getJSON(url, errorMsg = 'Country not found')` with `fetch` (and the `ok` check), and `wait(seconds)`. No `XMLHttpRequest` or raw `setTimeout` callbacks from now on.

### Task 3 — Async / await

Write `loadTwoCountries(a, b)` (async) with `await` only: get both countries (one after the other for now), render them, `await wait(1)`, show `Loaded Morocco and Spain`. Time it: still ~20 s.

### Task 4 — In parallel

The 2 countries don't depend on each other: load them with `Promise.all`. Time it: ~10 s. Keep the cards in the order `a`, `b`.

### Task 5 — Handle the errors

In `loadTwoCountries`: `try...catch`; in `catch`, **re-throw**. The **caller** (the click handler, async) shows `Loading…` first, then either the success message or `💥 Country not found (404)` in red (`message--error`), and always re-enables the button at the end.

### Task 6 — Swap it in

Delete the old code (or comment it all out), and make the button use your new function. Test `morocco` + `spain`, then `morocco` + `atlantis`.

## Rules

- At the end: no `XMLHttpRequest`, no `.then`, no nested callbacks.
- `loadTwoCountries` doesn't touch the button or `Loading…`: the caller does (so it could be reused elsewhere).

## Expected result

| Click with | Page | Time |
|---|---|---|
| old code, `morocco` + `spain` | 2 cards, then `Loaded Morocco and Spain` | ~21 s |
| new code, `morocco` + `spain` | `Loading… ⏳`, 2 cards, `Loaded Morocco and Spain` | ~11 s |
| new code, `morocco` + `atlantis` | `💥 Country not found (404)` in red, no crash | ~10 s |

## Done when

- [ ] Task 1: the 4 rules checked against the old code
- [ ] Task 2: `getJSON` and `wait`
- [ ] Task 3: async / await
- [ ] Task 4: `Promise.all`, half the time
- [ ] Task 5: errors handled, re-thrown, shown by the caller
- [ ] Task 6: the old code gone

## Bonus (optional)

With `Promise.all`, one bad country hides the good one. Change it so the good country still shows and the bad one gives a message (S16 §21: which combinator?).

## Hints

<details><summary>Task 4</summary>

Destructure the array that `await Promise.all([...])` gives: `[data1, data2]`.

</details>

<details><summary>Task 5</summary>

`finally` isn't only for `.then` chains: `try { } catch { } finally { }` exists too, and it's the right place to re-enable the button.

</details>
