# 03.13 TS — A Type for `this`: Car rental contract, typed

> **TS part of:** [03.13 — Object Methods & `this`](../exercise.md) (the same contract, the same cache bug; do the JS part first)
> **Main topic:** an object type with **methods** (function types for methods), and how TypeScript types `this` inside them: a property that isn't in the type, a misspelled method, and an arrow function's `this` are all compile errors — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types-for-methods), [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on)
> **Also uses:** optional properties (TS_S02 §14), narrowing with `=== undefined` (TS_S02 §11), arrow functions and `this` (TS_S02 §10), typed DOM elements (TS_S15 §5), `change` event and `checked` (JS S07 §3)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You build the rental contract of the JS part again. First you find out that TypeScript doesn't let a method create a new property on the fly: the object needs a **type** that lists its data, its optional cached `total` and its methods. Then the typed `this` catches a misspelled method call and the arrow function bug before the page runs. The stale cache comes back too, and TypeScript can't see it: you fix it with methods, like the JS part. You train describing an object with behavior as one type.

## Revise first (10 min)

- [TS_S02 §10 Function types for methods](../../../../../ts/md/TS_S02.md#function-types-for-methods): a method in an object type, method syntax vs arrow function.
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `noImplicitThis`.
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties).
- [JS S03 §13 Object Methods & this](../../../../md/JS_S03.md#13-object-methods--this): the cache check.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `rental` object with its 6 data properties (no type yet). You add the methods **inside** this object literal. One `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the contract card of the JS part (`../style.css`): `.c-customer`, `.c-car`, `.c-days`, `.c-total` (`<dd>`), `.c-summary` (`<p>`), a `.btn-extend` button and an `#insurance` checkbox. It loads `dist/app.js`.

**The price** (the same as the JS part): total = days × (price per day + insurance per day). The insurance per day counts only if `hasInsurance` is `true`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_13-object-methods-this/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A method that stores its result

1. Add `calcTotal: function () { … }` to `rental`, exactly like the JS part: it computes the total from `this`, stores it in `this.total`, and returns it. Run `tsc` and write the errors. Why does TypeScript refuse `this.total`, when JavaScript just creates the property?
2. Above `rental`, write `type Rental`: the 6 data properties, an **optional** `total` (a number), and `calcTotal` as a method that takes nothing and returns a number. Give `rental` the type `Rental`. Run `tsc`: 0 errors.
3. Hover over `this` inside `calcTotal` and write its type.
4. Log the 4 lines of the JS part: `rental.total` before any call, `rental.calcTotal()`, `rental.total` after it, and the method called with **brackets**:

```
undefined
1600
1600
1600
```

### Task 2 — A method that calls another method

Add `getSummary` to `Rental` (no parameters, returns a string) and to `rental`, with the **shorthand** syntax `getSummary() { … }`. It calls `this.calcTotal()` and uses a ternary for `with` / `without`:

```
Imane rents a Dacia Duster for 4 days: 1600 DH, with insurance.
```

Misspell the call once as `this.calcTotl()`: write the error, then undo.

### Task 3 — An arrow function as a method

Add `getLabel` to `Rental` (returns a string), and to `rental` as an **arrow** function: `getLabel: () => …`, which returns `` `${this.customer} · ${this.car}` ``. Run `tsc` and write the errors (the first one is enough, it appears twice). In the JS part, what did `rental.getLabel()` log? Rewrite it with the shorthand syntax:

```
Imane · Dacia Duster
```

### Task 4 — The stale cache

1. Change `calcTotal` to the cache version: it computes `this.total` only if it's still `undefined`, then returns it. Hover over `this.total` in the `return` line: why is it a `number` there, and not `number | undefined`?
2. Add `rental.days = 6;` and log `getSummary()`:

```
Imane rents a Dacia Duster for 6 days: 1600 DH, with insurance.
```

What did `tsc` say? Write why TypeScript can't see this bug.

3. Fix it like the JS part: add `extend(extraDays)` (adds the days **and** clears the stored total) and `setInsurance(value)` (sets `hasInsurance` and clears the total) to `Rental` and to `rental`, with typed parameters. Delete the `rental.days = 6;` line and its log, then call `rental.extend(4)` and log `getSummary()`:

```
Imane rents a Dacia Duster for 8 days: 3200 DH, with insurance.
```

### Task 5 — The live contract

1. Select the elements with `querySelector<…>` and `!`: the 4 `<dd>` are `HTMLElement`s, the summary a `HTMLParagraphElement`, the button a `HTMLButtonElement`, the checkbox a `HTMLInputElement`.
2. Write `render(): void`: it fills the card from `rental` (the total and the summary come from the methods) and sets the checkbox's `checked` to `rental.hasInsurance`. Call it once at the end of the file.
3. `.btn-extend`: `rental.extend(1)`, then `render()`. `#insurance` (`change` event): `rental.setInsurance(…)` with the checkbox's `checked`, then `render()`.

| Action | Days | Total | Summary ends with |
|---|---|---|---|
| Page load | 8 | 3200 DH | `with insurance.` |
| Click **+1 day** | 9 | 3600 DH | `with insurance.` |
| Untick **Insurance** | 9 | 3150 DH | `without insurance.` |

## Rules

- All methods are written **inside** the object literal, and every method is listed in `Rental`.
- Methods read their data from `this`. Never write `rental.` inside a method.
- No `any`. Every parameter has a type.
- After Task 4, the data only changes through `extend` and `setInsurance`.
- `getSummary` gets the total from `this.calcTotal()`, never from `this.total` directly.

## Expected result

`tsc` prints nothing. **Console:**

```
undefined
1600
1600
1600
Imane rents a Dacia Duster for 4 days: 1600 DH, with insurance.
Imane · Dacia Duster
Imane rents a Dacia Duster for 8 days: 3200 DH, with insurance.
```

**Page:** the 3 rows of the Task 5 table.

## Done when

- [ ] Task 1: the `this.total` errors explained, `Rental` with an optional `total` and a method type, the type of `this`, and the 4 lines
- [ ] Task 2: `getSummary` with the shorthand syntax, and the `calcTotl` error
- [ ] Task 3: the arrow `this` error, compared with the JS output, and fixed
- [ ] Task 4: why `this.total` is a `number` after the check, the stale cache TypeScript can't see, `extend` and `setInsurance`
- [ ] Task 5: the contract updates with the button and the checkbox
- [ ] Rules: every method in `Rental`, no `rental.` inside methods, `tsc` gives 0 errors

## Bonus (optional)

TypeScript let `rental.days = 6` through, because every property of the object type is public. A **class** can do better: rewrite the contract as `class Rental` with the constructor shortcut ([TS_S06 §3–4](../../../../../ts/md/TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)), `days`, `hasInsurance` and `total` as **`private`**, and the same methods. Then try `rental.days = 6;` again: what does `tsc` say now? (Classes are the topic of JS Section 14.)

## Hints

<details><summary>Task 1</summary>

An object literal gets its type when it's created: only the keys you wrote. `this.total = …` adds a key that isn't in that type, so it's an error, like `data.id = 5` on `{}` ([TS_S07 §8](../../../../../ts/md/TS_S07.md#8-index-types)). In the type, `calcTotal: () => number;` is a property that holds a function ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types-for-methods)). Inside a method of a `Rental`, `this` is a `Rental`.

</details>

<details><summary>Task 3</summary>

An arrow function has no own `this`: it takes the one around it. Here, around `rental` is the top level of the file, where `this` is the global object. With `strict` (`noImplicitThis`), TypeScript refuses it ([TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on)). In JavaScript, it gave `undefined · undefined`, with no error.

</details>

<details><summary>Task 4</summary>

After `if (this.total === undefined) { this.total = …; }`, TypeScript knows that `this.total` was set ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)). `days = 6` is a valid number: the type is right, only the **meaning** is wrong (the stored total belongs to the old days). Types can't check that.

</details>

<details><summary>Task 5</summary>

`document.querySelector<HTMLElement>('.c-days')!`. The checkbox's `checked` is a `boolean`, just what `setInsurance` takes.

</details>
