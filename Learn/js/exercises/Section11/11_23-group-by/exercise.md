# 11.23 — Array grouping (`Object.groupBy`): Shop money & a class

> **Main topic:** `Object.groupBy(array, callback)` returns an **object**: each key is a value the callback returned, each value is the array of elements in that group; several `return`s for several groups; grouping by a property with a destructured parameter — [JS_S11.md §23](../../../md/JS_S11.md#23-array-grouping)
> **Also uses:** `reduce` (S11 §11), `Object.entries` + `for...of` (S09 §9, §12), optional chaining and `??` (S09 §11, §6), object references (S08)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome 117+ → console (or `node script.js` with Node 21+)

## Goal

Sort a shop's day into income and expenses, then put a class of 7 students into groups: by level (4 groups from one callback) and by city (one property). Finish with 2 traps: a group that does not exist, and groups that hold the **same** objects as the original array.

## Revise first (10 min)

- [S11 §23 Array Grouping](../../../md/JS_S11.md#23-array-grouping): the 3 examples (by sign, by activity level, by `type`).
- [S09 §12 Looping Objects](../../../md/JS_S09.md#12-looping-objects-keys-values-entries): `Object.entries`.

## Starting point

- `script.js`: `transactions` (8 amounts in DH) and `students` (7 objects: `name`, `city`, `grade` out of 20), plus one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Income vs expenses

Group `transactions`: positive amounts in `income`, the others in `expenses`. Log each group:

```
income: 250, 1200, 80, 45
expenses: -40, -310, -15, -600
```

Also log the whole result object once, and look at its shape in the console.

### Task 2 — A total per group

Use the 2 arrays from Task 1:

```
Total income: 1575 · total expenses: -965
```

### Task 3 — Groups from a callback with several returns

Group `students` by level: `excellent` (16 or more), `good` (12 or more), `pass` (10 or more), else `fail`. Then loop over the result with `Object.entries` and log the names of each group:

```
excellent: Sara, Hiba
fail: Omar, Adam
good: Lina, Salma
pass: Youssef
```

Why is the order `excellent, fail, good, pass`, and not the order of the `if`s in your callback?

### Task 4 — Group by a property

Group `students` by `city`, with a **destructured** parameter in the callback (`({ city }) => ...`). Log how many students per city:

```
Rabat: 3 students
Fes: 2 students
Tangier: 2 students
```

### Task 5 — A missing group, and the same objects

1. Nobody lives in Casablanca, so the Task 4 result has no `Casablanca` key. Log its count **without** an error:

   ```
   Casablanca: 0 students
   ```

2. Is the first student of the `Rabat` group the **same object** as `students[0]`?

   ```
   Same objects: true
   ```

   In a comment: if you change `grade` on a student inside a group, what happens to `students`?

## Rules

- No loops to build groups: `Object.groupBy` only (the `for...of` in Tasks 3–4 is only for logging).
- `transactions` and `students` never change.

## Expected result

```
income: 250, 1200, 80, 45
expenses: -40, -310, -15, -600
Total income: 1575 · total expenses: -965
excellent: Sara, Hiba
fail: Omar, Adam
good: Lina, Salma
pass: Youssef
Rabat: 3 students
Fes: 2 students
Tangier: 2 students
Casablanca: 0 students
Same objects: true
```

(plus the whole result object of Task 1)

## Done when

- [ ] Task 1: 2 groups from a ternary
- [ ] Task 2: a `reduce` on each group
- [ ] Task 3: 4 groups, logged with `Object.entries`, and the key order explained
- [ ] Task 4: a destructured parameter
- [ ] Task 5: a missing group handled, and the shared objects explained

## Bonus (optional)

Group `students` with a callback that returns a **boolean**: `student => student.grade >= 10`. Log `Object.keys` of the result. What type are the keys: booleans or strings?

## Hints

<details><summary>Task 3</summary>

Like the "very active / active / moderate / inactive" example in §23: `if`s with `return`, from the highest limit down, and a last `return` for everything else. The keys appear in the order of the **first student** found in each group.

</details>

<details><summary>Task 5</summary>

`byCity.Casablanca` is `undefined`. Optional chaining before `.length`, then `??` for the default.

</details>
