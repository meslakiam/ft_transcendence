# 03.10 TS — Challenge #2 (arrays + functions), typed: Hotel city tax

> **TS part of:** [03.10 — Challenge #2 (arrays + functions)](../exercise.md) (the same bookings and tax rule; do the JS part first)
> **Main topic:** reading an array **by index**: `arr[i]` is typed as if the element always exists, `arr.at(i)` admits it may be `undefined`, and `noUncheckedIndexedAccess` makes every index honest — [TS_S03.md §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)
> **Also uses:** typed arrow functions (TS_S05 §3), inferred `number[]` (TS_S02 §6), object type aliases (TS_S02 §9), `at` (JS S11 §2), ternary (JS S02 §21)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the 3 "parallel" arrays of the hotel again: prices, taxes and totals, linked only by their index. Then you look at what TypeScript knows about an index. `prices[5]` is a `number` for TypeScript, even past the end, so a missing booking slips through. With `at(i)`, TypeScript makes you handle the missing booking 3 times, once per array, and it can't see at all when the 3 arrays get out of step. You train asking "can this element be missing?", and see why one array of objects beats 3 parallel arrays.

## Revise first (10 min)

- [TS_S03 §8 An example `tsconfig.json`](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson): the `noUncheckedIndexedAccess` example under the table.
- [TS_S02 §11 Narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if).
- [JS S11 §2 The `at` Method](../../../../md/JS_S11.md#2-the-at-method).
- [JS S03 §10 Challenge #2](../../../../md/JS_S03.md#10-challenge-2--tips-with-arrays).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). You turn one option on and off in Task 4.
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the hotel card of the JS part (`../style.css`). It loads `dist/app.js`.

**The rule** (the same as the JS part): the tax is 5% of the price when the price is between 300 and 1500 DH (both included), else 8%.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_10-arrays-with-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The tax function, typed

Write `calcCityTax(price)` as a one-line arrow with a ternary and a typed parameter.

`calcCityTax(450)` → `22.5` · `calcCityTax(2000)` → `160` · `calcCityTax(1500)` → `75` · `calcCityTax(300)` → `15` · `calcCityTax(299)` → `23.92`

A price typed in a form is a string: add `calcCityTax('450');` on purpose, write the error, delete it.

### Task 2 — 3 parallel arrays

Like the JS part: `prices` = `[450, 2000, 250]`, `taxes` built **directly** from 3 calls of `calcCityTax` by index, `totals` = price + tax by index. Hover over `prices` and `taxes` and write their types. Log:

```
Prices: 450, 2000, 250
Taxes: 22.5, 160, 20
Totals: 472.5, 2160, 270
```

### Task 3 — New bookings

2 new bookings arrive: `1500` and `299`. For each one, store the price in a `const`, `push` it into `prices`, and `push` its tax and its total into the 2 other arrays. Log the 3 arrays again:

```
Prices: 450, 2000, 250, 1500, 299
Taxes: 22.5, 160, 20, 75, 23.92
Totals: 472.5, 2160, 270, 1575, 322.92
```

### Task 4 — One booking by its index

1. Write `dh(amount: number): string`: it returns `<amount> DH`.
2. Write `bookingLine(i: number): string` with `prices[i]`, `taxes[i]` and `totals[i]`, each shown with `dh`. **No** "no booking" check yet. Log `bookingLine(5)`. What does it show, and what did `tsc` say? Hover over `prices[i]` and write its type.
3. Replace the 3 `[i]` with `.at(i)`. Hover over `prices.at(i)`, then run `tsc` and write the errors (how many?).
4. Fix it: store the 3 values in `const`s, and if one of them is `undefined`, return `No booking <number>`. After that `if`, TypeScript knows they are numbers. Log the 3 calls of the JS part:

```
Booking 1: 450 DH + 22.5 DH tax = 472.5 DH
Booking 5: 299 DH + 23.92 DH tax = 322.92 DH
No booking 6
```

5. Now add `"noUncheckedIndexedAccess": true` to `tsconfig.json` for a moment and run `tsc`. How many errors, and where? Why are there errors in Task 2, where the indexes are `0`, `1` and `2`? Remove the option.

### Task 5 — A cancellation

1. The first booking is cancelled: remove it from the 3 arrays with `shift`. Log `bookingLine(0)`:

```
Booking 1: 2000 DH + 160 DH tax = 2160 DH
```

2. Comment out the `shift` of `taxes` only, run `tsc`, and reload. What does `bookingLine(0)` show? What did `tsc` say? Write why TypeScript can't see that the arrays are out of step. Put the line back.
3. Answer in a comment: in Task 4 you checked for `undefined` 3 times. With one array of booking objects, how many checks would you need? (The bonus does it.)

## Rules

- `calcCityTax` is a one-line arrow with a ternary. No `if`.
- Every parameter has a type. No `any`.
- No loops yet: build the arrays by index, like the challenge.
- `bookingLine` uses `at(i)` and returns a string. No `!` to silence `undefined`: check it.
- `noUncheckedIndexedAccess` is off at the end (you only test it).

## Expected result

`tsc` prints nothing. **Console:**

```
Prices: 450, 2000, 250
Taxes: 22.5, 160, 20
Totals: 472.5, 2160, 270
Prices: 450, 2000, 250, 1500, 299
Taxes: 22.5, 160, 20, 75, 23.92
Totals: 472.5, 2160, 270, 1575, 322.92
Booking 1: 450 DH + 22.5 DH tax = 472.5 DH
Booking 5: 299 DH + 23.92 DH tax = 322.92 DH
No booking 6
Booking 1: 2000 DH + 160 DH tax = 2160 DH
```

## Done when

- [ ] Task 1: the typed tax function passes the 5 tests, and the string error
- [ ] Task 2: 3 arrays built by index, and their types
- [ ] Task 3: 2 bookings added to the 3 arrays
- [ ] Task 4: the silent `undefined` with `[i]`, the 3 errors with `at(i)`, the checks, the 3 lines, and the `noUncheckedIndexedAccess` test
- [ ] Task 5: the cancellation, the out-of-step arrays TypeScript can't see, and the "how many checks" answer
- [ ] Rules: no `!`, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, replace the 3 arrays with **one** array of objects. Create `type Booking = { price: number; tax: number; total: number };` and `makeBooking(price: number): Booking`. Build `const bookings: Booking[]` with `push` and `makeBooking`, and rewrite `bookingLine(i)` with `bookings.at(i)`. How many `undefined` checks does it need now? How many `shift` calls does a cancellation need?

## Hints

<details><summary>Task 1</summary>

`const calcCityTax = (price: number) => (… ? … : …);` ([TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-1-one-expression--no-curly-braces-no-return)). The return type is inferred: `number`.

</details>

<details><summary>Task 4</summary>

An array type says what's **in** the array, not how many elements it has, so `prices[i]` is a `number` for TypeScript, whatever `i` is. `at` is declared to return `number | undefined`. One `if` can check the 3 values at once: `if (price === undefined || tax === undefined || total === undefined) { return …; }`, and after it, TypeScript has narrowed all 3 ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)). With `noUncheckedIndexedAccess`, every `arr[i]` gets `| undefined`, even with a number you **know** is valid ([TS_S03 §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson)).

</details>

<details><summary>Task 5</summary>

For TypeScript, `prices`, `taxes` and `totals` are 3 unrelated `number[]`. The link "same index = same booking" only exists in your head. An object keeps the 3 values of a booking together, so they can't get out of step.

</details>
