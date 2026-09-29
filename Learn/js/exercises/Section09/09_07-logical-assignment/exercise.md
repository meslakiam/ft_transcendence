# 09.07 — Logical Assignment Operators: Clean up shop records

> **Main topic:** `||=` (assign if the current value is falsy), `??=` (assign if it's `null` / `undefined`), `&&=` (assign if it's truthy) — [JS_S09.md §7](../../../md/JS_S09.md#7-logical-assignment-operators)
> **Also uses:** `||` and `??` (S09 §5–6), `for-of` (S09 §9), `Object.keys` (S09 §12)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A city guide gets shop records from 3 sources, each with different missing fields. Before showing them, it must fill in default ratings, hide the owners' names for privacy, and make sure every shop has a `tags` array. Each fix is one short line per shop with a logical assignment operator, and each operator makes a different choice about **when** to assign.

## Revise first (10 min)

- [S09 §7 Logical Assignment Operators](../../../md/JS_S09.md#7-logical-assignment-operators): the 3 operators on `rest1` / `rest2`.

## Starting point

- `script.js`: `makeShops()` (returns 3 **fresh** records each time), `describe(shop)` (one line per shop), `let shops = makeShops();`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

The 3 records: **Dar Salam** has a real rating of `0` stars; **Café Luna** has `rating: null` and 1 tag; **Riad Tea** has only a name.

## Tasks

### Task 1 — `||=`

Log `--- ||=`, then for every shop set a default rating of `3` with `||=`, and log every shop with `describe`:

```
--- ||=
Dar Salam · rating 3 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
```

Dar Salam's real 0-star rating was replaced. Write in a comment why.

### Task 2 — `??=`

Start again with `shops = makeShops();`. Log `--- ??=`, set the default rating with `??=`, and log:

```
--- ??=
Dar Salam · rating 0 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
```

### Task 3 — `&&=`

Keep the shops of Task 2. For privacy, replace every **existing** owner name with `'<hidden>'`, using `&&=`. A shop with no owner must stay without one. Log `--- &&=` and the shops:

```
--- &&=
Dar Salam · rating 0 · owner <hidden> · tags none
Café Luna · rating 3 · owner <hidden> · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
```

Then prove that Riad Tea didn't get an `owner` key at all (check `Object.keys(…)` with `includes`):

```
Riad Tea has an owner key: false
```

### Task 4 — `??=` before using an array

Every shop gets the tag `'new'`. But `push` fails on a shop that has no `tags` array. In the same loop: first make sure `tags` exists with `??=` (an empty array), then `push`. Log `--- tags` and the shops:

```
--- tags
Dar Salam · rating 0 · owner <hidden> · tags new
Café Luna · rating 3 · owner <hidden> · tags coffee, new
Riad Tea · rating 3 · owner undefined · tags new
```

Café Luna kept its `coffee` tag. Why wasn't its array replaced?

### Task 5 — The long forms

In a comment, write each operator in its long form, with `||`, `??` or `&&`:
- `x ||= v` is like `x = …`
- `x ??= v` is like `x = …`
- `x &&= v` is like `x = …`

Then say, for each of the 4 tasks, why that operator was the right choice.

## Rules

- Tasks 1–4: one logical assignment per shop, in a `for-of` loop. No `if`, no ternary.
- Never change `makeShops` or `describe`.

## Expected result

```
--- ||=
Dar Salam · rating 3 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
--- ??=
Dar Salam · rating 0 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
--- &&=
Dar Salam · rating 0 · owner <hidden> · tags none
Café Luna · rating 3 · owner <hidden> · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
Riad Tea has an owner key: false
--- tags
Dar Salam · rating 0 · owner <hidden> · tags new
Café Luna · rating 3 · owner <hidden> · tags coffee, new
Riad Tea · rating 3 · owner undefined · tags new
```

## Done when

- [ ] Task 1: `||=`, and why the 0 was lost
- [ ] Task 2: `??=` keeps the 0
- [ ] Task 3: `&&=` hides only existing owners, no new key
- [ ] Task 4: `??=` makes the array safe to `push`
- [ ] Task 5: the 3 long forms, and the choice for each task

## Bonus (optional)

`describe` shows `owner undefined` for Riad Tea. Change **only** the loop of Task 3 (not `describe`) so shops with no owner show `owner unknown`, without giving an owner to shops that had a real name. Which 2 operators do you need, in which order?

## Hints

<details><summary>Task 1</summary>

`s.rating ||= 3` assigns when `s.rating` is falsy, and `0` is falsy.

</details>

<details><summary>Task 3</summary>

`&&=` assigns only when the current value is **truthy**. For Riad Tea, `s.owner` is `undefined`, so nothing happens: no assignment, no new key.

</details>

<details><summary>Task 4</summary>

`s.tags ??= [];` only creates a new array when `tags` is missing. Café Luna's array exists, so `??=` leaves it alone.

</details>
