# 02.06 TS — `const`, `let` & `readonly`: Marina parking lot, typed

> **TS part of:** [02.06 — let, const, var](../exercise.md) (the same parking lot)
> **Main topic:** the scope mistakes of the JS part become compile errors, and `readonly` / `as const` protect what `const` can't — [TS_S05.md §2](../../../../../ts/md/TS_S05.md#2-let--const), [TS_S06.md §5](../../../../../ts/md/TS_S06.md#5-readonly), [TS_S07.md §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const)
> **Also uses:** `alwaysStrict` (TS_S03 §6), classes: constructor shortcut, `private`, getters (TS_S06 §3, §4, §6), definite assignment (TS_S05 §2), `++` / `--` (JS S02 §7)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part you broke the rules of `let`, `const` and `var` on purpose, and the browser told you, sometimes, at runtime. Here you make the same 5 mistakes and TypeScript reports **all** of them before the code runs, even the 2 that JavaScript accepts silently. Then you meet the limit of `const` (it doesn't freeze an object), and you build the parking lot as a class where `readonly` and `private` decide who may change what. You train how TypeScript checks scope and changes.

## Revise first (10 min)

- [TS_S05 §2 `let` & `const`](../../../../../ts/md/TS_S05.md#2-let--const): `TS2588`, `TS2304`, `TS2454`, and the table.
- [TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): what `strict` turns on (`alwaysStrict`).
- [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const): the note "`const` alone isn't the same".
- [TS_S06 §4–6](../../../../../ts/md/TS_S06.md#4-public--private): `private`, `readonly`, getters.
- [JS S02 §6](../../../../md/JS_S02.md#6-let-const-var): the scope rules of the JS part.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `lotName`, `capacity` and `carsInside` are given, then one `// TODO Task N` marker per task, with a table to fill for Task 1.
- `index.html`: the parking sign of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_06-let-const-var/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Five mistakes, caught before running

Add each piece of code below **alone** at the end of the file, run `tsc`, fill its line in the Task 1 comment (TS code + message), then delete it. Also write what plain JavaScript did with it in the JS part: an error **before** running, an error **while** running, or no error at all.

| # | Code |
|---|---|
| 1 | `capacity = 60;` |
| 2 | `const closingHour;` |
| 3 | an `if (carsInside < capacity) { … }` block that declares `let freePlaces = capacity - carsInside;`, then `console.log(freePlaces);` **after** the block |
| 4 | the same as 3, with `var` instead of `let` |
| 5 | a function `openGate()` with one line: `gateStatus = 'open';` (no keyword) |

Then open `dist/app.js`: what is its first line, and which option in `tsconfig.json` adds it? In the JS part you wrote it yourself.

### Task 2 — `const` doesn't freeze an object

1. Create `const LOT = { name: lotName, capacity };` and hover over `LOT`. Write its type.
2. Add `LOT.capacity = 60;` and log `LOT.capacity`. Run `tsc` and reload: no error, and it prints `60`. Write why `const` allows it.
3. Delete those 2 lines. Add `as const` after the object, hover again, and write the new type. Add `LOT.capacity = 60;` again: write the error, then delete the line.

### Task 3 — The parking lot as a class

Write the class `ParkingLot`:

| Member | How |
|---|---|
| `name`, `capacity` | constructor shortcut, `public readonly` |
| `carsInside` | constructor shortcut, `private` (only the class may change it) |
| `lastPlate` | a `private` property in the class body, starting at `''` |
| `enter(plate: string): string` | if there is a free place: adds 1 car, stores the plate, returns `'<plate>: welcome'`. Else returns `'<plate>: lot full'`. Declare `let result: string;` **before** the `if`, assign it in both branches, `return result;` at the end |
| `leave(): void` | removes 1 car, but never goes below `0` |
| `get summary(): string` | `'Marina Parking — 47/50 cars'`, plus `' · last in: <plate>'` when `lastPlate` is not `''` |

### Task 4 — Run the lot, then break it

1. Create `lot` from `LOT.name`, `LOT.capacity` and `carsInside`. Then:
   - log `lot.summary`
   - 3 cars enter: `A-123-45`, `B-777-01`, `C-900-12` (don't log these 3 calls), then log `lot.summary`
   - log `lot.enter('D-111-22')` (the lot is full), make one car leave, log `lot.enter('D-111-22')` again, then log `lot.summary`

```
Marina Parking — 47/50 cars
Marina Parking — 50/50 cars · last in: C-900-12
D-111-22: lot full
D-111-22: welcome
Marina Parking — 50/50 cars · last in: D-111-22
```

2. Make each change below **alone**, run `tsc`, write the error in the Task 4 comment, then undo it:
   - `lot.capacity = 60;` after the last log
   - `lot.carsInside = 0;` after the last log
   - in `enter`, delete the assignment of `result` in the `else` branch

## Rules

- No `var` in the final file (only in Task 1, then deleted).
- No `any`.
- The final file has no compile error: every Task 1 line is deleted after you wrote its error.
- `enter` uses "declare outside, assign inside" with **one** `return`.
- Outside the class, nobody changes `carsInside` or `lastPlate`: only `enter` and `leave` do.

## Expected result

`tsc` prints nothing. **Console:**

```
Marina Parking — 47/50 cars
Marina Parking — 50/50 cars · last in: C-900-12
D-111-22: lot full
D-111-22: welcome
Marina Parking — 50/50 cars · last in: D-111-22
```

## Done when

- [ ] Task 1: the 5 errors (code + message), what JavaScript did for each, and the first line of `dist/app.js`
- [ ] Task 2: the 2 hover types, the `60` answer, and the `as const` error
- [ ] Task 3: `ParkingLot` with `readonly`, `private`, `enter`, `leave` and the `summary` getter
- [ ] Task 4: the 5 lines, and the 3 errors written down
- [ ] Rules: no `var`, no `any`, 0 errors at the end

## Bonus (optional)

Paste the 2014 script of the JS part (Task 5) at the end of the file, as it is. Does `tsc` accept `var loyaltyDiscount` written twice? Now change **every** `var` to `let`, without thinking more. `tsc` gives 0 errors, but the page prints `Pay 6 DH` instead of `Pay 5 DH`. Find out why (look at the `if` block), fix it, and write in a comment what TypeScript can't check for you here.

## Hints

<details><summary>Task 1</summary>

The 5 errors are in [TS_S05 §2](../../../../../ts/md/TS_S05.md#2-let--const) and [TS_S05 §9](../../../../../ts/md/TS_S05.md#9-cheat-sheet). Number 2 gives 2 errors: write both. For number 4, JavaScript prints a number, but TypeScript complains: if the condition were `false`, what would `freePlaces` be? For the first line of `dist/app.js`, see the `alwaysStrict` row in [TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on).

</details>

<details><summary>Task 2</summary>

`const` only protects the **variable**: `LOT` always points to the same object, but the object itself can change ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const), the notes). With `as const`, every property becomes `readonly` with a literal type.

</details>

<details><summary>Task 3</summary>

`constructor(public readonly name: string, public readonly capacity: number, private carsInside: number) {}` ([TS_S06 §3](../../../../../ts/md/TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)). A ternary builds the optional ` · last in: …` part. A getter is read without `()`: `lot.summary`.

</details>

<details><summary>Task 4</summary>

The `else` error is the same one as number 4 of Task 1: TypeScript checks that every path gives `result` a value before `return result;`.

</details>
