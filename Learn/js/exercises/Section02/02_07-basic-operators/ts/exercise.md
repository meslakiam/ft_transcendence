# 02.07 TS — Operators & Types: Rabat → Marrakech trip planner, typed

> **TS part of:** [02.07 — Basic Operators](../exercise.md) (the same road trip)
> **Main topic:** which operators TypeScript allows between which types, and typed calculations — [TS_S01.md §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo), [TS_S02.md §4](../../../../../ts/md/TS_S02.md#4-types-for-function-parameters), [§10](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types)
> **Also uses:** object type aliases (TS_S02 §9), tuples (TS_S02 §6), array destructuring (TS_S05 §7), arrow functions (TS_S05 §3), `forEach` (JS S11 §3), `%` (JS S12 §3)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The trip planner again, in TypeScript. First you find out which mixes of strings and numbers the compiler refuses (`-`, `*`, `/`, `>`), and which ones it **can't** see (`+` joins strings, so `32030` is still possible). Then you write the planner as typed functions: a wrong return value, a wrong `+=` or a forgotten `()` becomes a compile error. You train reading operator errors, and typing calculations.

## Revise first (10 min)

- [TS_S01 §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo): `'15' + 2.85` → `'152.85'`.
- [TS_S02 §4 Parameters](../../../../../ts/md/TS_S02.md#4-types-for-function-parameters) and [§10 Return types](../../../../../ts/md/TS_S02.md#return-value-types).
- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples) (for the bonus).
- [JS S02 §7 Basic Operators](../../../../md/JS_S02.md#7-basic-operators): `+` on strings.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `distanceText` (a string from a form), the `trip` object (no type yet), `trainTicket`, and one `// TODO Task N` marker per task. Task 1 has a list to fill.
- `index.html`: the trip card of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_07-basic-operators/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Which mixes does TypeScript refuse?

The list in `src/app.ts` has 8 expressions. `distanceText` is the string `'320'`, `trip.distanceKm` is the number `320`.

1. **Before** you run anything, write ✅ (compiles) or ❌ (error) after each one.
2. Put all 8 in one `console.log(…)`, separated by commas, and run `tsc`. Write the error code next to each ❌.
3. Write the rule in the comment: which mixes does TypeScript refuse? Which ones compile even though the result is wrong (`32030`, a comparison of texts)?
4. Delete the `console.log`.

### Task 2 — The trip, typed

1. Create the type alias `Trip` for the `trip` object, and give `trip` that type.
2. Write 3 functions, each with typed parameters and a return type:

| Function | Returns |
|---|---|
| `fuelFor(km: number, t: Trip)` | the liters to drive `km`: km × consumption ÷ 100 |
| `tripCost(t: Trip)` | the fuel for the whole distance × the fuel price, plus the toll |
| `costPerPerson(t: Trip)` | the trip cost ÷ the travelers |

3. Log (template literals):

```
Rabat → Marrakech: 320 km
Fuel needed: 16 L
Total with tolls: 314 DH
Per person: 78.5 DH
```

4. Make `tripCost` return `` `${…} DH` `` (a string) on purpose. Write the error, then undo.

### Task 3 — Leg by leg

1. Create `let kmDriven = 0;`, `let fuelInTank = 45;` and `const legs = [120, 200];`.
2. With `forEach` on `legs`: add the leg to `kmDriven` with `+=`, remove its fuel from `fuelInTank` with `-=` (use `fuelFor`), and log:

```
After leg 1: 120 km driven · 39 L in the tank
After leg 2: 320 km driven · 29 L in the tank
```

3. Add `kmDriven += '120';` after the loop on purpose. Write the error: why is it about the **assignment**, and not about the `+`? Then delete it.

### Task 4 — Compare

1. Write `canDriveBack(fuelLeft: number, t: Trip): boolean`: is the fuel left **at least** the fuel for one trip?
2. Write `isCheaperThanTrain(t: Trip, ticket: number): boolean`: is the cost per person **less than** the ticket?
3. Log:

```
Can drive back without refueling: true
Cheaper than the train: false
```

4. In `canDriveBack`, compare with `fuelFor` **without** calling it (no `()`, no arguments) on purpose. Write the error, then undo.

## Rules

- No `any`.
- Every function has typed parameters and a return type.
- Never type a result (`16`, `314`, `78.5`, `39`…). Compute it.
- Task 3: only `+=` and `-=` to change the 2 variables.
- The 2 booleans come from comparisons, never typed.

## Expected result

`tsc` prints nothing. **Console:**

```
Rabat → Marrakech: 320 km
Fuel needed: 16 L
Total with tolls: 314 DH
Per person: 78.5 DH
After leg 1: 120 km driven · 39 L in the tank
After leg 2: 320 km driven · 29 L in the tank
Can drive back without refueling: true
Cheaper than the train: false
```

## Done when

- [ ] Task 1: 8 predictions written first, the error codes, and the rule
- [ ] Task 2: `Trip`, 3 typed functions, the 4 lines, and the string-return error
- [ ] Task 3: the 2 leg lines, and the `+= '120'` error explained
- [ ] Task 4: 2 boolean functions, the 2 lines, and the missing-`()` error
- [ ] Rules: no `any`, no typed results

## Bonus (optional)

Write `fullTrips(tankLiters: number, t: Trip): [number, number]`. It returns a **tuple**: how many full trips one tank allows, and the liters left after them (`%`, [JS S12 §3](../../../../md/JS_S12.md#3-remainder-operator-)). Destructure the result into 2 constants and log `2 full trips, 13 L left`. What does TypeScript say if you return 3 values?

## Hints

<details><summary>Task 1</summary>

`-`, `*`, `/` need numbers on both sides (`TS2362` left, `TS2363` right). `>` needs 2 numbers or 2 strings (`TS2365`). `+` with a string on one side is allowed: it **joins**, and the result is a string. TypeScript checks types, not what you meant.

</details>

<details><summary>Task 2</summary>

The return type goes after the `)`: `function fuelFor(km: number, t: Trip): number { … }` ([TS_S02 §10](../../../../../ts/md/TS_S02.md#return-value-types)). `tripCost` can call `fuelFor(t.distanceKm, t)`.

</details>

<details><summary>Task 3</summary>

`forEach((km, i) => { … })`: TypeScript infers `km: number` and `i: number` from `legs` ([TS_S05 §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks)). `kmDriven += '120'` is `kmDriven = kmDriven + '120'`: the `+` is allowed, but what type is its result, and what type is `kmDriven`?

</details>

<details><summary>Task 4</summary>

Without `()`, `fuelFor` is the **function itself**, a value of a function type ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types)). The error shows that type.

</details>
