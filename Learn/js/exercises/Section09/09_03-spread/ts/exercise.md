# 09.03 TS — Spread with Types: Carts, prices & settings, typed

> **TS part of:** [09.03 — Spread Operator](../exercise.md) (the same carts, prices and settings; do the JS part first)
> **Main topic:** spread keeps the types: a spread copy of a `Readonly<…>` original is a normal array or object you can change, a spread **argument** needs a tuple, `Math.max(prices)` doesn't compile, and merging `Settings` with a `Partial<Settings>` is checked, but the **order** of the spreads isn't — [TS_S05.md §5](../../../../../ts/md/TS_S05.md#5-the-spread-operator), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)
> **Also uses:** tuples (TS_S02 §6), literal types & aliases (TS_S02 §8–9), arrow functions with types (TS_S05 §3), misspelled properties (TS_S04 §7)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the same carts, labels and settings with `...`, and let the types protect the originals: `Readonly` carts and default settings that the compiler refuses to change, and copies that you **can** change. Two bugs of the JS part never compile here: `Math.max(prices)` and a typo in a settings key. One bug still compiles: the merge in the wrong order. You train reading what spread gives you, in types.

## Revise first (10 min)

- [TS_S05 §5 The Spread Operator](../../../../../ts/md/TS_S05.md#5-the-spread-operator): arrays and objects, the shallow copy.
- [TS_S10 §15 `Readonly<T>` and `Partial<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [JS S09 §3 Spread Operator](../../../../md/JS_S09.md#3-spread-operator-).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the carts, `prices`, `defaultSettings` and `userSettings` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the shop page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_03-spread/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Protected originals, new arrays

1. Give the 2 carts the type `Readonly<string[]>`, and `prices` the type `Readonly<number[]>`. Write `cartToday.push('Tea');` once: write the error. The Rules of the JS part ("never `push` into the originals") are now checked by the compiler.
2. Build `withTea`, `both` and `waterFirst` with spread, like the JS part. Hover over `withTea`: is it readonly?

```
With tea: Milk, Bread, Tea · today still: Milk, Bread
Both carts: Eggs, Milk, Honey, Milk, Bread
Water first: Water, Milk, Bread
```

### Task 2 — A copy

1. Write `const sameCart = cartToday;` and `sameCart.push('Olives');` once: write the error. Why does `sameCart` have the readonly type too?
2. Make the real copy with spread, and `push` `'Olives'` into it. Hover over `cartCopy`:

```
Copy: Milk, Bread, Olives · original: Milk, Bread · same array: false
```

### Task 3 — Function arguments

1. Like the JS part, log the most expensive and the cheapest price with spread:

```
Most expensive: 45 DH · cheapest: 3 DH
```

2. Write `Math.max(prices)` (no spread) once: write the error. What did the JS part log for this line?
3. Write the arrow `printLabel` with typed parameters `(name, price, qty)` and the return type `string`. Create `const honeyLine = ['Honey', 45, 2];` and call `printLabel(...honeyLine)`: write the error. Hover over `honeyLine`, and fix it with a tuple type:

```
2 × Honey @ 45 DH = 90 DH
```

4. Swap the price and the quantity in `honeyLine` once: does it compile? What does it print? Put it back.

### Task 4 — Strings

Spread `'TEA-42'` into `letters` and hover over it:

```
Letters: T E A - 4 2 (6)
```

Then write `` `${...letters}` `` once: write the first error. Is it a type error or a syntax error? Remove it.

### Task 5 — Merge typed settings

1. Create `type Theme = 'light' | 'dark';`, `type Language = 'en' | 'fr' | 'ar';` and `type Settings` (`theme`, `fontSize`, `language`, `notifications`).
2. Give `defaultSettings` the type `Readonly<Settings>`, and `userSettings` the type `Partial<Settings>`: the user only sets what they want to change.
3. Break it on purpose, one at a time. Write each error, then undo:
   - write `fontsize: 18` (lower-case `s`) in `userSettings`. What would the JS part's merge have printed for the font?
   - `defaultSettings.theme = 'dark';`
4. Build `const settings: Settings` by merging, so the **user** wins, then `const wrong: Settings` with the spreads in the other order:

```
Settings: theme dark · font 18 · language en · notifications true
Wrong order: theme light · font 16 · language en · notifications true
```

Did `tsc` say anything about `wrong`? Write why not, and the rule: which spread wins?

### Task 6 — Add a property without changing the original

Build `const arabic: Settings` in one object literal, with `language: 'ar'`:

```
Arabic: ar · settings still: en
```

Write `language: 'arabic'` once: write the error.

## Rules

- No `any`, no `as`.
- The carts, `prices` and `defaultSettings` are `Readonly`: every result is a **new** array or object built with `...`.
- Task 3: spread, no `prices[0]`… and no loop.

## Expected result

`tsc` prints nothing. **Console:**

```
With tea: Milk, Bread, Tea · today still: Milk, Bread
Both carts: Eggs, Milk, Honey, Milk, Bread
Water first: Water, Milk, Bread
Copy: Milk, Bread, Olives · original: Milk, Bread · same array: false
Most expensive: 45 DH · cheapest: 3 DH
2 × Honey @ 45 DH = 90 DH
Letters: T E A - 4 2 (6)
Settings: theme dark · font 18 · language en · notifications true
Wrong order: theme light · font 16 · language en · notifications true
Arabic: ar · settings still: en
```

The JS part's `Without spread: NaN` line is gone: that line doesn't compile anymore.

## Done when

- [ ] Task 1: `Readonly` originals, the `push` error, 3 new arrays
- [ ] Task 2: the `sameCart` error, a real copy you can change
- [ ] Task 3: `Math.max` with spread, the `prices` error, the tuple for `honeyLine`, the swapped values
- [ ] Task 4: letters, and the template literal error
- [ ] Task 5: the 3 types, the 2 errors, the merge, and why the wrong order compiles
- [ ] Task 6: the copy with `'ar'`, and the `'arabic'` error
- [ ] Rules: no `any`, no `as`, `tsc` gives 0 errors

## Bonus (optional)

Set `userSettings` to `{ theme: 'dark', fontSize: undefined }`. It compiles: what does the `Settings:` line print now, and what type does `settings.fontSize` have? Turn on `"exactOptionalPropertyTypes": true` in `tsconfig.json` and run `tsc`: write the error ([TS_S07 §2](../../../../../ts/md/TS_S07.md#2-intersection-types), the note). Undo both changes.

## Hints

<details><summary>Task 2</summary>

`const sameCart = cartToday;` copies the **reference**, and the type of `cartToday` with it. A spread builds a new array, and TypeScript gives the new array a normal `string[]` type.

</details>

<details><summary>Task 3</summary>

`Math.max` wants separate numbers, and TypeScript knows it. From `['Honey', 45, 2]`, TypeScript infers `(string | number)[]`: it doesn't know the length or which type is where, so it can't match the values to the 3 parameters. A tuple `[string, number, number]` tells it exactly ([TS_S02 §6](../../../../../ts/md/TS_S02.md#tuples)). The price and the quantity are both `number`s: swapping them is still a valid tuple.

</details>

<details><summary>Task 5</summary>

`fontsize` is not a key of `Partial<Settings>`: that's the same check as a misspelled property in [TS_S04 §7](../../../../../ts/md/TS_S04.md#7-compiling--running-the-calculator). For the order: both merges give an object with all 4 keys of the right types. Which value wins is a runtime question, not a type question.

</details>
