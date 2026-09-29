# 11.17 — `find`, `findLast`, `findIndex`, `findLastIndex`: Parcel tracker

> **Main topic:** `find` returns the **first element** that passes a test (or `undefined`), `findLast` the last one; `findIndex` / `findLastIndex` return its **index** (or `-1`); `find` vs `filter`, `findIndex` vs `indexOf` — [JS_S11.md §17](../../../md/JS_S11.md#17-find-findlast-findindex-findlastindex)
> **Also uses:** `?.` and `??` (S09 §6, §11), `splice` (S11 §1), `filter` / `map` (S11 §8, §10)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A delivery company tracks parcels in an array of objects. A customer types a tracking code: find **the** parcel. The lost parcel must be removed from the list: find its **position** first. The dashboard shows the last delivered parcel and how long ago the last heavy one was sent. Each question is one method of the `find` family.

## Revise first (10 min)

- [S11 §17 find, findLast, findIndex, findLastIndex](../../../md/JS_S11.md#17-find-findlast-findindex-findlastindex).

## Starting point

- `script.js`: `parcels` (5 objects, oldest first) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Find by code

Write the arrow `findParcel(code)`. Use it for an existing code, and for a code that doesn't exist (read its status safely with `?.` and `??`):

```
MA-104: Tangier, 12 kg
MA-999: not found
```

### Task 2 — `find` vs `filter`

The first parcel to Rabat, and **all** the parcels to Rabat:

```
First to Rabat: MA-101 · all to Rabat: MA-101, MA-103, MA-105
```

Write in a comment the 2 differences between what `find` and `filter` return.

### Task 3 — `findLast`

```
Last delivered: MA-105
```

### Task 4 — `findIndex` + `splice`

The lost parcel must leave the list. Find its index, log it, then remove it with `splice`:

```
Lost parcel index: 2
After removing: MA-101, MA-102, MA-104, MA-105
```

Why can't you use `indexOf` here?

### Task 5 — `findLastIndex`

The index of the last parcel over 5 kg, and how many parcels ago that was (`length − index`), like the lesson's "latest large movement":

```
Last heavy parcel: MA-104, 2 parcels ago
```

### Task 6 — Nothing found, and `indexOf`

1. What `findIndex` and `find` give when nothing passes the test:

```
findIndex none: -1 · find none: undefined
```

2. `indexOf` works on values: find `'MA-104'` in an array of codes. Then try `indexOf` with a **copy** of the first parcel object:

```
indexOf MA-104: 2 · indexOf an object copy: -1
```

Why `-1` for the copy?

## Rules

- One `find…` method per question; no loops.
- Task 4 changes `parcels`; the later tasks use the changed list.

## Expected result

```
MA-104: Tangier, 12 kg
MA-999: not found
First to Rabat: MA-101 · all to Rabat: MA-101, MA-103, MA-105
Last delivered: MA-105
Lost parcel index: 2
After removing: MA-101, MA-102, MA-104, MA-105
Last heavy parcel: MA-104, 2 parcels ago
findIndex none: -1 · find none: undefined
indexOf MA-104: 2 · indexOf an object copy: -1
```

## Done when

- [ ] Task 1: `find`, and a safe "not found"
- [ ] Task 2: `find` vs `filter`
- [ ] Task 3: `findLast`
- [ ] Task 4: `findIndex` + `splice`, and why not `indexOf`
- [ ] Task 5: `findLastIndex` and "ago"
- [ ] Task 6: the "nothing found" values, and `indexOf` on objects

## Bonus (optional)

Write `updateStatus(code, newStatus)`: it finds the parcel and changes its status, or logs `No parcel MA-…`. Mark `MA-102` as delivered, then run Task 3 again: which parcel is the last delivered now?

## Hints

<details><summary>Task 1</summary>

`findParcel('MA-999')` is `undefined`, so `findParcel('MA-999')?.status` is `undefined` too (no error), and `??` gives the default.

</details>

<details><summary>Task 4</summary>

`indexOf` needs the exact **value** to look for. You only know a **condition** (`status === 'lost'`): that's `findIndex`.

</details>

<details><summary>Task 6</summary>

`indexOf` compares with `===`: a copy is a different object, even with the same content.

</details>
