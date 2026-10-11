# 09.22 TS — Tuples, Unions and Literal Numbers: Receipt printer, typed

> **TS part of:** [09.22 — Strings — Part 3](../exercise.md) (the same list, name and cart; do the JS part first)
> **Main topic:** `split` gives a `string[]` (TypeScript can't know how many parts there are), the cart needs a tuple type before `padEnd` and `toFixed` compile, a `string | number` parameter must be converted before `slice`, and a literal union of numbers (`0 | 1 | … | 5`) stops `repeat` from crashing — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#tuples), [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types)
> **Also uses:** union types (TS_S02 §5), return types (TS_S02 §10), destructuring (TS_S05 §7), arrow functions with types (TS_S05 §3)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You print the receipt again with typed helpers. The cart of the JS part is an array of pairs, so TypeScript infers that each value may be a string **or** a number, and neither `padEnd` nor `toFixed` compiles: a tuple type fixes it. The phone mask accepts both kinds of input, so its parameter is a union, and the star rating becomes a literal union that refuses a rating of 6, which crashed `repeat` in JavaScript. You train choosing the narrowest type for each input.

## Revise first (10 min)

- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples) and [§8 Literal types](../../../../../ts/md/TS_S02.md#literal-types) ("literal types work with numbers too").
- [TS_S02 §5 Union types](../../../../../ts/md/TS_S02.md#union-types).
- [JS S09 §22 Strings — Part 3](../../../../md/JS_S09.md#22-strings--part-3).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `list`, `fullName` and `cart` of the JS part (`cart` **without** a type), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the receipt page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_22-strings-part3/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `split` and `join`

1. Like the JS part. Hover over `list.split(',')`:

```
4 items: milk | bread | mint tea | honey
```

2. Split `fullName` into `first` and `last` with destructuring, and build the title with `join(' ')`. Hover over `last`. Answer in a comment: if `fullName` had only one word, what would `last` be when the code runs? Does its type say so?

```
Mr. Yassine ALAOUI
```

### Task 2 — Capitalize every word

Write `capitalizeName(name: string): string` like the JS part:

```
Fatima Zahra El Amrani
```

### Task 3 — An aligned receipt

1. Hover over `cart`. Loop over it with `[name, price]` and call `name.padEnd(12, '.')` and `price.toFixed(2)`: write the 2 errors.
2. Create `type CartLine` (a tuple: a name, a price) and give `cart` the type `CartLine[]`.
3. Write `receiptLine(name: string, price: number): string` like the JS part, and print the receipt:

```
Milk........    8.00
Bread.......    1.50
Mint tea....   12.00
Honey.......   45.00
--------------------
TOTAL.......   66.50
```

4. Log the `length` of the total line (`20`). Answer in a comment: can TypeScript check that every line is 20 characters?

### Task 4 — Mask a phone number

Write `maskPhone(phone: string | number): string`. Call `phone.slice(-4)` directly once: write the error. Convert first, then mask:

```
******5678
*****5678
```

Why is the second one shorter?

### Task 5 — Star ratings

1. Create `type Rating = 0 | 1 | 2 | 3 | 4 | 5;` and write the arrow `stars(rating: Rating): string`. Log the 3 ratings from a `Rating[]` array:

```
5/5 ★★★★★
3/5 ★★★☆☆
0/5 ☆☆☆☆☆
```

2. Call `stars(6)` and `stars(3.5)` once: write the errors. What would the JS part have done with `stars(6)`?

## Rules

- No `any`, no `as`.
- No loops over characters: `split`, `join`, `pad…`, `repeat` do the work.
- Every function has typed parameters and a return type, and returns a string; only the calls log.

## Expected result

`tsc` prints nothing. **Console:**

```
4 items: milk | bread | mint tea | honey
Mr. Yassine ALAOUI
Fatima Zahra El Amrani
Milk........    8.00
Bread.......    1.50
Mint tea....   12.00
Honey.......   45.00
--------------------
TOTAL.......   66.50
20
******5678
*****5678
5/5 ★★★★★
3/5 ★★★☆☆
0/5 ☆☆☆☆☆
```

## Done when

- [ ] Task 1: `split` & `join`, and what the type of `last` doesn't say
- [ ] Task 2: `capitalizeName`
- [ ] Task 3: the 2 errors, `CartLine`, `receiptLine`, the length check
- [ ] Task 4: the union parameter, the `slice` error, the conversion
- [ ] Task 5: `Rating`, and the 2 errors
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `centered(text: string, width: number): string` and print `SOUK SHOP` centered on 20 characters. Then turn on `noUncheckedIndexedAccess` for a moment ([TS_S03 §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson)): which lines of your file report errors now (think of `first[0]` and `last`)? Turn it off again.

## Hints

<details><summary>Task 1</summary>

`split` returns a `string[]`, and destructuring an array gives its element type, `string`, for every position. If the array is shorter, the variable is `undefined` when the code runs, even though its type says `string`.

</details>

<details><summary>Task 3</summary>

From `[['Milk', 8], …]`, TypeScript infers `(string | number)[][]`: any position may hold either. A tuple `[string, number]` says which type is where, like the station readings of 09.01.

</details>

<details><summary>Task 5</summary>

`'☆'.repeat(5 - 6)` asks for `-1` stars: JavaScript throws `RangeError: Invalid count value: -1`. With `Rating`, only the 6 numbers `0` to `5` are accepted.

</details>
