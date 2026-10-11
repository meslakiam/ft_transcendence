# 09.12 TS — The Types of `Object.keys`, `values` and `entries`: Monthly budget, typed

> **TS part of:** [09.12 — Looping Objects](../exercise.md) (the same budget and accounts; do the JS part first)
> **Main topic:** looping over an object directly is a compile error; `Object.values` keeps the value type, but `Object.keys` and `Object.entries` always give `string` keys, whatever the object's type; `keyof typeof budget` gives the real key names as a type — [TS_S10.md §5](../../../../../ts/md/TS_S10.md#5-extracting-keys-with-keyof), [TS_S07.md §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type)
> **Also uses:** `typeof` in a type (TS_S10 §2), literal types (TS_S02 §8), tuples (TS_S02 §6), `as` (TS_S02 §12), destructuring (TS_S05 §7)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You loop over the family budget again and hover over each array you make from the object. The values keep their type (`number`), but the keys come back as plain strings: TypeScript doesn't promise that an object has **only** the keys of its type. You derive the real category names with `keyof typeof`, see where they help (a typo in a category) and where you have to tell TypeScript more (the keys of `Object.keys`). Then the accounts get a type, and next year's budget a `Record`. You train knowing which loops keep types and which ones lose them.

## Revise first (10 min)

- [TS_S10 §2 `typeof`](../../../../../ts/md/TS_S10.md#2-using-typeof) and [§5 `keyof`](../../../../../ts/md/TS_S10.md#5-extracting-keys-with-keyof) (`keyof typeof`).
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type).
- [TS_S02 §12 `as`](../../../../../ts/md/TS_S02.md#12-type-casting-with-as).
- [JS S09 §12 Looping Objects](../../../../md/JS_S09.md#12-looping-objects-keys-values-entries).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `budget` and `accounts` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the budget page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_12-looping-objects/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Objects are not iterable

Write `for (const x of budget) console.log(x);` once. Run `tsc`: write the error. In the JS part, when did you find this mistake? Remove the loop.

### Task 2 — `Object.keys`, and `keyof typeof`

1. Hover over `Object.keys(budget)`: write its type.
2. Create `type Category = keyof typeof budget;` and hover over it.
3. Write `amountOf(category: Category): number`, which returns `budget[category]`. Call `amountOf('fod')` once: write the error. Then log:

```
Food alone: 1800 DH
```

4. Loop over `Object.keys(budget)` and call `amountOf(key)` once: write the error. Here you know more than TypeScript (the keys come from `budget` itself): store the keys with `as Category[]` and log them:

```
5 categories: rent, food, transport, internet, gym
```

### Task 3 — `Object.values`

Hover over `Object.values(budget)`: did the values keep their type? Total them with `for-of`, and find the biggest with `Math.max` and spread:

```
Total: 6300 DH · biggest: 3500 DH
```

### Task 4 — `Object.entries`

Loop over the entries with `[category, amount]` in the loop head, like the JS part. Hover over both: which one kept its type?

```
rent: 3500 DH (55.6%)
food: 1800 DH (28.6%)
transport: 450 DH (7.1%)
internet: 300 DH (4.8%)
gym: 250 DH (4.0%)
```

### Task 5 — Entries with nested destructuring

1. Hover over `currency` in a loop with `[name, { balance, currency }]` in the loop head.
2. Create `type Currency = 'DH' | 'EUR';` and `type Account`, and give `accounts` the type `Record<string, Account>`. Hover over `currency` again:

```
cash: 800 DH
bank: 12400 DH
savings: 3000 EUR
```

### Task 6 — Build a new object in a loop

1. Like the JS part: `const raised = {};` and `raised[category] = …` in a loop over the entries. Run `tsc`: write the error. Give `raised` a `Record` type.
2. Log it on one line (`push` the parts into a typed array, then `join`), its total, and check the original:

```
Next year: rent 3500 · food 1980 · transport 495 · internet 300 · gym 250
Next year total: 6525 DH
food still: 1800
```

## Rules

- No `any`, and only one `as` (on the keys in Task 2).
- Every loop is a `for-of` over `Object.keys`, `Object.values` or `Object.entries`.
- No `budget.rent`-style reads (except `budget.food` in the last check). `budget` is never changed.

## Expected result

`tsc` prints nothing. **Console:**

```
Food alone: 1800 DH
5 categories: rent, food, transport, internet, gym
Total: 6300 DH · biggest: 3500 DH
rent: 3500 DH (55.6%)
food: 1800 DH (28.6%)
transport: 450 DH (7.1%)
internet: 300 DH (4.8%)
gym: 250 DH (4.0%)
cash: 800 DH
bank: 12400 DH
savings: 3000 EUR
Next year: rent 3500 · food 1980 · transport 495 · internet 300 · gym 250
Next year total: 6525 DH
food still: 1800
```

The JS part's `TypeError` line is gone: that loop doesn't compile.

## Done when

- [ ] Task 1: "not iterable" as a compile error
- [ ] Task 2: `Category` with `keyof typeof`, the `'fod'` error, the `string` keys and one `as`
- [ ] Task 3: `Object.values` keeps `number`
- [ ] Task 4: the types of the entry pairs
- [ ] Task 5: `Account` with a `Currency`
- [ ] Task 6: the `{}` error, a typed `raised`, the original unchanged
- [ ] Rules: no `any`, one `as`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, log the categories that take more than 10% of the budget, from the biggest to the smallest: `Big spenders: rent, food`. Sort the entries with `sort` and a typed compare function: what is the type of its 2 parameters?

## Hints

<details><summary>Task 2</summary>

An object of type `{ rent: number; … }` may still have **more** keys when the code runs (any object with at least these properties fits the type), so `Object.keys` can only promise `string[]`. `keyof typeof budget` reads the keys of the **type** of `budget`.

</details>

<details><summary>Task 4</summary>

`Object.entries` gives `[string, number][]`: a tuple per entry, the key always a `string`, the value with its own type.

</details>

<details><summary>Task 6</summary>

`{}` has no keys, so you can't add one with a `string` index. `Record<string, number>` allows any string key with a `number` value ([TS_S07 §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type)).

</details>
