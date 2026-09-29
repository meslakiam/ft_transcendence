# 16.19 — Returning values from async functions

> **Main topic:** an `async` function **always returns a promise**; the value you `return` becomes its **fulfilled value**; an error caught **inside** the function does **not** reject that promise (it fulfills with `undefined`) unless you **re-throw** it in the `catch`; consume the result with `.then` / `.catch` / `.finally`, or better with `await` inside an **async IIFE** — [JS_S16.md §19](../../../md/JS_S16.md#19-returning-values-from-async-functions)
> **Also uses:** `try...catch` (S16 §18), IIFE (S10 §9)
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server** (needs internet) → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root); it answers after **about 10 seconds**, on purpose.

## Goal

A `whereIs(lat, lng)` function that renders the country **and** gives a sentence back to its caller, and that tells the caller when it failed.

## Revise first (10 min)

- [S16 §19 Returning Values from Async Functions](../../../md/JS_S16.md#19-returning-values-from-async-functions): `city` is a promise, the re-throw, the 2 ways to consume.

## Starting point

- `index.html` / `style.css`: finished (the country page).
- `script.js`: `API`, `GEO`, `countriesContainer`, `renderCountry`, and `// TODO` markers.

## Tasks

### Task 1 — `whereIs` returns a sentence

`whereIs(lat, lng)` (async, with `try...catch` and `.ok` checks like 16.18): geocoding → our API by code → render → **return** `You are in ${city}, ${countryName}`. The `catch` logs the error (for now).

### Task 2 — What do you get back?

```js
console.log('1: Will get location');
const answer = whereIs(34.020, -6.841);
console.log(answer);
console.log('3: Finished getting location');
```

```
1: Will get location
Promise {<pending>}
3: Finished getting location
```

Why not the sentence? Comment this out.

### Task 3 — Consume it with `then` / `catch` / `finally`

Same 3 logs, but the result comes from the promise:

```
1: Will get location
2: You are in Rabat, Morocco
3: Finished getting location
```

(`2` in `.then`, errors as `2: ${err.message} 💥` in `.catch`, `3` in `.finally`.)

### Task 4 — An error that disappears

Call it with `0, 0` (the ocean: our API answers 404). What does the `.then` log? Why `2: undefined`, and why did `.catch` not run?

### Task 5 — Re-throw

In `whereIs`'s `catch`, re-throw the error. Try `0, 0` again:

```
1: Will get location
2: Country not found (404) 💥
3: Finished getting location
```

### Task 6 — The async IIFE way

Replace Task 3 with an async IIFE: `try` → `await whereIs(...)` → log `2: …`; `catch` → log the error; then log `3: …` after the `try...catch`. Test with Rabat and with `0, 0`. Which way do you prefer, and why does the lesson not mix the 2 styles?

## Rules

- `whereIs` returns the sentence; it doesn't log it.
- Task 5: the `catch` inside `whereIs` both logs and re-throws.

## Expected result

```
1: Will get location
2: You are in Rabat, Morocco
3: Finished getting location
```

and for `0, 0`:

```
1: Will get location
2: Country not found (404) 💥
3: Finished getting location
```

Page: the Morocco card (after ~10 s).

## Done when

- [ ] Task 1: an async function that returns a value
- [ ] Task 2: why you get a promise
- [ ] Task 3: `.then` / `.catch` / `.finally`
- [ ] Task 4: a caught error fulfills with `undefined`
- [ ] Task 5: re-throw rejects the promise
- [ ] Task 6: the async IIFE

## Bonus (optional)

Casablanca is `33.573, -7.589`. Call `whereIs` for Rabat and Casablanca in the same IIFE, one `await` after the other. How long does it take in total? (The next exercise makes it faster.)

## Hints

<details><summary>Task 4</summary>

The `catch` inside `whereIs` handled the error, then the function reached its end without a `return`: the promise is fulfilled with `undefined`.

</details>

<details><summary>Task 6</summary>

`(async function () { ... })();`: the function is created and called at once, so you can use `await` inside it.

</details>
