# 11.20 — `flat` and `flatMap`: Timetable & café orders

> **Main topic:** `flat(depth = 1)` removes nesting from arrays of arrays; `flatMap` = `map` then `flat(1)` in one step, perfect to collect the arrays inside a list of objects — [JS_S11.md §20](../../../md/JS_S11.md#20-flat-and-flatmap)
> **Also uses:** `some` (S11 §19), Sets (S09 §14), `reduce` / `filter` (S11 §10–11), `Array.isArray`
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A school timetable was saved with messy nesting, teachers each have a list of classes, and café orders each contain a list of items. In all 3 cases the data you want is **inside** inner arrays. You flatten it with `flat` and `flatMap`, then count, dedupe and sum it.

## Revise first (10 min)

- [S11 §20 flat and flatMap](../../../md/JS_S11.md#20-flat-and-flatmap).

## Starting point

- `script.js`: a nested `schedule`, `teachers` (each with a `classes` array), `orders` (each with an `items` array), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

`Array.isArray(x)` returns `true` when `x` is an array. You can pass it by name to `some`: `list.some(Array.isArray)`.

## Tasks

### Task 1 — `flat()`, one level

Flatten `schedule` with `flat()`. Log how many items, and whether some item is **still** an array:

```
flat(): 7 items · still nested: true
```

Which item is still an array, and why?

### Task 2 — `flat(2)`

```
flat(2): 8 items · still nested: false
```

### Task 3 — Unique subjects

The subjects of the week, each once, in one expression:

```
Subjects: Math, Physics, English, Art, Music, Sport, History
```

### Task 4 — `map` + `flat` vs `flatMap`

All the classes taught, from `teachers`, first with `map` then `flat`, then with `flatMap`:

```
All classes (map + flat): Math, Physics, English, Art, Music, History
All classes (flatMap): Math, Physics, English, Art, Music, History
```

Why does the lesson prefer `flatMap` here?

### Task 5 — `flatMap` on orders

With `flatMap`, get every item of every order in one array. Then log how many items were sold, the total revenue, and how many teas:

```
Items sold: 6 · revenue: 107 DH · teas: 2
```

## Rules

- No loops and no `concat` / spread to flatten: `flat` / `flatMap` only.
- `schedule`, `teachers` and `orders` never change.

## Expected result

```
flat(): 7 items · still nested: true
flat(2): 8 items · still nested: false
Subjects: Math, Physics, English, Art, Music, Sport, History
All classes (map + flat): Math, Physics, English, Art, Music, History
All classes (flatMap): Math, Physics, English, Art, Music, History
Items sold: 6 · revenue: 107 DH · teas: 2
```

## Done when

- [ ] Task 1: `flat()` and the item still nested
- [ ] Task 2: `flat(2)`
- [ ] Task 3: unique subjects in one expression
- [ ] Task 4: `map` + `flat` vs `flatMap`
- [ ] Task 5: items of all orders, counted and summed

## Bonus (optional)

`flatMap` only flattens **one** level. Try `schedule.flatMap(day => day)` and check with `some(Array.isArray)`: is it fully flat? Then find a depth that always works, whatever the nesting (`flat(Infinity)`).

## Hints

<details><summary>Task 1</summary>

`['English', ['Art', 'Music']]` loses its outer brackets, but `['Art', 'Music']` was 2 levels deep: it stays an array.

</details>

<details><summary>Task 3</summary>

Flatten fully first, then the unique-values trick from S09: a Set inside a spread.

</details>

<details><summary>Task 5</summary>

The `flatMap` callback returns each order's `items` array: the result is the 6 item objects. Then `reduce` for the revenue, `filter` + `length` for the teas.

</details>
