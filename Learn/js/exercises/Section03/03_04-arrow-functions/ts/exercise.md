# 03.04 TS — Typing Arrow Functions: Recipe scaler, typed

> **TS part of:** [03.04 — Arrow Functions](../exercise.md) (the same pancake recipe; do the JS part first)
> **Main topic:** the 2 places a type can go for an arrow function: in its parameter list, or in a **function type** on the constant, which also makes `cups => …` legal again and checks what the arrow returns — [TS_S05.md §3](../../../../../ts/md/TS_S05.md#3-arrow-functions)
> **Also uses:** function types & type aliases (TS_S02 §9–10), literal types (TS_S02 §8), `noImplicitAny` (TS_S03 §6), `noEmitOnError` (TS_S03 §5)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the arrows of the recipe scaler again. The shortest form of the JS part, `cups => cups * 240`, is an error in TypeScript: there's no place for the type. You fix it 2 ways, then write 2 function types once and let them type all your arrows, so they stay as short as in the JS part. The 2 broken arrows come back: one is a syntax error, the other one only shows up when TypeScript knows what the arrow **should** return. You train the habit of giving a function its type in one place.

## Revise first (10 min)

- [TS_S05 §3 Arrow Functions](../../../../../ts/md/TS_S05.md#3-arrow-functions): the 2 variations, and how `printOutput` gets a type without `( )`.
- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types) and [§9 Type aliases](../../../../../ts/md/TS_S02.md#the-type-keyword).
- [JS S03 §4 Arrow Functions](../../../../md/JS_S03.md#4-arrow-functions): the table of forms.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the recipe constants, the 3 old function expressions (Task 2, already with typed parameters), the broken `servingsLeft`, the commented-out `splitQty` (Task 3), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the recipe card of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_04-arrow-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Types in the parameter list

1. Write `welcome` (0 parameters, returns `'Welcome to RecipeLab 🍳'`). Hover over it and write its type.
2. Write `cupsToMl` the JS way first: `const cupsToMl = cups => cups * 240;`. Run `tsc` and write the error. Fix it with `( )` and a type.
3. Write `scale(qty, factor)` with both parameter types: it returns qty × factor.
4. Create `type Unit = 'g' | 'cups' | 'pcs';`. Write `ingredientLine(name, qty, unit, factor)` with `{ }`: `name` is a string, `unit` is a `Unit`, the others are numbers. Inside, first store the scaled quantity in a `const` (using `scale`), then return `'<name>: <scaled qty> <unit>'`.

Log the 4 tests of the JS part:

`welcome()` → `Welcome to RecipeLab 🍳` · `cupsToMl(2)` → `480` · `scale(250, 3)` → `750` · `ingredientLine('Flour', 250, 'g', 2)` → `Flour: 500 g`

### Task 2 — Function types do the typing

1. Above your functions, create 2 function types:
   - `NumberFn`: takes one number, returns a number
   - `CalcFn`: takes 2 numbers, returns a number
2. Rewrite the 3 function expressions under `// TODO Task 2` as arrows, in the **shortest** form, with the type on the **constant**: `const gramsToOz: NumberFn = grams => …`. No type inside the arrow, no `( )` around one parameter.
3. Hover over `grams` inside the arrow and write its type. Where did it come from?
4. Rewrite `cupsToMl` and `scale` the same way. Log the 3 tests, before and after you convert them:

`gramsToOz(280)` → `10` · `totalTime(10, 15)` → `25` · `perPerson(12, 4)` → `3`

### Task 3 — 2 broken arrows

1. Log `servingsLeft(8, 3)`. `tsc` says nothing, and the console shows `undefined`. Hover over `servingsLeft` and write its type: the bug is right there.
2. Give `servingsLeft` the type `CalcFn` (and remove the types in its parameter list). Run `tsc` and write the error (both lines). Now TypeScript knows the arrow **should** return a number.
3. Fix it **in 2 ways** (keep one, comment out the other). It logs `5`.
4. Remove the `//` in front of `splitQty`. Run `tsc` and write the error. Is `dist/app.js` updated? In the JS part, what happened to the whole page?
5. Fix it with the type `CalcFn`, and log `splitQty(300, 3)` → `100`.

### Task 4 — The scaled recipe

Compute `const factor` from `PEOPLE` and `BASE_PEOPLE`, then log the recipe, exactly like the JS part:

```
Welcome to RecipeLab 🍳
Pancakes for 6 people (×3)
Flour: 750 g
Milk: 3 cups (720 ml)
Eggs: 6 pcs
Total time: 25 min
```

- the 3 ingredient lines come from `ingredientLine`
- the milk line adds ` (<ml> ml)` from `cupsToMl` of the **scaled** cups
- the time comes from `totalTime`

Write the milk unit as `'cup'` once: write the error, then fix it. Change `PEOPLE` to `4`: every number changes by itself. Set it back to `6`.

## Rules

- Only arrow functions in your code.
- Every arrow gets its types in one place: in its parameter list (Task 1) **or** from `NumberFn` / `CalcFn` (Task 2 and after). No `any`.
- With a function type on the constant: the shortest form (no `( )` around one parameter, no `{ }` and no `return` for one expression).
- Only `ingredientLine` uses `{ }`.
- Never type a scaled amount (`750`, `720`…). Compute it.

## Expected result

`tsc` prints nothing. **Console:**

```
Welcome to RecipeLab 🍳
480
750
Flour: 500 g
10
25
3
5
100
Welcome to RecipeLab 🍳
Pancakes for 6 people (×3)
Flour: 750 g
Milk: 3 cups (720 ml)
Eggs: 6 pcs
Total time: 25 min
```

## Done when

- [ ] Task 1: 4 typed arrows, the `cups` error, and the type of `welcome`
- [ ] Task 2: `NumberFn` and `CalcFn`, 3 arrows typed by them, and where `grams` gets its type
- [ ] Task 3: the `void` found by hovering, the `CalcFn` error, 2 fixes, and the `splitQty` syntax error
- [ ] Task 4: the recipe, the `'cup'` error, and the recipe follows `PEOPLE`
- [ ] Rules: arrows only, every arrow typed in one place, `tsc` gives 0 errors

## Bonus (optional)

Write `type Ingredient = { name: string; qty: number; unit: Unit };` and `makeIngredient`, an arrow that **returns an object** of that type in one line, like the JS bonus. Give it its type on the constant: `const makeIngredient: (name: string, qty: number, unit: Unit) => Ingredient = …`.

1. Try `(name, qty, unit) => { name }` first. In JavaScript, it runs and returns `undefined`. What does `tsc` say?
2. Try `(name, qty, unit) => { name: name, qty: qty, unit: unit }`. What does `tsc` say now?
3. Fix it with the trick you found in the JS bonus. Which error helped you more, and why could TypeScript give it?

## Hints

<details><summary>Task 1</summary>

Without `( )`, there's no place for the type, so the parameter is `any`, and `strict` refuses it ([TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses)). `welcome` returns a string, so TypeScript infers `() => string`.

</details>

<details><summary>Task 2</summary>

`type NumberFn = (value: number) => number;`. When the constant has a function type, TypeScript knows what the arrow stored in it receives, so `grams` is a `number` even with no type in the arrow ([TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses), `printOutput`). The parameter names don't have to match the names in the type.

</details>

<details><summary>Task 3</summary>

With `{ }`, an arrow needs `return`, and without it, it returns nothing: `void`. `console.log` accepts anything, even `undefined`, so only the **type** shows the bug. `const splitQty = qty, parts => …` declares `splitQty = qty`, then a second constant `parts`, and then TypeScript meets `=>` where it expects the end of the statement.

</details>

<details><summary>Task 4</summary>

`factor` is `PEOPLE / BASE_PEOPLE`. A literal union type only accepts the exact strings ([TS_S02 §8](../../../../../ts/md/TS_S02.md#literal-types)).

</details>
