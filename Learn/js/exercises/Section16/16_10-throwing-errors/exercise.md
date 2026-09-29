# 16.10 — Throwing errors manually

> **Main topic:** `fetch` **fulfills** even for a 404 (only network errors reject), so check `response.ok` and `throw new Error(...)` yourself; throwing inside a `.then` rejects the promise that `.then` returns and **skips** straight to `.catch`; a `getJSON(url, errorMsg)` helper keeps it DRY; throw for any "not normal" case (like no neighbour) so **one** `.catch` handles every problem — [JS_S16.md §10](../../../md/JS_S16.md#10-throwing-errors-manually)
> **Also uses:** `.catch` / `.finally` (S16 §9), chaining (S16 §8), form `submit` (S11 §18)
> **Time:** ~35 min · **Run:** start the API, open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Requests answer after **about 10 seconds**, on purpose.

## Goal

A search box for a country and its first neighbour, with clear error messages: an unknown country, an island with no neighbour, or no network. All of them handled by **one** `.catch`.

## Revise first (10 min)

- [S16 §10 Throwing Errors Manually](../../../md/JS_S16.md#10-throwing-errors-manually): the problem, `getJSON`, the "good practice" box.

## Starting point

- `index.html` / `style.css`: finished. A `.search` form (`.search__input`, already filled with `morocco`), `.message`, `.countries`.
- `script.js`: `API`, the elements, `renderCountry(data, className)`, a finished `renderError(msg)`, and `// TODO` markers.

## Tasks

### Task 1 — Check `response.ok` and throw

First, a quick version for one country: in the first `.then`, if the response is not ok, throw `new Error(`Country not found (${response.status})`)`; else return the json. End with a `.catch` that calls `renderError(`💥 ${err.message}`)`.

Try `atlantis`: the page says `💥 Country not found (404)`. Which `.then`s were skipped?

### Task 2 — A `getJSON` helper

`getJSON(url, errorMsg = 'Something went wrong')`: it **returns** the fetch chain that checks `ok` (throwing `${errorMsg} (${status})`) and returns the json.

### Task 3 — Country and neighbour with `getJSON`

`getCountryData(country)` with `getJSON` for both requests (message `'Country not found'`): render the country, then its first neighbour (class `neighbour`). End with `.catch` → `renderError(`💥 ${err.message}`)` and `.finally` (opacity 1).

### Task 4 — No neighbour is an error too

If the country has no neighbour, **throw** `new Error('No neighbour found!')` instead of returning. Try `japan`: the Japan card shows, then `💥 No neighbour found!`.

### Task 5 — Search from the form

On submit (no reload): clear the cards and the message (remove `message--error`), show `Loading…`, and call `getCountryData` with the trimmed input value. Try: `morocco`, `atlantis`, `japan`, then stop the API and try `morocco` again.

## Rules

- Every `fetch` goes through `getJSON`.
- One `.catch` for every kind of error.

## Expected result

| Search | Page |
|---|---|
| `morocco` | Morocco, then Algeria as a neighbour |
| `atlantis` | `💥 Country not found (404)` |
| `japan` | the Japan card, then `💥 No neighbour found!` |
| any, API stopped | `💥 Failed to fetch` |

## Done when

- [ ] Task 1: `response.ok` checked, error thrown
- [ ] Task 2: `getJSON` returns a promise
- [ ] Task 3: 2 requests through `getJSON`, one `.catch`
- [ ] Task 4: "no neighbour" thrown on purpose
- [ ] Task 5: 4 cases shown on the page

## Bonus (optional)

Search `Morocco` with a capital letter and `united states` with a space. Do they work? (Read the endpoint notes in S16 §23.)

## Hints

<details><summary>Task 2</summary>

`getJSON` must **return** `fetch(url).then(...)`, so the caller can keep chaining on it.

</details>

<details><summary>Task 4</summary>

A `throw` inside a `.then` callback is caught by the `.catch` at the end of the chain, like a failed request.

</details>
