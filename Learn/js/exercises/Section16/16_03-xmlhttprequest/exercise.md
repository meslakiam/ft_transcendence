# 16.03 — Our first AJAX call: `XMLHttpRequest`

> **Main topic:** the old way of doing AJAX: `new XMLHttpRequest()`, `open('GET', url)`, `send()` (asynchronous: the result is not there yet), then a `load` listener; `this.responseText` is JSON text → `JSON.parse`; the countries are in `data.objects` (destructure the first one); several requests run **in parallel** and arrive in any order — [JS_S16.md §3](../../../md/JS_S16.md#3-our-first-ajax-call-xmlhttprequest)
> **Also uses:** `JSON.parse` (S16 §2), destructuring (S09 §1), regular functions and `this` (S08)
> **Time:** ~30 min · **Run:** start the API, then open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running. From the repo root: `cd country && dotnet run` → `http://localhost:5000`. Requests like `/names.common/morocco` answer after **about 10 seconds**, on purpose: wait for them.

## Goal

Show country cards for Morocco, Japan and Portugal with 3 AJAX calls, the old-school way, and see that they arrive in whatever order the server answers.

## Revise first (10 min)

- [S16 §3 Our First AJAX Call: XMLHttpRequest](../../../md/JS_S16.md#3-our-first-ajax-call-xmlhttprequest): the 3 steps and the 4 bullet points.

## Starting point

- `index.html` / `style.css`: finished. An empty `.countries` box (the CSS styles the `.country` cards).
- `script.js`: the `API` base URL, `countriesContainer`, a finished `renderCountry(data)` helper that adds one card, and `// TODO` markers.

## Tasks

### Task 1 — `getCountryData` with `XMLHttpRequest`

`getCountryData(country)`:

1. create a request, `open` it with `GET` and `${API}/names.common/${country}`, `send` it;
2. on `load`: parse `this.responseText`, destructure the first country out of `data.objects`, log it, and call `renderCountry` with it.

Call it with `'morocco'`. After about 10 seconds, the Morocco card fades in.

### Task 2 — 3 countries at once

Call it for `'morocco'`, `'japan'` and `'portugal'`, one line after the other. Reload several times: is the order of the cards always the same? Why? If you **needed** Portugal to appear after Morocco, what would you have to do? (That's the next exercise.)

### Task 3 — Why not `const data = request.send()`? (console)

Log what `request.send()` returns. Why can't the result be there on that line?

### Task 4 — `this` in the handler

Change the `load` handler into an **arrow** function, reload, and read the error. Why? Put the regular function back.

## Rules

- `XMLHttpRequest` only (no `fetch` yet).
- The URL is built from the `API` constant.

## Expected result

After ~10 seconds, 3 cards (the order can change on each reload):

| Card | Region | People | Language | Currency |
|---|---|---|---|---|
| Morocco | Africa | 38.4M | Arabic | Moroccan dirham |
| Japan | Asia | 123.4M | Japanese | Japanese yen |
| Portugal | Europe | 10.8M | Portuguese | Euro |

The console shows the 3 country objects, and `undefined` for Task 3.

## Done when

- [ ] Task 1: one AJAX call, parsed and rendered
- [ ] Task 2: 3 calls in parallel, order explained
- [ ] Task 3: why `send()` returns no data
- [ ] Task 4: `this` in a regular vs an arrow handler

## Bonus (optional)

Call `getCountryData('atlantis')`. Read the error in the console. Log `this.status` inside the handler and show `Country not found (404)` in the console instead of crashing.

## Hints

<details><summary>Task 1</summary>

The parsed answer looks like `{ data: { objects: [ {...} ], meta: {...} } }`: destructure `[country]` from `….data.objects`.

</details>

<details><summary>Task 4</summary>

In a regular function used as a handler, `this` is the object the listener is on (the request). An arrow function has no `this` of its own.

</details>
