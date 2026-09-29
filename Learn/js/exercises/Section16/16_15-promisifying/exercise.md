# 16.15 — Promisifying: `setTimeout` and the Geolocation API

> **Main topic:** **promisifying** = turning a callback-based async API into a promise-based one: `wait(seconds)` wraps `setTimeout` (it can't fail, so no `reject`); `getPosition()` wraps `navigator.geolocation.getCurrentPosition(success, error)` by passing `resolve` and `reject` straight in; then the old APIs can be used in flat `.then` chains — [JS_S16.md §15](../../../md/JS_S16.md#15-promisifying-settimeout-and-the-geolocation-api)
> **Also uses:** building promises (S16 §14), `whereAmI` (S16 §11), destructuring with renaming (S09 §2)
> **Time:** ~35 min · **Run:** start the API, open `index.html` with **Live Server** (needs internet, allow the location) → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root); it answers after **about 10 seconds**, on purpose. The browser will ask to **share your location**: allow it (Task 5 tests the "Block" answer).

## Goal

Turn 2 old callback APIs into promises: a `wait` function that makes a countdown without a pyramid, and a `getPosition` function that finds where you really are, so **Where am I?** shows your own country.

## Revise first (10 min)

- [S16 §15 Promisifying](../../../md/JS_S16.md#15-promisifying-settimeout-and-the-geolocation-api): `wait`, `getPosition` (both versions), and the new `whereAmI`.

## Starting point

- `index.html` / `style.css`: finished. A **Where am I?** button, a `.message` line, `.countries`.
- `script.js`: `API`, `GEO`, the elements, `renderCountry`, and `// TODO` markers.

## Tasks

### Task 1 — `wait(seconds)`

`wait` returns a promise that fulfills after that many seconds. Why doesn't it need `reject`?

### Task 2 — A flat countdown

When the page loads, show in `.message`: `3…`, then after 1 s `2…`, then `1…`, then `🍵 Tea is ready!`, with a flat chain of `wait(1)` calls (each `.then` returns the next `wait`). Compare with the pyramid of 16.05, Task 4.

### Task 3 — `getPosition()`

`getPosition` returns a promise that fulfills with the position (or rejects with the error). Pass `resolve` and `reject` **directly** as the 2 callbacks. Test it: `getPosition().then(pos => console.log(pos))`.

### Task 4 — `whereAmI` from your real position

On a click on **Where am I?**:

1. `getPosition()` → take `latitude` and `longitude` out of `pos.coords` (rename them `lat` and `lng`), log them rounded to 3 decimals;
2. fetch the geocoding answer (check `ok`), log `You are in <city>, <country>`;
3. fetch our API by the 2-letter code (check `ok`), render the card;
4. one `.catch` that shows `💥 ${err.message}` in `.message`.

### Task 5 — When the user says no

In the browser, block the location for this page (the icon in the address bar), reload, and click. What error message do you get, and which step rejected? Allow it again.

## Rules

- Task 2: one flat chain, no nested `setTimeout`.
- Task 3: `resolve` and `reject` are passed directly (no wrapper arrow functions).

## Expected result

- On load: `3…`, `2…`, `1…`, `🍵 Tea is ready!`, one second apart.
- Click: your coordinates and `You are in <your city>, <your country>` in the console, then (after ~10 s) your country's card.
- Location blocked: `💥 User denied Geolocation`.

## Done when

- [ ] Task 1: `wait` promisifies `setTimeout`
- [ ] Task 2: a flat countdown
- [ ] Task 3: `getPosition` promisifies geolocation
- [ ] Task 4: your own country from your real position
- [ ] Task 5: the "denied" rejection handled

## Bonus (optional)

Write `wait` as a one-line arrow function (like the lesson's "my version"), and use it to disable the button for 3 seconds after each click.

## Hints

<details><summary>Task 1</summary>

`setTimeout` can call `resolve` itself when the time is up: pass `resolve` as the timer's callback.

</details>

<details><summary>Task 3</summary>

`getCurrentPosition(success, error)` calls `success(position)` or `error(err)`: exactly what `resolve(value)` and `reject(reason)` expect.

</details>
