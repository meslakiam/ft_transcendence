# 02.05 TS — A Type for Every Value: Parcel tracker record, typed

> **TS part of:** [02.05 — Data Types](../exercise.md) (the same parcel)
> **Main topic:** types for the JavaScript values: optional vs `null`, union types, narrowing with `typeof` — [TS_S02.md §5](../../../../../ts/md/TS_S02.md#5-flexible-types-any--union-types), [§11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing), [§14](../../../../../ts/md/TS_S02.md#14-optional-parameters--properties)
> **Also uses:** object type aliases (TS_S02 §9), literal types (TS_S02 §8), `typeof` type guards (TS_S04 §6), name clashes in scripts (TS_S05 §7), object spread (TS_S05 §5), `target` (TS_S03 §3), BigInt (JS S12 §5)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part, one variable could hold any type, and some mistakes only showed up as red errors in the console (`typeof null`, a symbol in a string). Here the parcel record gets real types: TypeScript knows which fields can be empty, and **how** (missing or `null`). It finds the 2 runtime traps of the JS part before the code runs, and a status can't change type anymore. You train how to describe values with types, and how to narrow a union before you use it.

## Revise first (10 min)

- [TS_S02 §5 Union types](../../../../../ts/md/TS_S02.md#union-types) and [§8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [TS_S02 §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing): `null` and `undefined` are different types.
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties).
- [TS_S04 §6 The type guard](../../../../../ts/md/TS_S04.md#the-type-guard): `typeof` narrows a union.
- [JS S02 §5 Data Types](../../../../md/JS_S02.md#5-data-types): the 7 types, `typeof null`.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`, `target` `es2022`).
- `src/app.ts`: `serialNumber` (a BigInt) and `parcelId` (a symbol) are given, then one `// TODO Task N` marker per task.
- `index.html`: the parcel label of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_05-data-types/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The `Parcel` type

1. Hover over `serialNumber` and `parcelId`. Write the 2 types TypeScript shows. Are they the same words `typeof` gives?
2. Create the type alias `Parcel`:

| Property | Type |
|---|---|
| `trackingCode` | a string |
| `weightKg` | a number |
| `pieces` | a number |
| `isFragile` | a boolean |
| `deliveredAt` | a string, **optional**: a parcel that isn't delivered yet has no `deliveredAt` at all |
| `giftMessage` | a string **or** `null`: `null` means the customer chose "no message" |

3. Create `const parcel: Parcel` with the values of the JS part: `'MA-2048-TX'`, `2.5`, `3`, `true`, no `deliveredAt`, and `null` for the gift message.
4. Answer in a comment: `deliveredAt` and `giftMessage` are both "empty". What is the difference in the **type**?

### Task 2 — Print the label: narrow before you use

Write `formatField(value)`. Its parameter is a union: string, number, boolean, `null` or `undefined`. It returns a string:

| The value is | It returns |
|---|---|
| `null` or `undefined` | `'—'` |
| a boolean | `'Yes'` or `'No'` |
| a string or a number | the value as text |

`formatField(null)` → `'—'` · `formatField(true)` → `'Yes'` · `formatField(2.5)` → `'2.5'`

Print the label, every value through `formatField`:

```
Tracking: MA-2048-TX
Weight (kg): 2.5
Pieces: 3
Fragile: Yes
Delivered: —
Gift message: —
```

### Task 3 — Two runtime traps, caught at compile time

1. Write this check, like in the JS part:

```ts
console.log(`typeof check: ${typeof parcel.giftMessage === 'null'}`);
```

   Run `tsc` and write the error. Then replace the line with the right check, which prints `No gift message: true`.

2. Write this line:

```ts
console.log(`Parcel id: ${parcelId}`);
```

   Run `tsc` and write the error. Then fix it the way the message tells you. It prints `Parcel id: Symbol(parcel)`.
3. Answer: which error did each line give in the JS part, and when?
4. Also log `Serial: 9007199254740993` from `serialNumber` (a BigInt is fine inside a template literal).

### Task 4 — A status that keeps its type

1. Write `let status = 'created';`. Run `tsc` and write the error. Why does `status` already exist? Use the name `parcelStatus` from now on.
2. Write `let parcelStatus = 1;`, then on the next line `parcelStatus = 'in transit';` (dynamic typing, like Task 3 of the JS part). Write the error, then delete both lines.
3. Do it the TypeScript way: create the type alias `ParcelStatus`, which is only `'created'`, `'in transit'` or `'delivered'`. Declare `parcelStatus` as a `ParcelStatus` **or** `null`, starting at `null`.
4. Log it, then give it the 3 values one after the other, and log after each one:

```
status: null (object)
status: created (string)
status: in transit (string)
status: delivered (string)
```

5. Give it `'in-transit'` (with a dash) on purpose, write the error, then delete the line.

### Task 5 — Delivered, without changing the record

Write `markDelivered(p: Parcel, date: string): Parcel`. It returns a **new** parcel object: a copy of `p` with `deliveredAt` set. It doesn't change `p`.

```ts
const deliveredParcel = markDelivered(parcel, '2026-09-28');
```

Log:

```
Delivered: 2026-09-28
Original record: —
```

Both values go through `formatField`.

## Rules

- No `any`, no `as`, no `!`.
- `null` and `undefined` appear in a type only where the value can really be empty.
- Every type name you print comes from `typeof`. Never type `'string'`, `'object'`… by hand.
- No `==`.
- `markDelivered` doesn't change its parameter.

## Expected result

`tsc` prints nothing. **Console:**

```
Tracking: MA-2048-TX
Weight (kg): 2.5
Pieces: 3
Fragile: Yes
Delivered: —
Gift message: —
No gift message: true
Parcel id: Symbol(parcel)
Serial: 9007199254740993
status: null (object)
status: created (string)
status: in transit (string)
status: delivered (string)
Delivered: 2026-09-28
Original record: —
```

## Done when

- [ ] Task 1: the 2 hover types, `Parcel`, `parcel`, and the "difference" answer
- [ ] Task 2: `formatField` with a union parameter, and the 6 label lines
- [ ] Task 3: both errors written down and fixed, the JS comparison, the serial line
- [ ] Task 4: the 3 errors written down, `ParcelStatus`, and the 4 status lines
- [ ] Task 5: `markDelivered` returns a new object, and the 2 lines
- [ ] Rules: no `any`, `as` or `!`, no type names typed by hand

## Bonus (optional)

In `tsconfig.json`, set `"target": "es2016"` and run `tsc`. Write the error. BigInt came with ES2020 ([JS S12 §5](../../../../md/JS_S12.md#5-bigint)). TypeScript can rewrite `??` for an old target ([TS_S03 §3](../../../../../ts/md/TS_S03.md#target-which-javascript-version-is-produced)): why can't it do the same for `9007199254740993n`? Set the target back to `es2022`.

## Hints

<details><summary>Task 1</summary>

An optional property has a `?` after its name ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-properties)). "A string or `null`" is a union type ([TS_S02 §11](../../../../../ts/md/TS_S02.md#the-null-and-undefined-types)).

</details>

<details><summary>Task 2</summary>

Check `null` and `undefined` first, with `===`. After that `if` (with a `return`), TypeScript knows the value is a string, a number or a boolean. Then `typeof value === 'boolean'` narrows again ([TS_S04 §6](../../../../../ts/md/TS_S04.md#the-type-guard)). A ternary gives `'Yes'` or `'No'`.

</details>

<details><summary>Task 3</summary>

`typeof` always gives one of 8 strings. Is `'null'` one of them? The error lists them. For the symbol, the message even names the function to use.

</details>

<details><summary>Task 4</summary>

Like `name` in [TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes): the DOM types declare a global `status` (the browser's `window.status`). The type: `let parcelStatus: ParcelStatus | null = null;`.

</details>

<details><summary>Task 5</summary>

`{ ...p, deliveredAt: date }`: spread copies all the properties, then `deliveredAt` is added ([TS_S05 §5](../../../../../ts/md/TS_S05.md#spreading-an-object)).

</details>
