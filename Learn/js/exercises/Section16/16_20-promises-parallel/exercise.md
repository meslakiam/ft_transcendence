# 16.20 — Running promises in parallel

> **Main topic:** `await` one request after the other only when each needs the previous result; otherwise start them together with `Promise.all([p1, p2, p3])` (a **combinator**): one promise for the whole array, fulfilled with an **array of results in input order**, and **rejected as soon as one** of them rejects; `Promise.all` takes **one** array — [JS_S16.md §20](../../../md/JS_S16.md#20-running-promises-in-parallel)
> **Also uses:** `async` / `await` and `try...catch` (S16 §17–18), `getJSON` (S16 §10), `Date.now` (S12 §6)
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server**, DevTools → **Network** open

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Every request by name answers after **about 10 seconds**, on purpose: perfect to measure the difference.

## Goal

Get the capitals of Morocco, Japan and Portugal: first one request after the other (about 30 s), then all 3 at once (about 10 s).

## Revise first (10 min)

- [S16 §20 Running Promises in Parallel](../../../md/JS_S16.md#20-running-promises-in-parallel): the waterfall, `Promise.all`, the "good practice" box, and the bug.

## Starting point

- `index.html` / `style.css`: finished (the country page with `.message`).
- `script.js`: `API`, the elements, `renderCountry`, `getJSON(url, errorMsg)` (finished), `secondsSince(start)`, and `// TODO` markers.

## Tasks

### Task 1 — In sequence

`get3CapitalsInSequence(c1, c2, c3)` (async): 3 `await getJSON(...)` one after the other. Log the capitals (`capitals[0].name` of each first country) and the time:

```
In sequence: Rabat, Tokyo, Lisbon · 30 s
```

### Task 2 — The waterfall (in comments)

Look at the 3 requests in the Network tab (the **Waterfall** column). When does the 2nd one start? Does it need anything from the 1st?

### Task 3 — In parallel with `Promise.all`

`get3CapitalsInParallel(c1, c2, c3)`: start the 3 `getJSON` calls inside **one** `Promise.all([...])` and `await` it. Log, and also render the 3 cards in the **same order** as the input:

```
In parallel: Rabat, Tokyo, Lisbon · 10 s
```

Run Task 1, then Task 3 (one after the other in an async IIFE, or comment one out). Look at the waterfall again.

### Task 4 — One fails, all fail

`get3CapitalsInParallel('morocco', 'atlantis', 'japan')` inside `try...catch`: show the error in `.message`:

```
💥 Country not found (404)
```

Do you get Morocco's and Japan's capitals? Why not? (S16 §21 shows a combinator that keeps them.)

### Task 5 — The missing brackets (console)

Call `Promise.all(getJSON(url1), getJSON(url2))` (no `[ ]`) in the console. Read the error. Then look at the Network tab: did the requests still go out? Why is this bug hard to spot?

## Rules

- Task 3: the 3 requests start at the same time (no `await` before `Promise.all`).
- The results are read in input order, not arrival order.

## Expected result

```
In sequence: Rabat, Tokyo, Lisbon · 30 s
In parallel: Rabat, Tokyo, Lisbon · 10 s
```

Page: Morocco, Japan, Portugal (always in that order), and `💥 Country not found (404)` for Task 4. Console, Task 5: `TypeError: object is not iterable (cannot read property Symbol(Symbol.iterator))`.

## Done when

- [ ] Task 1: 3 awaits in a row, about 30 s
- [ ] Task 2: the waterfall explained
- [ ] Task 3: `Promise.all`, about 10 s, input order kept
- [ ] Task 4: one rejection rejects the whole group
- [ ] Task 5: the missing-array bug seen

## Bonus (optional)

Rewrite Task 3 for **any** number of countries: `getCapitals(...countries)` with `map` inside `Promise.all`. Try 5 countries: how long does it take?

## Hints

<details><summary>Task 3</summary>

`Promise.all` receives an array of 3 **pending** promises (the `getJSON` calls), and you `await` the single promise it returns: its value is an array of 3 answers.

</details>

<details><summary>Task 5</summary>

`getJSON(url1)` runs (and sends its request) **before** `Promise.all` is even called, as a normal argument. Only `Promise.all` complains, because a promise is not an array.

</details>
