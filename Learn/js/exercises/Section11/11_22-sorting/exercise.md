# 11.22 — Sorting arrays: Cities, temperatures & the league table

> **Main topic:** `sort()` mutates the array and compares as **strings** by default; a compare function `(a, b)` returns a negative number (keep `a` first) or a positive one (put `b` first); `a - b` ascending, `b - a` descending; sorting objects by a property — [JS_S11.md §22](../../../md/JS_S11.md#22-sorting-arrays)
> **Also uses:** `slice()` to copy (S11 §1), `forEach` with the index (S11 §3), `map` / `join` (S11 §8)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Put 3 lists in order: city names (easy), temperature readings (where the default `sort` gets it wrong), and a football league table sorted by points, with a tie-break on goals.

## Revise first (10 min)

- [S11 §22 Sorting Arrays](../../../md/JS_S11.md#22-sorting-arrays): the default string order, the compare function rule, the `a - b` shorthand.

## Starting point

- `script.js`: `cities`, `temps` (7 numbers) and `teams` (5 objects: `name`, `points`, `goals`), plus one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Strings: `sort()` mutates

Sort `cities` and keep what `sort` returns in `sorted`. Log it, then log `cities` itself and check if `sorted` and `cities` are the **same** array (`===`):

```
Sorted: Agadir, Casablanca, Fes, Oujda, Rabat, Tangier
cities: Agadir, Casablanca, Fes, Oujda, Rabat, Tangier · same array: true
```

`sort` does not make a new array: it changes the one you call it on, and returns it.

### Task 2 — Numbers: the default sort is wrong

From now on, **never** sort `temps` itself: sort a copy (`temps.slice()`). Sort a copy with no compare function:

```
Default sort: -20, -5, 100, 12, 25, 3, 8
```

In a comment, explain why `100` comes before `12`, and `25` before `3`.

### Task 3 — A compare function with `if` / `return`

Sort a copy in ascending order with a compare function written with 2 `if`s: `return 1` when `a` must go after `b`, `return -1` when `a` must go before:

```
Ascending (if/return): -20, -5, 3, 8, 12, 25, 100
```

### Task 4 — The `a - b` shorthand

Same result in one short arrow function, then the descending version:

```
Ascending (a - b): -20, -5, 3, 8, 12, 25, 100
Descending (b - a): 100, 25, 12, 8, 3, -5, -20
```

In a comment: why does `a - b` work, when the compare function should return "negative or positive"?

### Task 5 — The original stays safe

```
temps unchanged: 12, -5, 3, 100, -20, 8, 25
```

If this line is wrong, one of Tasks 2–4 sorted `temps` itself: fix it.

### Task 6 — The league table

Sort a copy of `teams` by `points`, the most points first. Log the table with a rank (the `forEach` index + 1):

```
1. Wydad — 48 pts
2. Raja — 45 pts
3. FAR — 45 pts
4. Fath — 42 pts
5. Berkane — 39 pts
```

Raja and FAR both have 45: they keep their order from `teams` (Raja is first there).

### Task 7 — Tie-break on goals

Real leagues break ties: when 2 teams have the same points, the one with **more goals** goes first. Write a new compare function:

```
1. Wydad — 48 pts (35 goals)
2. FAR — 45 pts (41 goals)
3. Raja — 45 pts (38 goals)
4. Fath — 42 pts (33 goals)
5. Berkane — 39 pts (30 goals)
```

## Rules

- Tasks 2–7 sort **copies**: `temps` and `teams` never change.
- No loops: `sort`, `forEach`, `map`, `join`.

## Expected result

```
Sorted: Agadir, Casablanca, Fes, Oujda, Rabat, Tangier
cities: Agadir, Casablanca, Fes, Oujda, Rabat, Tangier · same array: true
Default sort: -20, -5, 100, 12, 25, 3, 8
Ascending (if/return): -20, -5, 3, 8, 12, 25, 100
Ascending (a - b): -20, -5, 3, 8, 12, 25, 100
Descending (b - a): 100, 25, 12, 8, 3, -5, -20
temps unchanged: 12, -5, 3, 100, -20, 8, 25
1. Wydad — 48 pts
2. Raja — 45 pts
3. FAR — 45 pts
4. Fath — 42 pts
5. Berkane — 39 pts
1. Wydad — 48 pts (35 goals)
2. FAR — 45 pts (41 goals)
3. Raja — 45 pts (38 goals)
4. Fath — 42 pts (33 goals)
5. Berkane — 39 pts (30 goals)
```

## Done when

- [ ] Task 1: `sort` on strings, and proof that it mutates
- [ ] Task 2: the wrong default order on numbers, explained
- [ ] Task 3: a compare function with `if` / `return`
- [ ] Task 4: `a - b` and `b - a`, explained
- [ ] Task 5: `temps` unchanged
- [ ] Task 6: objects sorted by a number property
- [ ] Task 7: a tie-break on a 2nd property

## Bonus (optional)

1. Sort a copy of `teams` by `name`, A to Z, with the `if` / `return` style (strings can be compared with `>` and `<`, but not subtracted): `A–Z: Berkane, FAR, Fath, Raja, Wydad`. Why is `FAR` before `Fath`? (Compare the 2nd letters: uppercase letters come before lowercase ones.)
2. Try `['b', 3, 'a', 10, 'B'].sort()` in the console. The lesson says: don't sort mixed arrays. Can you see why?

## Hints

<details><summary>Task 2</summary>

With no compare function, every number is turned into a string first, then compared character by character, like words in a dictionary.

</details>

<details><summary>Task 4</summary>

If `a` is smaller, `a - b` is negative; if `a` is bigger, it is positive. Only the **sign** matters.

</details>

<details><summary>Task 7</summary>

Inside the compare function: if the points are different, return the points difference (most first); else return the goals difference (most first).

</details>
