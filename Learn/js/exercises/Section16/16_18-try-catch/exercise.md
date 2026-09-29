# 16.18 — Error handling with `try...catch`

> **Main topic:** with `async` / `await` there's no `.catch` to chain: wrap the awaited code in `try { ... } catch (err) { ... }`; `catch` receives both **rejected awaited promises** (no network, geolocation denied) and errors you **throw**; `fetch` still doesn't reject for 404 / 403, so check `.ok` after **every** `fetch` — [JS_S16.md §18](../../../md/JS_S16.md#18-error-handling-with-trycatch)
> **Also uses:** `async` / `await` (S16 §17), throwing errors (S16 §10), form input (S07)
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server** (needs internet) → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root); it answers after **about 10 seconds**, on purpose.

## Goal

Make the async code of 16.17 safe: every problem (unknown country, no network, a bug in a colleague's code) ends in one `catch` that tells the user what happened.

## Revise first (10 min)

- [S16 §18 Error Handling With try...catch](../../../md/JS_S16.md#18-error-handling-with-trycatch): the sync example, the async version, and the bug note.

## Starting point

- `index.html` / `style.css`: finished. A **Find my country** button, `.message`, `.countries`.
- `script.js`: `API`, `GEO`, the elements, `renderCountry`, a finished `renderError(msg)`, a colleague's `countryFromCoords(lat, lng)` **with a bug**, and `// TODO` markers.

## Tasks

### Task 1 — `try...catch` with normal code

In a `try`: declare `const x = 2;` then `x = 3;`. In the `catch`, log `Caught: ${err.message}` and then log `The script is still running`:

```
Caught: Assignment to constant variable.
The script is still running
```

Without the `try`, would the 2nd line run?

### Task 2 — `showCountry` with `try...catch`

`showCountry(name)` (async): inside a `try`, fetch, check `.ok` (throw `Country not found (404)` with the real status), read the json, render. In the `catch`: `console.error` it and `renderError(`💥 ${err.message}`)`.

Call it for `'tunisia'` and `'atlantis'`.

### Task 3 — What lands in `catch`?

Try each case and write in a comment **who** produced the error (a rejected promise, or your `throw`):

1. `'atlantis'` → ?
2. stop the API, then `'tunisia'` → ?
3. remove your `.ok` check and try `'atlantis'` again → what message now, and why is it worse?

Put the check back.

### Task 4 — Find the bug in `countryFromCoords`

On a click, call `countryFromCoords(0, 0)` inside your own `try...catch` (it's async: `await` it in an async handler). The geocoding answer for the ocean has an empty country code, so our API answers 404... but no "Problem getting country" error appears, and something else fails later. Find the bug (it's from the lesson's video), fix it, and click again: now `💥 Problem getting country` shows.

## Rules

- Every `fetch` is followed by an `.ok` check.
- Errors are shown on the page with `renderError`.

## Expected result

- Console: the 2 lines of Task 1.
- `tunisia` → the Tunisia card (12.3M, Arabic, Tunisian dinar).
- `atlantis` → `💥 Country not found (404)`.
- API stopped → `💥 Failed to fetch`.
- Click before the fix → `💥 Unexpected end of JSON input` (a confusing message from a later line); after the fix → `💥 Problem getting country`.

## Done when

- [ ] Task 1: a sync error caught
- [ ] Task 2: an async function with `try...catch` and `.ok` checks
- [ ] Task 3: 3 kinds of errors traced to their source
- [ ] Task 4: the colleague's bug found and fixed

## Bonus (optional)

`catch (err)` also catches **your own** bugs (a typo in a variable name inside the `try`). Try it: is that good or bad for debugging? What does `console.error(err)` give you that the page message doesn't?

## Hints

<details><summary>Task 4</summary>

Read the 2 `if (!... .ok)` lines: which response does each one check? The 2nd one should look at the response of the 2nd `fetch`.

</details>
