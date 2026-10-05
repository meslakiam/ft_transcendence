# 02.13 TS — No Silent Coercion: Grocery order form, typed

> **TS part of:** [02.13 — Type Conversion & Coercion](../exercise.md) (the same cart and form)
> **Main topic:** TypeScript refuses most coercions, so you convert by hand, once; and a parse function that returns `number | null` instead of `NaN` — [TS_S01.md §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo), [TS_S02.md §3](../../../../../ts/md/TS_S02.md#3-type-inference), [§11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing)
> **Also uses:** union return types (TS_S04 §4), typed `querySelector` (TS_S15 §5), `Number()` (JS S02 §13), `Number.isNaN` (JS S12 §1), `classList` (JS S07 §8)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

In JavaScript, strings and numbers mix silently, and you get `37.510` instead of `47.5`. TypeScript refuses most of these mixes, so the `37.510` bug and the `items` bug of the JS part become compile errors. But not all of them: `+` with a string, and comparing two strings, still compile. Then you build the order form with `parseAmount`, which returns `null` for a bad input, so the compiler makes you handle it. You train converting at the edge of your program, and making "invalid" visible in the types.

## Revise first (10 min)

- [JS S02 §13 Type Conversion & Coercion](../../../../md/JS_S02.md#13-type-conversion--coercion): the 3 rules.
- [TS_S01 §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo): a value from an input is a string, convert it.
- [TS_S02 §3 Type Inference](../../../../../ts/md/TS_S02.md#3-type-inference): a variable keeps the type of its first value.
- [TS_S04 §4 A union return type](../../../../../ts/md/TS_S04.md#a-union-return-type).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`:
  - Task 1: a list of 10 expressions to predict.
  - Task 2: the cart values as strings, and the wrong total line **inside a comment**.
  - Task 3: the `items` script of the JS part, **inside comments**.
  - Task 4: a `// TODO` marker.
- `index.html`: the order form of the JS part (`../style.css`): `#qty` and `#price` (text inputs), `.btn-add`, and the empty `.result`. It loads `dist/app.js`.
- `../style.css` has `.ok` (green result) and `.error` (red result).

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_13-type-conversion/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Which coercions compile?

1. **Before** you run anything, write ✅ (compiles) or ❌ (error) after each of the 10 expressions.
2. Log all 10, one `console.log(expression)` per line, and run `tsc`. Write the error code(s) next to each ❌ (one line can have 2 errors).
3. Write the rule in a comment.
4. Delete the ❌ lines. Change each ✅ line to `console.log(expression, typeof (expression))`. The 6 lines print:

```
52 string
521 string
71 string
true boolean
12.5 number
NaN number
```

Look at the 6 results: TypeScript accepted them, but are they all what a shop wants?

### Task 2 — The `37.510` bug

1. Remove the `//` of the 2 lines under the cart values and run `tsc`. Write the errors.
2. Fix it: convert the 3 values **once**, right after the text values, into `qty`, `price` and `shipping` with `Number()`.
3. Add a type on purpose: `const total: number = …`. Convert `qty` and `price`, but keep `shippingText` in the formula. Run `tsc` and write the error. Then use `shipping`.

```
Total: 47.5 DH
```

### Task 3 — `items` keeps its type

1. Remove the `//` of the 5 `items` lines and run `tsc`. Write the errors. Which lines are refused, and why does `items + 1` compile?
2. Fix it the TypeScript way: convert where the value comes in, `let items = Number('2');`. Run `tsc` again: one line is still refused. Which one, and why is that line the real bug? Delete it.
3. Log `items, typeof items` after each line (4 lines):

```
2 number
3 number
2 number
1 number
```

### Task 4 — The order form

1. Write `parseAmount(text: string): number | null`. It converts `text` with `Number()`. It returns `null` when the result is `NaN` **or** not more than `0`, else the number.

`parseAmount('3')` → `3` · `parseAmount(' 3 ')` → `3` · `parseAmount('12,5')` → `null` · `parseAmount('')` → `null` · `parseAmount('abc')` → `null`

2. Try `parseAmount('3') * 2` on purpose. Write the error, then delete it.
3. Select the 2 inputs and `.result` with typed `querySelector`. On a click on `.btn-add`:
   - parse `#qty` and `#price` with `parseAmount`
   - one of them is `null` → `.result` shows `Please enter valid numbers` with `.error`
   - else → `.result` shows `<qty> × <price> DH = <total> DH` with `.ok`
   - the result never has both classes

| Quantity | Price | Page shows |
|---|---|---|
| `3` | `12.5` | `3 × 12.5 DH = 37.5 DH` (green) |
| `4` | `2.25` | `4 × 2.25 DH = 9 DH` (green) |
| `2` | `12,5` | `Please enter valid numbers` (red) |
| *(empty)* | `10` | `Please enter valid numbers` (red) |
| `abc` | `5` | `Please enter valid numbers` (red) |
| ` 3 ` (spaces) | `12.5` | `3 × 12.5 DH = 37.5 DH` (green) |

## Rules

- No `any`, no `as`.
- Convert **once**, right where the value comes in. After that, only numbers.
- `Number()` for the conversion (not `+value` or `parseFloat`).
- No `==`.
- `parseAmount` returns `null` for a bad value, never `NaN`.

## Expected result

`tsc` prints nothing. **Console:**

```
52 string
521 string
71 string
true boolean
12.5 number
NaN number
Total: 47.5 DH
2 number
3 number
2 number
1 number
```

**Page:** the 6 rows of the Task 4 table.

## Done when

- [ ] Task 1: 10 predictions written first, the error codes, the rule, and the 6 lines
- [ ] Task 2: the errors, the conversion once, the `shippingText` error, and `Total: 47.5 DH`
- [ ] Task 3: the errors, the real bug found and deleted, and the 4 lines
- [ ] Task 4: `parseAmount` with `number | null`, the `null` error, and the 6 rows
- [ ] Rules: convert once, no `NaN` out of `parseAmount`

## Bonus (optional)

Accept `12,5` as a price: in `parseAmount`, replace the `,` with a `.` **before** you convert ([JS S09 §21](../../../../md/JS_S09.md#21-strings--part-2)). Then `2` and `12,5` gives `2 × 12.5 DH = 25 DH`. Did you have to change anything outside `parseAmount`? That's the point of converting in one place.

## Hints

<details><summary>Task 1</summary>

`-`, `*`, `/` need numbers on both sides (`TS2362` for the left side, `TS2363` for the right side). `>` needs 2 numbers or 2 strings (`TS2365`). `+` with a string is allowed: it joins. `Number(…)` always gives a `number` type, even when the value is `NaN`.

</details>

<details><summary>Task 2</summary>

`qtyText * priceText` is refused on both sides. Once `qty * price` is a number, `+ shippingText` joins a string again: the result is a string, and the `: number` on `total` catches it.

</details>

<details><summary>Task 3</summary>

`let items = '2'` makes `items` a `string` forever ([TS_S02 §3](../../../../../ts/md/TS_S02.md#3-type-inference)). `items + 1` is a string too, so it's allowed. `items - 1` is a number: it can't go back into a string variable. After `Number('2')`, it's the other way around: which line makes a string?

</details>

<details><summary>Task 4</summary>

`Number('')` is `0`, not `NaN`: that's why "not more than `0`" is in the rule. `Number(' 3 ')` is `3`: `Number` ignores the spaces around. After `if (q === null || p === null) { …; return; }`, both are numbers.

</details>
