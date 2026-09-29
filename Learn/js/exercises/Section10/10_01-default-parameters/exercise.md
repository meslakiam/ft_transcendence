# 10.01 — Default Parameters: Cinema tickets

> **Main topic:** default parameters: a value used when the argument is `undefined`, defaults that are expressions using **earlier** parameters, skipping an argument with `undefined`, and why `null` doesn't trigger a default — [JS_S10.md §1](../../../md/JS_S10.md#1-default-parameters)
> **Also uses:** enhanced object literals (S09 §10), TDZ (S08 §6), `||` (S09 §5)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A cinema app books tickets with `bookTicket(movie, seats, price, format)`. Most bookings are 1 ticket in 2D at the normal price, so the caller should only need the movie name. You add defaults, make the price depend on the number of seats, skip a parameter in the middle, and meet the 2 traps: `null` is a real value, and a default can't use a parameter that comes **after** it.

## Revise first (10 min)

- [S10 §1 Default Parameters](../../../md/JS_S10.md#1-default-parameters): `createBooking` and the 2 bullet points.

## Starting point

- `script.js`: an empty `bookings` array and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `bookTicket` with defaults

Write `bookTicket(movie, seats, price, format)`:
- defaults: `seats = 1`, `format = '2D'` (the price comes in Task 2; for now give it a default of `60`)
- it creates a booking object with the 4 values (property shorthand), pushes it into `bookings`
- it **returns** `'<movie> · <seats> seat(s) · <format> · <price> DH'` (`seat` without `s` for 1)

```
Dune · 1 seat · 2D · 60 DH
```

### Task 2 — A default built from another parameter

A ticket costs 60 DH, so the default price must be `60 × seats`. Change the price default to use `seats`:

```
Dune · 3 seats · 2D · 180 DH
Dune · 2 seats · 2D · 100 DH
```

(`bookTicket('Dune', 3)` and `bookTicket('Dune', 2, 100)`: a group discount.)

### Task 3 — Skip a parameter

Book 1 IMAX seat for Coco at a special price of 45 DH, **without** typing the number of seats. Then book 2 seats in 3D at the normal price:

```
Coco · 1 seat · IMAX · 45 DH
Up · 2 seats · 3D · 120 DH
```

Write in a comment why `bookTicket('Coco', , 45, 'IMAX')` isn't possible.

### Task 4 — `undefined` vs `null`

Call `bookTicket('Coco', null)`:

```
Coco · null seats · 2D · 0 DH
```

Explain the 2 strange parts in a comment. Then log how many bookings there are:

```
Bookings: 6
```

### Task 5 — The order of parameters

Write a small test function `badOrder(price = 60 * seats, seats = 1)` that returns `price`, and call it inside `try { … } catch (e) { … }`:

```
ReferenceError: Cannot access 'seats' before initialization
```

Which rule of S08 explains it?

### Task 6 — The ES5 way

Before ES6, defaults were written inside the function: `seats = seats || 1;`. Write in a comment what `bookTicket('Dune', 0)` would do with that old way, and with real default parameters. Which one is right for a "0 seats" mistake?

## Rules

- Defaults are written in the parameter list, never inside the function body.
- `bookTicket` returns the text; the calls log it.
- Never type `180`, `120`…: the default computes it.

## Expected result

```
Dune · 1 seat · 2D · 60 DH
Dune · 3 seats · 2D · 180 DH
Dune · 2 seats · 2D · 100 DH
Coco · 1 seat · IMAX · 45 DH
Up · 2 seats · 3D · 120 DH
Coco · null seats · 2D · 0 DH
Bookings: 6
ReferenceError: Cannot access 'seats' before initialization
```

## Done when

- [ ] Task 1: `bookTicket` with defaults, returning the text
- [ ] Task 2: a default that uses `seats`
- [ ] Task 3: `undefined` to skip, and why an empty slot fails
- [ ] Task 4: `null` doesn't trigger a default, explained
- [ ] Task 5: the order error, linked to the TDZ
- [ ] Task 6: the old `||` way compared

## Bonus (optional)

Add a 5th parameter `vip = seats >= 4` (groups of 4 or more are VIP), and show `⭐` at the end of VIP bookings. Can a default use a **function call**, like `price = calcPrice(seats, format)`? Try it.

## Hints

<details><summary>Task 2</summary>

`price = 60 * seats`: when this default runs, `seats` already has its value (given or default), because it's **before** `price` in the list.

</details>

<details><summary>Task 3</summary>

Pass `undefined` explicitly for the argument you want to skip: the default applies.

</details>

<details><summary>Task 4</summary>

Defaults only replace `undefined`. `null` is a value: `seats` is `null`, and `60 * null` is `0` (`null` becomes `0` in math).

</details>

<details><summary>Task 5</summary>

Parameters are created left to right, like `let`. When `price`'s default runs, `seats` is still in its TDZ ([S08 §6](../../../md/JS_S08.md#6-hoisting--the-tdz)).

</details>
