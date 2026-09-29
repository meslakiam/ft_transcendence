# 16.07 — Consuming promises

> **Main topic:** `promise.then(callback)`: the callback runs when the promise is fulfilled and gets the **fulfilled value**; for `fetch` that's a `Response` (`ok`, `status`, `body`, `headers`); the data is in `body` (a stream) and is read with `response.json()`, which is **also async** and returns a new promise → return it and handle it in the **next** `.then` — [JS_S16.md §7](../../../md/JS_S16.md#7-consuming-promises)
> **Also uses:** `fetch` (S16 §6), the API answer shape (S16 §23), destructuring (S09 §1)
> **Time:** ~25 min · **Run:** start the API, open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Requests by name answer after **about 10 seconds**, on purpose.

## Goal

Rebuild the country card of 16.03 with `fetch` and `.then`: no events, no `JSON.parse`, no `this`.

## Revise first (10 min)

- [S16 §7 Consuming Promises](../../../md/JS_S16.md#7-consuming-promises): the long and short versions, and the `Response` table.

## Starting point

- `index.html` / `style.css`: finished (the country page).
- `script.js`: `API`, `countriesContainer`, `renderCountry(data)`, and `// TODO` markers.

## Tasks

### Task 1 — Look at the `Response`

`getCountryData(country)`: `fetch` the country, and in the first `.then`, log the response and 3 of its properties:

```
ok: true · status: 200 · body is a ReadableStream: true
```

### Task 2 — Read the body

Still in the first `.then`: **return** `response.json()`. In a 2nd `.then`, log the data, then:

```
Countries found: 1 · first: Morocco
```

(`data.data.meta.total` and the first object's common name.) What would happen if you forgot the `return`?

### Task 3 — Render the card

In the 2nd `.then`, render the country.

### Task 4 — The short version

Write `getCountryDataShort(country)`: the same with 2 one-line arrow functions, no logs. Use it from now on.

### Task 5 — 3 countries

Show Morocco, Egypt and Mexico (3 calls, one after the other). Reload a few times: fixed order, or not?

## Rules

- No `XMLHttpRequest`, no `JSON.parse`: `fetch`, `.then`, `response.json()`.
- The first `.then` **returns** the new promise.

## Expected result

Console (Task 1–2, for Morocco):

```
Response {type: 'cors', url: 'http://localhost:5000/countries/v5/names.common/morocco', ok: true, status: 200, …}
ok: true · status: 200 · body is a ReadableStream: true
{data: {…}}
Countries found: 1 · first: Morocco
```

Page after ~10 s: Morocco, Egypt (118.4M, Arabic, Egyptian pound) and Mexico (131.9M, Spanish, Mexican peso), in any order.

## Done when

- [ ] Task 1: the `Response` object read
- [ ] Task 2: `json()` returned and consumed in the next `.then`
- [ ] Task 3: the card rendered
- [ ] Task 4: the short version
- [ ] Task 5: 3 calls, order explained

## Bonus (optional)

Log `response.headers.get('content-type')` in the first `.then`. What does the server say the body is?

## Hints

<details><summary>Task 1</summary>

`response.body instanceof ReadableStream` checks the type of the body.

</details>

<details><summary>Task 2</summary>

`.then` gives the fulfilled value of the promise **it was called on**. Whatever the callback returns becomes the value for the next `.then` (and if it returns a promise, the next `.then` waits for it).

</details>
