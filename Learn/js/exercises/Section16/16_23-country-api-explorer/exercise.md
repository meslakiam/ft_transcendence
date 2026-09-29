# 16.23 — Our own country API: an explorer page

> **Main topic:** the team's own country API (ASP.NET, in `country/`): why it exists (restcountries v2 is outdated, v5 needs a subscription); its endpoints (a page of all countries with `limit` / `offset`, and `/{property}/{value}` for `names.common`, `codes.alpha_3`, `region`, `capitals`, `languages`, `currencies`, `landlocked`...); the answer shape `{ data: { objects, meta } }` and the error shape `{ errors: [{ message }] }`; CORS switched on — [JS_S16.md §23](../../../md/JS_S16.md#23-our-own-country-api)
> **Also uses:** `async` / `await` + `try...catch` (S16 §17–18), `encodeURIComponent`, `insertAdjacentHTML` (S13 §2)
> **Time:** ~45 min · **Run:** start the API, open `index.html` with **Live Server** → page

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). The **list** (`/countries/v5?limit=…`) answers at once; searches by property answer after **about 10 seconds**, on purpose.

## Goal

A small tool to explore the API: browse all countries 10 at a time, search by any property, and show the server's own error messages when something is wrong.

## Revise first (10 min)

- [S16 §23 Our Own Country API](../../../md/JS_S16.md#23-our-own-country-api): the endpoints table, the notes below it, the response shape.

## Starting point

- `index.html` / `style.css`: finished. A `.search` form (a `<select>` of properties, including a fake `colour`, and a value input), a pager (`.btn-prev`, `.meta`, `.btn-next`), `.message`, and an empty `.results` list. The CSS styles `.result` and `.result__capital`, and `message--error` / `message--loading`.
- `script.js`: `API`, `PAGE_SIZE = 10`, the elements, and `// TODO` markers.

## Tasks

### Task 1 — `getJSON` that keeps the server's message

`getJSON(url)` (async): fetch, then read the json **even when** the response is not ok; if not ok, throw `new Error(data.errors[0].message)` (the server's own sentence); else return the data.

### Task 2 — Render a list of countries

`renderList(countries)`: empty the list, then one `<li class="result">` per country: `🇲🇦 Morocco` on the left, the capital on the right in a `.result__capital` span (`—` when there's none: Antarctica has no capital).

### Task 3 — Browse page by page

`browse(page)`: get `${API}?limit=${PAGE_SIZE}&offset=${page * PAGE_SIZE}`, render the list, show `Page 1 of 25 · 250 countries` in `.meta` (from `meta.total`), and disable **Prev** on the first page and **Next** when `meta.more` is `false`. Call `browse(0)` on load; the buttons move one page back / forward.

### Task 4 — Search by any property

On submit: show `Searching…` (loading), then get `${API}/${property}/${encodeURIComponent(value)}?limit=100`, render the results, and show `59 countries with region = africa` in `.meta` (hide the pager buttons' effect: disable both). Errors go to `.message` with `message--error`.

Try:

| Search | Result |
|---|---|
| region · `africa` | 59 countries (Algeria, Angola, Benin…) |
| languages · `french` | 46 countries |
| currencies · `EUR` | 38 countries |
| landlocked · `true` | 45 countries |
| capitals · `rabat` | 1: Morocco |
| codes.alpha_3 · `MAR` | 1: Morocco |

### Task 5 — Test the errors

| Try | `.message` |
|---|---|
| region · `atlantis` | `No country found with region = 'atlantis'.` |
| colour · `blue` | `'colour' is not a readable property. Use one of: names.common, …` |
| (in the console) `getJSON(`${API}?limit=0`)` | rejects with `Limit must be an integer between 1 and 500.` |

In a comment: why does the page, on port 5500, get to read answers from port 5000? What would happen without the API's CORS setting?

## Rules

- Every request goes through `getJSON`.
- The error texts come from the server, not typed in your code.

## Expected result

- On load: page 1 (Afghanistan · Kabul … Argentina · Buenos Aires), `Page 1 of 25 · 250 countries`, Prev disabled.
- Last page (25): Vanuatu … Åland Islands, Next disabled.
- The searches and errors of Tasks 4–5.

## Done when

- [ ] Task 1: `getJSON` throws the server's message
- [ ] Task 2: a list with flags and capitals (and `—`)
- [ ] Task 3: 25 pages, buttons enabled / disabled correctly
- [ ] Task 4: 6 searches work
- [ ] Task 5: 3 errors shown, CORS explained

## Bonus (optional)

Click a country in the list to open its full card (reuse `renderCountry` from the other exercises, with a `codes.alpha_3` request). Use event delegation on `.results`.

## Hints

<details><summary>Task 1</summary>

A 404 answer from this API still has a JSON body (`{ errors: [...] }`), so `await res.json()` works before you check `res.ok`.

</details>

<details><summary>Task 3</summary>

Keep the current page in a `let`. Pages are 0-based in the code (`offset = page × 10`) but 1-based for humans (`Page 1`). The number of pages is `Math.ceil(total / PAGE_SIZE)`.

</details>
