# 16.21 — Other promise combinators: `race`, `allSettled` and `any`

> **Main topic:** `Promise.race` settles with the **first** promise to settle (fulfilled **or** rejected), useful against requests that take too long (race a `timeout` promise that rejects); `Promise.allSettled` waits for **all** and never short-circuits (`{ status, value }` / `{ status, reason }`); `Promise.any` gives the **first fulfilled** one and ignores rejections (`AggregateError` if all reject); compared with `Promise.all` — [JS_S16.md §21](../../../md/JS_S16.md#21-other-promise-combinators-race-allsettled-and-any)
> **Also uses:** `Promise.all` (S16 §20), building promises (S16 §14), async IIFE (S16 §19)
> **Time:** ~40 min · **Run:** start the API, open `index.html` with **Live Server** → console (+ page)

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Every request by name answers after **about 10 seconds**, on purpose: that's what makes the timeout in Task 3 interesting.

## Goal

Know which combinator to pick: the fastest answer, a request with a time limit, all results even if some fail, or the first success.

## Revise first (10 min)

- [S16 §21 Other Promise Combinators](../../../md/JS_S16.md#21-other-promise-combinators-race-allsettled-and-any): the table, and the 3 sub-sections.

## Starting point

- `index.html` / `style.css`: finished (the country page).
- `script.js`: `API`, `countriesContainer`, `renderCountry`, `getJSON` (finished), a helper `country(name)` that returns `getJSON` for a country name, and `// TODO` markers. Run **one task at a time**.

## Tasks

### Task 1 — The 4 combinators on instant promises

With `[Promise.resolve('tea'), Promise.reject(new Error('no milk')), Promise.resolve('coffee')]` (build a new array for each call), log what each combinator gives (`.then` / `.catch`):

```
all → rejected: no milk
race → fulfilled: tea
allSettled → fulfilled: tea · rejected: no milk · fulfilled: coffee
any → fulfilled: tea
```

(The order of these 4 lines can vary a little: that's fine.)

### Task 2 — `race`: the first to settle

In an async IIFE: `await Promise.race` of Italy, Egypt and Mexico, and render the winner:

```
Race winner: Egypt
```

(Your winner can change on each reload.)

### Task 3 — `race` against a timeout

Write `timeout(seconds)`: a promise that **rejects** with `new Error('Request took too long!')` after that many seconds (it never resolves: name the unused parameter `_`). Then race `country('tanzania')` against `timeout(5)`, inside `try...catch`:

```
💥 Request took too long!      (after 5 s)
```

Change it to `timeout(15)`:

```
Tanzania arrived in time ✅     (after 10 s)
```

### Task 4 — `allSettled`: keep what worked

`Promise.allSettled` of Morocco, Atlantis and Japan. Log one line per result, and render only the fulfilled ones:

```
fulfilled → Morocco
rejected → Country not found (404)
fulfilled → Japan
```

Then do the same with `Promise.all`: what's the only thing you get?

### Task 5 — `any`: the first success

1. `Promise.any` of Atlantis and Japan → `Any: Japan` (Atlantis failed, and nobody cares).
2. `Promise.any` of Atlantis and Narnia → in the `catch`, log the error's type and message:

```
Any: Japan
AggregateError: All promises were rejected
```

## Rules

- Each combinator gets **one** array.
- Task 3's `timeout` only rejects.

## Expected result

The lines shown under each task (Task 2's winner varies).

## Done when

- [ ] Task 1: the 4 combinators compared on the same input
- [ ] Task 2: `race` returns the first answer
- [ ] Task 3: a timeout with `race`, both outcomes
- [ ] Task 4: `allSettled` keeps the successes (and `all` doesn't)
- [ ] Task 5: `any` ignores failures, `AggregateError` when all fail

## Bonus (optional)

Write `getWithTimeout(name, seconds)` that returns `Promise.race([country(name), timeout(seconds)])`, and use it inside `Promise.allSettled` for 3 countries with a 12-second limit.

## Hints

<details><summary>Task 1</summary>

Each combinator needs its **own** new array: a rejected promise that nobody handles shows as "Uncaught (in promise)", and `Promise.reject` creates it immediately.

</details>

<details><summary>Task 4</summary>

A fulfilled result has `value` (the API answer); a rejected one has `reason` (the `Error`). Check `status` to know which one you have.

</details>
