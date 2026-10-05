# 02.20 TS — Type World vs Value World: Weather card, typed

> **TS part of:** [02.20 — Statements vs Expressions](../exercise.md) (the same weather card)
> **Main topic:** every TypeScript line lives in the **type world** (gone after compiling), the **value world** (kept), or both; `typeof` exists in both worlds — [TS_S01.md §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling), [TS_S10.md §2](../../../../../ts/md/TS_S10.md#2-using-typeof)
> **Also uses:** enums vs literal types (TS_S02 §8), interfaces (TS_S06 §10–11, §16), `!`, `as` & `satisfies` (TS_S02 §11, TS_S07 §11), `declare` (TS_S17 §6), arrow functions with an inferred return type (TS_S05 §3), ternary (JS S02 §21)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

In the JS part, you sorted code into **expressions** (they make a value) and **statements** (they do something). TypeScript adds a second split: the **type world**, which `tsc` removes completely, and the **value world**, the JavaScript that runs. You sort 11 TypeScript lines, check your answers in the compiled file, and find the one TypeScript-only line that does **not** disappear. Then you use `typeof` in both worlds, see that an expression has a type, and build the card. You train reading TypeScript as "JavaScript + a layer that vanishes".

## Revise first (10 min)

- [TS_S01 §3](../../../../../ts/md/TS_S01.md#compiling-a-file): what changed in the compiled `.js` file.
- [TS_S02 §8 Enums](../../../../../ts/md/TS_S02.md#enums): what an enum compiles to.
- [TS_S06 §16 How Interfaces Get (Not) Compiled](../../../../../ts/md/TS_S06.md#16-how-interfaces-get-not-compiled).
- [TS_S10 §2 Using `typeof`](../../../../../ts/md/TS_S10.md#2-using-typeof): `typeof` in a type vs in an expression.
- [JS S02 §20 Statements vs Expressions](../../../../md/JS_S02.md#20-statements-vs-expressions).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/sort.ts`: the 11 lines to sort (Task 1). `index.html` doesn't load it: it's only compiled, so you can compare it with `dist/sort.js`.
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the weather card of the JS part (`../style.css`): `.card`, `.card__city` (`<h1>`), `.card__temp`, `.card__advice`. It loads `dist/app.js`.
- `../style.css` has `.card--rain`: a rainy look.

Formula: °F = °C × 9 ÷ 5 + 32.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_20-statements-expressions/ts
tsc            # src/app.ts → dist/app.js, src/sort.ts → dist/sort.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Sort the lines (in `sort.ts`)

1. **Before** you compile, write after each of the 11 lines:
   - `T`: type world, the whole line is gone from `dist/sort.js`
   - `V`: value world, the line is kept as it is
   - `M`: mixed, the line stays, but a TypeScript part of it is gone (write which part)
2. Run `tsc` and open `dist/sort.js` next to `sort.ts`. `tsc` keeps the comments, so you can find each line by its number. Check every answer.
3. Careful: one line is **TypeScript-only** syntax, and still it's not gone. In the Task 1 comment of `app.ts`, write which one and what it became.
4. Answer: what do all the `T` lines have in common?

### Task 2 — `typeof` in both worlds (in `app.ts`)

1. Create `const ifrane = { city: 'Ifrane', tempC: 6, isRaining: true, hasUmbrella: false };`.
2. Create `type Weather = typeof ifrane;` and hover over `Weather`. Write what it shows.
3. Log `` `typeof ifrane at runtime: ${typeof ifrane}` ``. Write in a comment what each `typeof` gives, and why they're so different.
4. Create `const marrakech: Weather` with `'Marrakech'`, `31`, `false`, `true`. Leave out `hasUmbrella` once on purpose, write the error, then put it back.

### Task 3 — Expressions have types

1. Write 4 small arrow functions, each one **one expression** (no `{ }`):
   - `toF(c: number): number`
   - `isCold(w: Weather): boolean`: under 10 °C
   - `needsUmbrella(w: Weather): boolean`: it rains **and** no umbrella
   - `adviceFor(w: Weather)`: `'wear a jacket 🧥'` when cold, else `'t-shirt weather 😎'` (a ternary). Give it **no** return type.
2. Hover over `adviceFor` and write its inferred return type. Why is it not just `string`?
3. Loop over `[ifrane, marrakech]` and log 2 lines per city, with only function calls and expressions inside `${}`:

```
Ifrane: 6°C (42.8°F)
Cold: true · Buy an umbrella: true · Advice: wear a jacket 🧥
Marrakech: 31°C (87.8°F)
Cold: false · Buy an umbrella: false · Advice: t-shirt weather 😎
```

### Task 4 — The card on the page

Write `renderCard(w: Weather): void`:

- `.card__city`: the city in upper case
- `.card__temp`: `6°C`
- `.card__advice`: `adviceFor(w)`
- `.card`: gets `.card--rain` when it rains, loses it when not (one `classList.toggle`)

Call `renderCard(ifrane)`. Then try `renderCard(marrakech)` once (sunny look, `MARRAKECH`, `31°C`), and go back to Ifrane.

## Rules

- No `any`.
- Task 1: write your answers **before** you compile.
- Task 3: each function is one expression. `adviceFor` has no return type annotation.
- Inside `${}`: only expressions, never a helper variable built just for the line.
- The page changes only through `textContent` and `classList`.

## Expected result

`tsc` prints nothing. **Console:**

```
typeof ifrane at runtime: object
Ifrane: 6°C (42.8°F)
Cold: true · Buy an umbrella: true · Advice: wear a jacket 🧥
Marrakech: 31°C (87.8°F)
Cold: false · Buy an umbrella: false · Advice: t-shirt weather 😎
```

**Page:** `IFRANE`, `6°C`, `wear a jacket 🧥`, with the rainy look.

## Done when

- [ ] Task 1: 11 answers written before compiling, checked in `dist/sort.js`, the special line, and the `T` answer
- [ ] Task 2: `Weather` from `typeof`, the 2 `typeof` answers, `marrakech`, and the missing-property error
- [ ] Task 3: 4 one-expression functions, the inferred return type explained, and the 4 lines
- [ ] Task 4: `renderCard` for Ifrane, checked with Marrakech
- [ ] Rules: no `any`, only expressions inside `${}`

## Bonus (optional)

Line 5 of `sort.ts` is an `enum`. Rewrite it as a union of literal types, `type Unit = 'C' | 'F';`, change line 9 to use `'F'`, and compile again: how many lines of `dist/sort.js` does that save? [TS_S02 §8](../../../../../ts/md/TS_S02.md#literal-types) says that some developers prefer literal types to enums: write one reason you found here.

## Hints

<details><summary>Task 1</summary>

Look for `type`, `interface`, `declare`, `: Type` after a name, `<…>` after a function name, `!`, `as`, `satisfies` ([TS_S07 §11](../../../../../ts/md/TS_S07.md#11-the-satisfies-keyword): it's removed). An enum has to exist **when the code runs** (you can read `Unit.F`), so it can't vanish ([TS_S02 §8](../../../../../ts/md/TS_S02.md#enums)).

</details>

<details><summary>Task 2</summary>

After `type … =`, `typeof` asks TypeScript for the **type** of the value ([TS_S10 §2](../../../../../ts/md/TS_S10.md#typescripts-typeof)). In an expression, it's the JavaScript operator: it runs in the browser and gives a string.

</details>

<details><summary>Task 3</summary>

`const adviceFor = (w: Weather) => (isCold(w) ? '…' : '…');`: the ternary can only give one of the 2 strings, and TypeScript infers exactly that. The same idea as `const` giving a literal type ([TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let)).

</details>

<details><summary>Task 4</summary>

`document.querySelector<HTMLHeadingElement>('.card__city')!` ([TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project)). `classList.toggle('card--rain', w.isRaining)`.

</details>
