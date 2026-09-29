# 09.11 — Optional Chaining (`?.`): Users with missing data

> **Main topic:** `?.` returns `undefined` right away when the value before it is `null` or `undefined`, instead of throwing; on properties, methods (`?.()`), arrays and dynamic keys (`?.[]`), usually with `??` for a default — [JS_S09.md §11](../../../md/JS_S09.md#11-optional-chaining-)
> **Also uses:** `??` (S09 §6), `for-of` (S09 §9), `try...catch` (S16 §18)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

User data from an API is never complete: one user has no address, another no location, another an empty phone list. Reading deep properties crashes the whole app on the first missing piece. You reproduce the crash, see the old `&&` fix, then read everything safely with `?.` and give each missing value a clear default.

## Revise first (10 min)

- [S09 §11 Optional Chaining](../../../md/JS_S09.md#11-optional-chaining-): properties, the loop with `?? 'closed'`, methods, arrays.

## Starting point

- `script.js`: 3 `users` (Sara has everything, Omar has a city but no location, Lina has no address and an empty phone list), `days`, `pharmacyHours` (only 3 days, and Saturday opens at `0`), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The crash, and the old way

1. Inside `try { … } catch (e) { … }`, log `users[1].address.geo.lat`, and log the error in the `catch`:

```
TypeError: Cannot read properties of undefined (reading 'lat')
```

Which part was `undefined`?

2. Write the **old** fix with `if` and `&&` checks, for Omar only: log his latitude if `address` and `geo` exist, else `Old way: no location`.

### Task 2 — `?.` on properties

Loop over `users` and log the city (default `'unknown city'`) and the latitude (default `'no location'`), each with `?.` and `??`:

```
Sara: Rabat · lat 34.02
Omar: Fès · lat no location
Lina: unknown city · lat no location
```

### Task 3 — `?.` on methods and arrays

Loop over `users` again. Call `greet` only if it exists (default `'no greeting'`), and read the first phone only if the list exists (default `'no phone'`):

```
Sara: Hi, I'm Sara · phone 0612345678
Omar: no greeting · phone no phone
Lina: no greeting · phone no phone
```

Lina **has** a `phones` array. Write in a comment why she still gets `no phone`: which part returned `undefined` for her?

Then, for an empty list `const emptyList = [];`, read the name of its first element safely:

```
List empty
```

### Task 4 — `?.[]` with a dynamic key

Loop over `days` and log the opening hour of each day, or `closed`:

```
mon: closed
tue: closed
wed: closed
thu: 12
fri: 11
sat: 0
sun: closed
```

Saturday shows `0`, not `closed`. Which operator made sure of that, and what would `||` have shown?

### Task 5 — When not to use `?.`

Answer in a comment:
1. `users?.length`: `users` is a `const` array declared in this file. Is `?.` useful here? What could it **hide** if you add it everywhere "just in case"?
2. Give one rule for when to use `?.`.

## Rules

- Tasks 2–4: no `if` and no `&&` checks: `?.` and `??` only.
- Every missing value shows a clear default, never `undefined`.

## Expected result

```
TypeError: Cannot read properties of undefined (reading 'lat')
Old way: no location
Sara: Rabat · lat 34.02
Omar: Fès · lat no location
Lina: unknown city · lat no location
Sara: Hi, I'm Sara · phone 0612345678
Omar: no greeting · phone no phone
Lina: no greeting · phone no phone
List empty
mon: closed
tue: closed
wed: closed
thu: 12
fri: 11
sat: 0
sun: closed
```

## Done when

- [ ] Task 1: the crash caught, and the old `&&` fix
- [ ] Task 2: deep reads with `?.` and defaults with `??`
- [ ] Task 3: `?.()` on a method, `?.[0]` on arrays, and Lina's case explained
- [ ] Task 4: `?.[]` with a dynamic key, `0` kept
- [ ] Task 5: when `?.` hides bugs

## Bonus (optional)

Write `getPath(obj, ...keys)`: it walks `obj` along any number of keys with `?.[]` in a `for-of` loop, and returns the value or `undefined`. `getPath(users[0], 'address', 'geo', 'lng')` → `-6.83`, `getPath(users[2], 'address', 'city')` → `undefined`.

## Hints

<details><summary>Task 1</summary>

`users[1].address` exists, but `users[1].address.geo` is `undefined`, and you can't read `.lat` of `undefined`.

</details>

<details><summary>Task 3</summary>

`u.greet?.()` calls the method only if it exists. `u.phones?.[0]`: for Lina, `phones` exists, so `?.` doesn't stop; `[0]` of an empty array is `undefined`, and `??` gives the default.

</details>

<details><summary>Task 4</summary>

`pharmacyHours[day]?.open ?? 'closed'`. `??` keeps the `0`; `||` would treat it as "missing".

</details>

<details><summary>Task 5</summary>

If a value **must** exist, a crash is useful: it tells you exactly where the bug is. `?.` would silently turn the bug into `undefined` further down.

</details>
