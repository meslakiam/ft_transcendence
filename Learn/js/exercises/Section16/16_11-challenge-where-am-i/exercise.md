# 16.11 — Challenge #1: `whereAmI` (reverse geocoding)

> **Main topic:** the idea of Challenge #1: a chain of 2 different APIs: coordinates → a place (**reverse geocoding**, a 3rd-party API) → its country (our API, by 2-letter code) → a card; `fetch` + `.then` only; check `ok` and throw for 403 / 404 (fetch doesn't reject for them); one `.catch` at the end — [JS_S16.md §11](../../../md/JS_S16.md#11-challenge-1--whereami-reverse-geocoding)
> **Also uses:** chaining (S16 §8), throwing errors (S16 §10), template literals (S02 §10)
> **Time:** ~35 min · **Run:** start the API, open `index.html` with **Live Server** (needs internet) → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root); it answers after **about 10 seconds**, on purpose. The geocoding API is BigDataCloud (online, free, no key); it answers quickly.

## Goal

Given only GPS coordinates, say which city they point to and show the country's card.

## Revise first (10 min)

- [S16 §11 Challenge #1](../../../md/JS_S16.md#11-challenge-1--whereami-reverse-geocoding): the 5 steps and the note about `countryCode`.

## Starting point

- `index.html` / `style.css`: finished (the country page).
- `script.js`: `API`, `GEO` (the geocoding URL without the query), `countriesContainer`, `renderCountry`, and `// TODO` markers.

The geocoding URL takes 2 query parameters: `${GEO}?latitude=${lat}&longitude=${lng}`.

## Tasks

### Task 1 — `whereAmI(lat, lng)`

Fetch the geocoding URL for the coordinates and log the whole answer. Find the fields for the **city**, the **country name** and the **2-letter country code**.

### Task 2 — A sentence

From that answer, log:

```
You are in Rabat, Morocco
```

### Task 3 — Handle errors

The geocoding API allows only a few requests per second; when you go over, it answers **403**, and `fetch` doesn't reject for that. If the response is not ok, throw `Problem with geocoding (403)` (with the real status). Add one `.catch` at the end that logs `${err.message} 💥`.

### Task 4 — The country card

Use the **2-letter code** from the answer to get the country from our API: `${API}/codes.alpha_2/${code}`. Check `ok` (throw `Country not found (404)`), then render it.

### Task 5 — Test data

Call it for Rabat `34.020, -6.841`, Cairo `30.044, 31.236`, and Tokyo `35.676, 139.650`:

```
You are in Rabat, Morocco
You are in Cairo, Egypt
You are in Tokyo, Japan
```

(The 3 lines come in the order the answers arrive.) After ~10 seconds, 3 cards: Morocco, Egypt, Japan.

Then try `0, 0` (in the ocean): what does the geocoding API return, and what happens in your chain?

## Rules

- `fetch` + `.then` only (no `getJSON`, no `async`/`await`: they come later).
- No country name search: use the code.

## Expected result

```
You are in Rabat, Morocco
You are in Cairo, Egypt
You are in Tokyo, Japan
```

Page: the Morocco, Egypt and Japan cards.

## Done when

- [ ] Task 1: the geocoding answer explored
- [ ] Task 2: the sentence
- [ ] Task 3: a 403 turned into a thrown error, one `.catch`
- [ ] Task 4: the country found by code and rendered
- [ ] Task 5: 3 places, and the `0, 0` case explained

## Bonus (optional)

Click 6 times quickly on a button that calls `whereAmI` for Casablanca (`33.573, -7.589`). Do you get a 403? Does your message show?

## Hints

<details><summary>Task 1</summary>

Look for `city`, `countryName` and `countryCode` in the logged object.

</details>

<details><summary>Task 4</summary>

Return the 2nd `fetch` from the `.then` that logs the sentence, then check `ok` and read the json in the next `.then`, like in 16.10.

</details>
