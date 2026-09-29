# 09.02 — Destructuring Objects: Guest profile & bookings

> **Main topic:** object destructuring: by property name, renaming, defaults, nested objects, assigning to existing variables with `( )`, and destructuring a function's parameter object — [JS_S09.md §2](../../../md/JS_S09.md#2-destructuring-objects)
> **Also uses:** ternary (S02 §21), template literals (S02 §10)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A hotel app receives guest data from an API as a nested object. You take out exactly the pieces you need, with clear names, safe defaults for missing fields, and in one line even when they are 3 levels deep. Then you write a booking function that takes **one** options object, so callers can pass the options in any order and skip the ones they don't need.

## Revise first (10 min)

- [S09 §2 Destructuring Objects](../../../md/JS_S09.md#2-destructuring-objects): all the forms, and the `orderDelivery` example.

## Starting point

- `script.js`: the `apiUser` object (with a nested `address`, itself with a nested `geo`) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — By name

In one line, take `fullName` and `email`:

```
Nadia Berrada <nadia@example.ma>
```

Write in a comment: does the order inside `{ }` matter? Why not, unlike arrays?

### Task 2 — Rename

In one line, take `id` as `userId` and `fullName` as `displayName`:

```
User #4812: Nadia Berrada
```

### Task 3 — Defaults

`apiUser` has no `phone` and no `role`. In one line, take `phone` (default `'no phone'`), `role` (default `'guest'`), and `email` renamed to `mail` **with** a default `'none'`:

```
Phone: no phone · role: guest · email: nadia@example.ma
```

Why wasn't the `'none'` default used?

### Task 4 — Nested

In **one** line, take the `city`, and the `lat` and `lng` from inside `geo`:

```
Tangier (35.76, -5.83)
```

### Task 5 — Existing variables

`let lastCity = 'Rabat', lastZip = '10000';` already exist. Give them the city and zip from `apiUser.address` with destructuring:

1. First write it **without** `( )` around the line, run, and write the error in a comment. Why does JavaScript get confused?
2. Fix it:

```
Last known: Tangier 90000
```

### Task 6 — One options object

Write `createBooking({ guest, room, nights, breakfast })`, destructuring the object **in the parameter list**, with defaults: `room = 'standard'`, `nights = 1`, `breakfast = false`. It returns one line; `night` has no `s` when there is 1:

```
Nadia: standard room, 3 nights, breakfast included
Omar: suite room, 1 night, no breakfast
```

The calls are `createBooking({ guest: 'Nadia', nights: 3, breakfast: true })` and `createBooking({ room: 'suite', guest: 'Omar' })`. Write in a comment 2 advantages over `createBooking(guest, room, nights, breakfast)`.

## Rules

- No `apiUser.something` reads to build the logs: destructuring only.
- Tasks 1–5: one destructuring line each.
- `createBooking` returns the string; it doesn't log.

## Expected result

```
Nadia Berrada <nadia@example.ma>
User #4812: Nadia Berrada
Phone: no phone · role: guest · email: nadia@example.ma
Tangier (35.76, -5.83)
Last known: Tangier 90000
Nadia: standard room, 3 nights, breakfast included
Omar: suite room, 1 night, no breakfast
```

The Task 5 error: `SyntaxError: Unexpected token '='`.

## Done when

- [ ] Task 1: by name, and why order doesn't matter
- [ ] Task 2: rename
- [ ] Task 3: defaults, and why `'none'` wasn't used
- [ ] Task 4: 2 levels deep in one line
- [ ] Task 5: the `( )` error explained and fixed
- [ ] Task 6: parameter destructuring with defaults, and 2 advantages

## Bonus (optional)

Call `createBooking()` with **no** argument at all: write the error. Fix the function so it works and returns `undefined: standard room, 1 night, no breakfast`… then make it nicer: give the whole parameter object a default `= {}` and `guest` a default `'Guest'`.

## Hints

<details><summary>Task 3</summary>

A default applies only when the property is `undefined`. `email` exists, so `mail` gets its real value. Syntax for rename + default: `{ email: mail = 'none' }`.

</details>

<details><summary>Task 4</summary>

`const { address: { city, geo: { lat, lng } } } = apiUser;`: `address` and `geo` are only paths here, they don't become variables.

</details>

<details><summary>Task 5</summary>

A line that starts with `{` is read as a **code block**, and you can't assign to a block. Wrapping the whole line in `( )` makes it an expression: `({ city: lastCity, zip: lastZip } = apiUser.address);`.

</details>

<details><summary>Task 6</summary>

`const createBooking = function ({ guest, room = 'standard', nights = 1, breakfast = false }) { … }`. The caller passes **one** object; the function unpacks it.

</details>
