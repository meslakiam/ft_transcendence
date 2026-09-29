# 02.05 — Data Types: Parcel tracker record

> **Main topic:** the 7 primitive types, `typeof`, dynamic typing, `undefined` vs `null` — [JS_S02.md §5](../../../md/JS_S02.md#5-data-types)
> **Also uses:** template literals (S02 §10), BigInt (S12 §5)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A delivery company keeps one record per parcel. You store every field of the record with the right type, print a type report with `typeof`, and explore the strange cases: `typeof null`, a variable that changes type, two kinds of "empty", and a number too big for `Number`. You train how to know, and check, the type of any value.

## Revise first (10 min)

- [S02 §5 Data Types](../../../md/JS_S02.md#5-data-types): the table of the 7 types, dynamic typing, `undefined` vs `null`, the `typeof null` bug, comments.
- [S12 §5 BigInt](../../../md/JS_S12.md#5-bigint): why big integers lose precision in a `Number`.

## Starting point

- `index.html`: a parcel label (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.
- `script.js`: one `// TODO Task N` marker per task.

## Tasks

### Task 1 — The parcel record

Create one variable per field. Use `const`, except `deliveredAt`, which gets a value later (`let`).

| Name | Value | Meaning |
|---|---|---|
| `trackingCode` | `'MA-2048-TX'` | the code on the label |
| `weightKg` | `2.5` | weight in kg |
| `pieces` | `3` | number of boxes |
| `isFragile` | `true` | handle with care? |
| `deliveredAt` | *no value* | not delivered yet |
| `giftMessage` | `null` | the customer chose "no message" |
| `serialNumber` | `9007199254740993n` | the scanner's serial (BigInt) |
| `parcelId` | `Symbol('parcel')` | a unique id |

### Task 2 — The type report

Print one line per field. The type comes from `typeof`, never typed by hand:

```
trackingCode → string
weightKg → number
pieces → number
isFragile → boolean
deliveredAt → undefined
giftMessage → object
serialNumber → bigint
parcelId → symbol
```

Then write **one** multi-line comment (`/* … */`) that answers:
1. Why is `giftMessage` an `object`? Is that true?
2. Why do `2.5` and `3` have the same type?
3. `deliveredAt` and `giftMessage` are both "empty". What is the difference?

### Task 3 — One variable, three types

The status of a parcel starts as a code, then becomes a text, then is reset. Create `let status = 1;` and log it with its type. Then give it the value `'in transit'`, log. Then `null`, log:

```
status: 1 (number)
status: in transit (string)
status: null (object)
```

Answer in a comment: which one has a type, the **variable** `status` or its **value**?

### Task 4 — Two kinds of empty

1. Log `deliveredAt`, then give it the value `'2026-09-28'` and log it again:

```
deliveredAt: undefined (undefined)
deliveredAt: 2026-09-28 (string)
```

2. You want to know if the customer chose "no message". Log these two checks:

```
typeof check: false
=== null check: true
```

- the first line compares `typeof giftMessage` with `'null'`
- the second line compares `giftMessage` with `null`

Write in a comment which check is right, and why the other one can never be `true`.

### Task 5 — Too big for a Number

1. Create `const serialAsNumber = 9007199254740993;` (the same digits, **no** `n`). Log both:

```
As Number: 9007199254740992
As BigInt: 9007199254740993
```

Write in a comment why the last digit changed.

2. Try to print the symbol inside a template literal: `` `Parcel id: ${parcelId}` ``. The console shows a red error. Write the **type** and **message** in a comment, then comment out that line.

## Rules

- Every type name you print comes from `typeof`. Never type `'string'`, `'number'`… by hand.
- `const` by default. `let` only for `deliveredAt` and `status`.
- Use `//` for short comments and **one** `/* … */` block in Task 2.
- Use template literals for every printed line.

## Expected result

```
trackingCode → string
weightKg → number
pieces → number
isFragile → boolean
deliveredAt → undefined
giftMessage → object
serialNumber → bigint
parcelId → symbol
status: 1 (number)
status: in transit (string)
status: null (object)
deliveredAt: undefined (undefined)
deliveredAt: 2026-09-28 (string)
typeof check: false
=== null check: true
As Number: 9007199254740992
As BigInt: 9007199254740993
```

No red error at the end (the symbol line is commented out).

## Done when

- [ ] Task 1: 8 fields, with `let` only for `deliveredAt`
- [ ] Task 2: 8 report lines with `typeof`, and the `/* */` block answers the 3 questions
- [ ] Task 3: 3 status lines, and the "variable or value" answer
- [ ] Task 4: the 2 `deliveredAt` lines, the 2 checks, and the "which check is right" comment
- [ ] Task 5: the Number/BigInt lines, the "why" comment, and the symbol error written down
- [ ] Rules: no type name typed by hand

## Bonus (optional)

Log `typeof typeof weightKg`. Predict the result first, in a comment. Then explain it: what type does `typeof` itself return?

## Hints

<details><summary>Task 2</summary>

`` `trackingCode → ${typeof trackingCode}` ``: `typeof` is an operator, and `typeof x` is an expression, so it can go inside `${}`.
For question 1, read the last line of the code block in [§5](../../../md/JS_S02.md#5-data-types).

</details>

<details><summary>Task 3</summary>

Read the **Dynamic typing** line in [§5](../../../md/JS_S02.md#5-data-types).

</details>

<details><summary>Task 4</summary>

What does `typeof null` give? Can it ever be the string `'null'`?

</details>

<details><summary>Task 5</summary>

`Number` keeps only about 16 digits exactly. The biggest safe integer is `2 ** 53 - 1` ([S12 §5](../../../md/JS_S12.md#5-bigint)).
A symbol can't be turned into text automatically: it's made to be unique, not to be shown.

</details>
