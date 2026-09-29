# 16.17 — Consuming promises with `async` / `await`

> **Main topic:** an `async function` runs in the background and **always returns a promise**; inside it, `await promise` **pauses that function only** until the promise settles, and gives back the fulfilled value (no `.then`); the rest of the page keeps running; `await` works only inside `async` functions (and at the top level of modules); it's syntactic sugar over `.then` — [JS_S16.md §17](../../../md/JS_S16.md#17-consuming-promises-with-asyncawait)
> **Also uses:** `getPosition` (S16 §15), destructuring (S09 §2), optional chaining and `??` (S09 §11, §6)
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server** (needs internet) → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root); it answers after **about 10 seconds**, on purpose.

## Goal

Rewrite the country code with `async` / `await`: same promises, but each step on its own line, like synchronous code, and without blocking the page.

## Revise first (10 min)

- [S16 §17 Consuming Promises with Async/Await](../../../md/JS_S16.md#17-consuming-promises-with-asyncawait): the new `whereAmI`, the 5 bullet points, and the bug note.

## Starting point

- `index.html` / `style.css`: finished. A **Where am I?** button and `.countries`.
- `script.js`: `API`, `GEO`, the elements, `renderCountry`, `getPosition` (from 16.15), and `// TODO` markers.

## Tasks

### Task 1 — `showCountry` with `await`

`showCountry(name)` is an `async` function: `await` the `fetch`, `await` the `json()`, destructure the first country, render it. Call it with `'senegal'`.

### Task 2 — It doesn't block

Right after calling `showCountry('senegal')`, log `FIRST`. Then log what `showCountry(...)` **returns** (call it again for `'mali'` and log the result):

```
FIRST
Promise {<pending>}
```

Why is `FIRST` logged before the card appears, if `await` "pauses"? What exactly is paused?

### Task 3 — The same thing with `then` (in comments)

Rewrite these 2 lines with `.then` in a comment:

```js
const res = await fetch(`${API}/names.common/${name}`);
console.log(res.status);
```

### Task 4 — `whereAmI` with `await`

On a click: `await getPosition()`, take `latitude` / `longitude` (renamed), `await` the geocoding `fetch` and its `json`, then `await` our API by the 2-letter code and its `json`, and render. No `.then` anywhere.

### Task 5 — Where `await` is allowed

1. At the top level of `script.js` (outside any function), write `const test = await fetch(API);`. Reload: what error? Remove it.
2. Type the same line in the **Chrome console**. It works there: DevTools allows `await` at the top level, but your scripts don't (until modules in S17).

### Task 6 — The destructuring trap

In the lesson's "my version": `const [country] = data?.data?.objects;`. Call your `showCountry` logic with a fake object `{}` instead of the API answer (in the console, or a small test): what error? Why doesn't `?.` protect the destructuring? Fix it with `?? []`.

## Rules

- No `.then` in Tasks 1 and 4.
- Only the `async` functions contain `await`.

## Expected result

```
FIRST
Promise {<pending>}
```

Page: after ~10 s, Senegal (18.9M, French, West African CFA franc) and Mali (25.2M, French, West African CFA franc); after a click and ~10 s, your own country.

## Done when

- [ ] Task 1: an async function with 2 `await`s
- [ ] Task 2: it doesn't block, and it returns a promise
- [ ] Task 3: the `await` lines written with `.then`
- [ ] Task 4: `whereAmI` with only `await`
- [ ] Task 5: where `await` is and isn't allowed
- [ ] Task 6: the destructuring trap fixed

## Bonus (optional)

`showCountry('atlantis')`: the function crashes. What does the console say, and why doesn't it say "Country not found"? (Next exercise: `try...catch`.)

## Hints

<details><summary>Task 2</summary>

`await` pauses **the async function**, not the whole program. The caller got a promise right away and moved on to the next line.

</details>

<details><summary>Task 6</summary>

`data?.data?.objects` is `undefined` for `{}`, and `const [x] = undefined` throws: `undefined` is not iterable. `?? []` gives an empty array instead.

</details>
