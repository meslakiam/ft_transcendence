# 10.01 TS — Defaults Make Parameters Optional: Cinema tickets, typed

> **TS part of:** [10.01 — Default Parameters](../exercise.md) (the same cinema bookings; do the JS part first)
> **Main topic:** a parameter with a default gets its type from the default and becomes **optional** for the caller (`seats?: number`), while inside the function it's never `undefined`; the 2 traps of the JS part never compile: `null` isn't `undefined`, and a default can't use a parameter declared after it — [TS_S05.md §4](../../../../../ts/md/TS_S05.md#4-default-function-parameters), [TS_S02.md §14](../../../../../ts/md/TS_S02.md#optional-parameters)
> **Also uses:** literal types (TS_S02 §8), object type aliases (TS_S02 §9), return types (TS_S02 §10), a typed empty array (TS_S04 §5)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write `bookTicket` again and hover over it: every parameter with a default shows up with a `?`, so the caller may leave it out, and its type comes from the default value. Inside the function the default guarantees a value, so there's no `undefined` to handle. The `null` booking and the wrong parameter order, 2 runtime surprises in the JS part, are compile errors here. Last, you compare the old ES5 `||` default with a real one through their types. You train reading what a default does to a function's type.

## Revise first (10 min)

- [TS_S05 §4 Default Function Parameters](../../../../../ts/md/TS_S05.md#4-default-function-parameters) and [Defaults must be last](../../../../../ts/md/TS_S05.md#defaults-must-be-last).
- [TS_S02 §14 Optional parameters](../../../../../ts/md/TS_S02.md#optional-parameters).
- [JS S10 §1 Default Parameters](../../../../md/JS_S10.md#1-default-parameters).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `const bookings = [];` and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the cinema page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_01-default-parameters/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `bookTicket` with defaults

1. Hover over `bookings`: what can it hold for TypeScript? Create `type Format = '2D' | '3D' | 'IMAX';` and `type Booking` (`movie`, `seats`, `price`, `format`), and give `bookings` the type `Booking[]`.
2. Write `bookTicket(movie: string, seats = 1, price = 60, format = '2D'): string` like the JS part (it pushes a `Booking` and returns the text). Write the error you get at the `push`, hover over `format`, and fix it with a type on that parameter: `format: Format = '2D'`.
3. Hover over `bookTicket`: what does the `?` after `seats`, `price` and `format` mean for the caller? Hover over `seats` inside the function: can it be `undefined` there?

```
Dune · 1 seat · 2D · 60 DH
```

### Task 2 — A default built from another parameter

Change the price default to `60 * seats`, like the JS part. Hover over `price`: where did its type come from?

```
Dune · 3 seats · 2D · 180 DH
Dune · 2 seats · 2D · 100 DH
```

### Task 3 — Skip a parameter

Like the JS part, with `undefined` for the seats, then the normal price for 2 seats in 3D:

```
Coco · 1 seat · IMAX · 45 DH
Up · 2 seats · 3D · 120 DH
```

Write `'imax'` (lower case) once: write the error.

### Task 4 — `undefined` vs `null`

Call `bookTicket('Coco', null)` once: write the error. What did the JS part print for this call? Remove it, and log the count:

```
Bookings: 5
```

### Task 5 — The order of parameters

Write `badOrder(price = 60 * seats, seats = 1)` once: write the error. In the JS part, when did you find this mistake? Remove it.

### Task 6 — The ES5 way, through the types

Write `oldSeats(seats?: number): number` with the ES5 line `seats = seats || 1;`, and `newSeats(seats = 1): number`. Hover over `seats` in both functions (in `oldSeats`, before and after the `||` line). Then log:

```
0 seats, old way: 1 · default parameter: 0
```

Which one is right for a "0 seats" mistake? Can the types tell you?

## Rules

- No `any`, no `as`.
- Defaults are written in the parameter list (except the ES5 test of Task 6).
- `bookTicket` returns the text; the calls log it. Never type `180`, `120`…: the default computes it.

## Expected result

`tsc` prints nothing. **Console:**

```
Dune · 1 seat · 2D · 60 DH
Dune · 3 seats · 2D · 180 DH
Dune · 2 seats · 2D · 100 DH
Coco · 1 seat · IMAX · 45 DH
Up · 2 seats · 3D · 120 DH
Bookings: 5
0 seats, old way: 1 · default parameter: 0
```

The JS part's `null` booking and `ReferenceError` lines are gone: those calls don't compile.

## Done when

- [ ] Task 1: `Booking[]`, the `format` error and its type, the `?` in the hover
- [ ] Task 2: a default that uses `seats`, and the inferred `number`
- [ ] Task 3: `undefined` to skip, the `'imax'` error
- [ ] Task 4: the `null` error
- [ ] Task 5: the order error at compile time
- [ ] Task 6: `?` vs a default, through their types
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add `vip = seats >= 4` as a 5th parameter and show `⭐` for VIP bookings. Hover over `vip`: which type did the default give it? Then try `price = calcPrice(seats, format)` with a typed `calcPrice(seats: number, format: Format): number` declared above `bookTicket`.

## Hints

<details><summary>Task 1</summary>

`format = '2D'` gets the type `string` from its default (any text), and a `Booking` needs a `Format`. With `format: Format = '2D'`, the default must be a `Format`, and so must every argument.

</details>

<details><summary>Task 4</summary>

The type of an optional parameter is `number | undefined`: `undefined` triggers the default, `null` is another value and another type. In JavaScript, `60 * null` was `0`.

</details>

<details><summary>Task 6</summary>

`seats?: number` is `number | undefined` inside the function, until a line like `seats = seats || 1` narrows it. A default parameter is a `number` from the start. Both end as a `number`: `0 || 1` is still valid math for TypeScript.

</details>
