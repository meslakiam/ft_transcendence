# 11.04 — `forEach` with Maps and Sets: Travel log

> **Main topic:** `forEach` on a Map calls `(value, key, map)`; on a Set it calls `(value, value, set)` because a Set has no keys; `_` as a throwaway parameter name — [JS_S11.md §4](../../../md/JS_S11.md#4-foreach-with-maps-and-sets)
> **Also uses:** Maps and Sets (S09 §14–17), `??` (S09 §6)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A travel app keeps country dialing codes in a Map and the countries you visited in a Set. You loop over both with `forEach`, find out what the "strange" second parameter of a Set's callback is, and build a trip count Map that you loop over too.

## Revise first (10 min)

- [S11 §4 forEach with Maps and Sets](../../../md/JS_S11.md#4-foreach-with-maps-and-sets).

## Starting point

- `script.js`: a `dialCodes` Map, a `trips` array (one country code per trip), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `forEach` on a Map

Use all 3 parameters:

```
MA: +212 (4 countries)
FR: +33 (4 countries)
ES: +34 (4 countries)
SN: +221 (4 countries)
```

Careful: which comes first in the callback, the key or the value?

### Task 2 — `forEach` on a Set: the 2nd parameter

Make `visited`, a Set from `trips`. Loop over it with a callback that has 2 parameters, and log both and whether they're equal:

```
MA / MA → same: true
FR / FR → same: true
SN / SN → same: true
ES / ES → same: true
```

Write in a comment why the language designers kept a 2nd parameter for Sets at all.

### Task 3 — The throwaway name `_`

Loop over `visited` again with an arrow `(country, _, set)`, and use the dial codes Map:

```
✈️ MA (+212) · 4 unique
✈️ FR (+33) · 4 unique
✈️ SN (+221) · 4 unique
✈️ ES (+34) · 4 unique
```

### Task 4 — Count with a Map, then loop over it

With `trips.forEach`, count the trips per country into a new Map `counts` (use `??`). Then loop over `counts` with `forEach`:

```
MA: 3 trips
FR: 2 trips
SN: 1 trip
ES: 1 trip
```

### Task 5 — The 3 callback signatures

In a comment, write the parameters of the `forEach` callback for an **array**, a **Map** and a **Set**.

## Rules

- `forEach` only (no `for-of`) in this exercise.
- No index or key typed by hand: the callbacks give them.

## Expected result

```
MA: +212 (4 countries)
FR: +33 (4 countries)
ES: +34 (4 countries)
SN: +221 (4 countries)
MA / MA → same: true
FR / FR → same: true
SN / SN → same: true
ES / ES → same: true
✈️ MA (+212) · 4 unique
✈️ FR (+33) · 4 unique
✈️ SN (+221) · 4 unique
✈️ ES (+34) · 4 unique
MA: 3 trips
FR: 2 trips
SN: 1 trip
ES: 1 trip
```

## Done when

- [ ] Task 1: a Map with `(value, key, map)`
- [ ] Task 2: a Set's 2nd parameter, and why it exists
- [ ] Task 3: `_` as a throwaway name
- [ ] Task 4: a count Map built and looped over
- [ ] Task 5: the 3 signatures

## Bonus (optional)

Log the countries you **never** visited: loop over `dialCodes` and keep the keys that `visited` doesn't have. Add `['TN', '+216']` to the Map first so there is one.

## Hints

<details><summary>Task 1</summary>

For Maps, the **value** comes first, then the key: the same order as arrays (element, then index).

</details>

<details><summary>Task 2</summary>

Keeping the same `(value, key, collection)` shape for arrays, Maps and Sets means one callback can be written the same way for all 3.

</details>

<details><summary>Task 4</summary>

`counts.set(country, (counts.get(country) ?? 0) + 1)`.

</details>
