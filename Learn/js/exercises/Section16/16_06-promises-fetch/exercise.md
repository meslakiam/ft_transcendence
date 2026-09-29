# 16.06 — Promises and the Fetch API

> **Main topic:** `fetch(url)` sends a GET request and **immediately** returns a **promise**: a placeholder (a container) for a value that will arrive in the future; a promise is **pending**, then **settled**: **fulfilled** (the value is there) or **rejected** (an error); it settles **once**; a 2nd argument (an options object) sets the method, headers...; the Fetch API **builds** the promise, we **consume** it — [JS_S16.md §6](../../../md/JS_S16.md#6-promises-and-the-fetch-api)
> **Also uses:** `setTimeout` (S12 §11), `instanceof` (S14 §4), DevTools Network tab
> **Time:** ~25 min · **Run:** start the API, open `index.html` with **Live Server** → console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Requests by name answer after **about 10 seconds**, on purpose.

## Goal

Watch a promise live: pending right after `fetch`, fulfilled a few seconds later, and see a rejected one too. No `.then` yet: that's the next exercise.

## Revise first (10 min)

- [S16 §6 Promises and the Fetch API](../../../md/JS_S16.md#6-promises-and-the-fetch-api): what a promise is, the lottery ticket, the lifecycle diagram.

## Starting point

- `script.js`: `API` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: the country page (nothing is shown on it in this exercise).

## Tasks

### Task 1 — `fetch` returns a promise, right away

`const request = fetch(`${API}/names.common/morocco`);` then log `request`, and whether it's a `Promise`:

```
Promise {<pending>}
is a Promise: true
```

Did the line after `fetch` wait 10 seconds?

### Task 2 — The same promise, 12 seconds later

Log `request` again inside a 12-second `setTimeout`:

```
Promise {<fulfilled>: Response}
```

Open it in the console: what's inside `[[PromiseResult]]`? (Just look for now: the next exercise reads it.)

### Task 3 — A promise that gets rejected

Fetch `http://localhost:5999/nothing` (nothing runs on that port). Log it at once, then again after 2 seconds:

```
Promise {<pending>}
Promise {<rejected>: TypeError: Failed to fetch}
```

Chrome also shows a red `Uncaught (in promise)` error: that's because nobody handles the rejection yet (S16 §9).

### Task 4 — An options object

Fetch Japan with a 2nd argument: `{ headers: { Accept: 'application/json' } }`. In DevTools → Network, click the `japan` request: find your `Accept` header in the **request** headers. In a comment: what would an API that needs a key (like restcountries v5) need in that object?

### Task 5 — The lifecycle (in comments)

1. Draw the lifecycle with our Morocco request: when was it pending, when did it settle, fulfilled or rejected?
2. Can the Morocco promise become rejected later, after it was fulfilled? Why?
3. Map the lottery ticket to `fetch`: the ticket, the draw, the money.
4. Who **built** these promises, and who **consumes** them?

## Rules

- No `.then`, no `await` in this exercise: only look at the promise objects.

## Expected result

```
Promise {<pending>}
is a Promise: true
Promise {<pending>}
Promise {<rejected>: TypeError: Failed to fetch}      (after 2 s)
Uncaught (in promise) TypeError: Failed to fetch
Promise {<fulfilled>: Response}                       (after 12 s)
```

## Done when

- [ ] Task 1: a pending promise, returned at once
- [ ] Task 2: the same promise, now fulfilled
- [ ] Task 3: a rejected promise
- [ ] Task 4: an options object, seen in DevTools
- [ ] Task 5: the lifecycle and the lottery ticket explained

## Bonus (optional)

Log the Morocco promise after **5** seconds instead of 12. What state is it in, and why?

## Hints

<details><summary>Task 3</summary>

With no server on the port, there's no response at all: that's a network error, and it's the only case where the `fetch` promise rejects by itself.

</details>
