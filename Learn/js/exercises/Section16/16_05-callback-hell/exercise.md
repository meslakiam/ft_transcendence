# 16.05 — Welcome to callback hell

> **Main topic:** to run asynchronous tasks **in sequence** with callbacks, each one must start **inside** the callback of the previous one: callbacks nested in callbacks, the "triangle" shape of **callback hell** (hard to read, hard to reason about, more bugs); the same with nested timers; one way out: a recursive function that schedules the next step — [JS_S16.md §5](../../../md/JS_S16.md#5-welcome-to-callback-hell)
> **Also uses:** `XMLHttpRequest` (S16 §3), `setTimeout` (S12 §11), recursion (a function calling itself), default parameters (S10 §1)
> **Time:** ~35 min · **Run:** start the API, open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Each request by name or code answers after **about 10 seconds**, on purpose: in this exercise, the requests run one **after** the other, so you'll wait 10, then 20, then 30 seconds.

## Goal

Show Morocco, then its first neighbour, then **that** neighbour's first neighbour: 3 requests that must happen in order, because each one needs the answer of the previous one. Feel the pyramid grow, then do the same with timers, and escape it once with recursion.

## Revise first (10 min)

- [S16 §5 Welcome to Callback Hell](../../../md/JS_S16.md#5-welcome-to-callback-hell): `getCountryAndNeighbour`, the timers pyramid, and "my version".

## Starting point

- `index.html` / `style.css`: finished. The CSS has `.neighbour` (a smaller card with "Neighbour ·" before the name).
- `script.js`: `API`, `countriesContainer`, `renderCountry(data, className)`, and `// TODO` markers.
- A country's `borders` is an array of **3-letter codes** (`['DZA', 'ESH', 'ESP']`); ask for one with `${API}/codes.alpha_3/${code}`.

## Tasks

### Task 1 — A country, then its neighbour

`getCountryAndNeighbour(country)`: request the country by name; in its `load` callback, render it, take its **first** border code, and start a **second** request (by code) **inside** that callback. Render the neighbour with the class `neighbour`.

`getCountryAndNeighbour('morocco')`: Morocco after ~10 s, Algeria after ~20 s.

### Task 2 — One more level

Inside the neighbour's callback, do it once more: the neighbour's first border, a 3rd request, a 3rd card (also `neighbour`). Tunisia appears after ~30 s.

Look at the shape of your code: how many levels deep is the last `renderCountry`?

### Task 3 — An island

Call it for `'japan'` instead. `borders` is empty: stop quietly after the first card (no error in the console).

### Task 4 — The timer pyramid

Log `1 second passed`, `2 seconds passed`, `3 seconds passed`, `4 seconds passed`, one per second, with **nested** `setTimeout`s (one inside the other).

### Task 5 — Escape with recursion

Write `countSeconds(max, passed = 1)`: it waits 1 second, logs `${passed} seconds passed`, then calls **itself** for the next second, until `max`. Comment Task 4 out and call `countSeconds(4)`: same logs, no pyramid.

### Task 6 — Why is it hell? (in comments)

1. What would a 5th neighbour level look like?
2. Where would you handle an error (like a 404) in Task 2's code? How many places?
3. The next exercises use **promises**: what do you hope they fix?

## Rules

- Tasks 1–2: each new request starts **inside** the callback of the previous one (that's the point).
- Task 5: one function, no nesting.

## Expected result

For `morocco` (Task 2): 3 cards, one every ~10 seconds, always in this order:

| Card | Class | People | Language | Currency |
|---|---|---|---|---|
| Morocco | — | 38.4M | Arabic | Moroccan dirham |
| Algeria | neighbour | 47.4M | Arabic | Algerian dinar |
| Tunisia | neighbour | 12.3M | Arabic | Tunisian dinar |

For `japan`: only Japan, no error. Console: `1 second passed` … `4 seconds passed`, one per second.

## Done when

- [ ] Task 1: a request started inside another request's callback
- [ ] Task 2: 3 levels, and the depth counted
- [ ] Task 3: no neighbour, no crash
- [ ] Task 4: the timer pyramid
- [ ] Task 5: the same with recursion
- [ ] Task 6: 3 answers about callback hell

## Bonus (optional)

Rewrite Task 2 without the pyramid, with small named functions: `showCountry(name)` requests and renders, then calls `showNeighbour(code, level)`, which calls itself for the next level (like Task 5). Stop at level 2.

## Hints

<details><summary>Task 1</summary>

Array destructuring gives the first border code (`undefined` when the array is empty). The 2nd request is built and sent in the same function body where you rendered the first card.

</details>

<details><summary>Task 5</summary>

Start with the stop condition: if `passed` is more than `max`, return. Then a `setTimeout` whose callback logs and calls `countSeconds(max, passed + 1)`.

</details>
