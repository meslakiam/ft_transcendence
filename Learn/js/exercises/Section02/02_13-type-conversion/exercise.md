# 02.13 — Type Conversion & Coercion: Grocery order form

> **Main topic:** conversion (`Number()`, `String()`), coercion (`+` vs `- * / < >`), `NaN` — [JS_S02.md §13](../../../md/JS_S02.md#13-type-conversion--coercion)
> **Also uses:** input `.value` and click events (S07 §2–3), `Number.isNaN` (S12 §1), `classList` (S07 §8)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

Everything a user types in a form arrives as a **string**. You first predict what JavaScript does with strings and numbers mixed together, then fix a cart total that gives `37.510` instead of `47.5`, and finally build a small order form that converts its inputs and refuses bad ones. You train when to convert by hand, and how to spot coercion.

## Revise first (10 min)

- [S02 §13 Type Conversion & Coercion](../../../md/JS_S02.md#13-type-conversion--coercion): the 3 rules to remember.
- [S07 §2](../../../md/JS_S07.md#2-selecting--manipulating-elements): input `.value` is **always** a string.
- [S12 §1](../../../md/JS_S12.md#1-converting--checking-numbers): `Number.isNaN`.

## Starting point

- `script.js`:
  - Task 1: a list of 14 expressions to predict.
  - Task 2: the "cart" values as strings, and a **wrong** total line.
  - Task 3: a small `items` script to trace.
  - Task 4: a `// TODO` marker.
- `index.html`: the order form: `#qty` and `#price` (text inputs, so you can type anything), a `.btn-add` button and an empty `.result` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. It has `.ok` (green result) and `.error` (red result).

## Tasks

### Task 1 — Predict, then check

In `script.js`, write your prediction (value **and** type) after each expression, **before** you run anything. Then log each one as `console.log(expression, typeof expression)`, and compare.

| # | Expression |
|---|---|
| 1 | `'5' + 2` |
| 2 | `'5' - 2` |
| 3 | `'5' * '2'` |
| 4 | `'10' / '4'` |
| 5 | `'5' + 2 + 1` |
| 6 | `5 + 2 + '1'` |
| 7 | `'9' > '10'` |
| 8 | `'9' > 10` |
| 9 | `Number('12.5')` |
| 10 | `Number('12,5')` |
| 11 | `Number('')` |
| 12 | `Number('  7 ')` |
| 13 | `String(3.0)` |
| 14 | `typeof NaN` |

For each wrong prediction, write the rule you missed.

### Task 2 — The `37.510` bug

The cart values come from inputs, so they are strings. The line `total` in `script.js` prints `Total: 37.510 DH` instead of `Total: 47.5 DH`.

1. Write in a comment, step by step, what JavaScript does in `qtyText * priceText + shippingText` (which operator runs first, what type comes out of each step).
2. Fix it: create `qty`, `price` and `shipping` as **numbers** with `Number()`, right after the text values, and use them in `total`.

```
Total: 47.5 DH
```

### Task 3 — Trace `items`

The `items` script changes one variable 5 times. Before you run it, write after each line the value and type you expect. Then add `console.log(items, typeof items);` after each line and check:

```
2 string
21 string
20 number
200 string
100 number
```

Write in a comment the lesson for real apps: **when** should you convert an input to a number?

### Task 4 — The order form

When the user clicks `.btn-add`:
1. read `#qty` and `#price`, and convert both to numbers
2. a value is **valid** when it's not `NaN` **and** it's more than `0`
3. both valid → `.result` shows `<qty> × <price> DH = <total> DH` with the class `.ok`
4. else → `.result` shows `Please enter valid numbers` with the class `.error`
5. the result never has both classes

| Quantity | Price | Page shows |
|---|---|---|
| `3` | `12.5` | `3 × 12.5 DH = 37.5 DH` (green) |
| `4` | `2.25` | `4 × 2.25 DH = 9 DH` (green) |
| `2` | `12,5` | `Please enter valid numbers` (red) |
| *(empty)* | `10` | `Please enter valid numbers` (red) |
| `abc` | `5` | `Please enter valid numbers` (red) |
| ` 3 ` (spaces) | `12.5` | `3 × 12.5 DH = 37.5 DH` (green) |

Answer in a comment: why does the empty quantity need the "more than `0`" rule, and not only the `NaN` check?

## Rules

- Convert **once**, right when you read the value. After that, work only with numbers.
- Use `Number()` for conversion (not `+value` or `parseFloat`, which are for S12).
- No `==` anywhere.
- The result color changes only with `classList`.

## Expected result

**Console** (Task 1 is 14 lines of `value type`, first line `52 string`, last line `number string`), then:

```
Total: 47.5 DH
2 string
21 string
20 number
200 string
100 number
```

**Page:** the 6 rows of the Task 4 table give the text and color shown.

## Done when

- [ ] Task 1: 14 predictions written first, then checked, with the missed rules
- [ ] Task 2: the step-by-step comment, and `Total: 47.5 DH` with `Number()`
- [ ] Task 3: the 5 traced lines, and the "when to convert" lesson
- [ ] Task 4: the 6 test rows work, and the "why more than 0" answer
- [ ] Rules: convert once, no `==`

## Bonus (optional)

Accept `12,5` as a price: replace the `,` with a `.` **before** you convert (`replace`, S09 §21). Then `2` and `12,5` gives `2 × 12.5 DH = 25 DH`.

## Hints

<details><summary>Task 1</summary>

`+` with a string on one side → string. `-`, `*`, `/`, `>` → numbers. Two **strings** compared with `>` are compared as text, character by character: `'9' > '10'` compares `'9'` with `'1'`.
`console.log` prints strings without quotes, so `typeof` is the only way to be sure.

</details>

<details><summary>Task 2</summary>

`*` runs first, and it converts. Then `+` sees a number and a **string**.

</details>

<details><summary>Task 3</summary>

Line by line: `+` with a string joins, `-` converts, `+ '0'` joins again, `/` converts again. The type of `items` changes every time: that's dynamic typing plus coercion.

</details>

<details><summary>Task 4</summary>

`Number.isNaN(qty) || qty <= 0` is `true` when `qty` is **not** valid. What is `Number('')`? Is it `NaN`?

</details>
