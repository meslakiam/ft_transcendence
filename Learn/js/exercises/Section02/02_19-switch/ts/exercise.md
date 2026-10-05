# 02.19 TS — Unions in a `switch`: Coffee vending machine, typed

> **TS part of:** [02.19 — switch Statement](../exercise.md) (the same machine and menu)
> **Main topic:** a `switch` on a union of literal types: TypeScript finds impossible cases, missing cases and fall-through, and type predicates turn unknown input into a known type — [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types), [TS_S03.md §7](../../../../../ts/md/TS_S03.md#7-code-quality-checks), [TS_S07.md §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)
> **Also uses:** `as const` (TS_S07 §10), `Type[number]` (TS_S10 §8), `instanceof` narrowing (TS_S07 §5), typed `querySelector` & `closest` (TS_S15 §5), `dataset` and event delegation (JS S13 §3, §8)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

The coffee machine again. In the JS part, `'a1'` and `'2'` were silent misses, and a forgotten `break` mixed the sugar texts. Here the button codes and cup sizes are **union types**, so TypeScript refuses a case that can never match, notices a code with no case, and (with one option turned on) a `case` without `break`. Then the keypad: a `data-code` from the HTML is just `string | undefined`, and a **type predicate** checks it before it can be used as a `Code`. You train `switch` with union types, and checking data from the page.

## Revise first (10 min)

- [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const) and [TS_S10 §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types): a type from the values of an array.
- [TS_S03 §7 Code Quality Checks](../../../../../ts/md/TS_S03.md#7-code-quality-checks): `noFallthroughCasesInSwitch`.
- [TS_S07 §6 Type Predicates](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates) and [§5 `instanceof`](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof).
- [JS S02 §19 switch](../../../../md/JS_S02.md#19-switch-statement): `case`, `break`, fall-through.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). You add one option in Task 3.
- `src/app.ts`: the function `getSugarText` **with the bugs** of the JS part (typed this time), and one `// TODO Task N` marker per task.
- `index.html`: the machine of the JS part (`../style.css`): a `.keypad` with 6 buttons `.key` (each with a `data-code`: `A1`, `A2`, `B1`, `B2`, `C1`, `C2`) and a `.screen`. It loads `dist/app.js`.
- `../style.css` has `.screen--error`: the screen in red.

**The menu:** `A1` → `Espresso — 8 DH` · `A2` → `Americano — 10 DH` · `B1` and `B2` → `Mint tea — 7 DH` · `C1` → `Hot chocolate — 12 DH`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_19-switch/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `getDrink` with a union type

1. Create `const CODES = ['A1', 'A2', 'B1', 'B2', 'C1'] as const;` and the type `Code` from it (one of the 5 codes).
2. Write `getDrink(code: Code): string` with a `switch`. Unlike the JS part, each `case` **returns** its text (no `let`, no `break`). `B1` and `B2` share one `return`. There's no `default`.
3. Log `getDrink` for every code of `CODES` (one `forEach`): 5 lines.
4. Make each change below **alone**, run `tsc`, write the error, then undo:
   - delete `case 'C1'` and its `return`
   - add a `case 'a1':` that returns `'?'`
   - call `getDrink('Z9')`
5. Answer in a comment: the function has no `default` and no `return` after the `switch`. Why is that fine, and why does deleting `case 'C1'` break it?

### Task 2 — `'2'` is not `2`, and `2` is not a cup size

1. Create `type CupSize = 1 | 2 | 3;` and write `getSize(size: CupSize): string`: `Small cup`, `Medium cup`, `Large cup` (a `switch` with returns).
2. Call `getSize('2')`, then `getSize(Number('2'))`, one at a time. Write both errors, then delete the calls. Why is the second one refused, even though `Number('2')` **is** `2`?
3. Write the type predicate `isCupSize(n: number): n is CupSize`.
4. Convert `'2'` (a value from an input) with `Number()`, check it with `isCupSize`, and only then call `getSize`. It logs:

```
Medium cup
```

### Task 3 — The forgotten `break`s

1. In `tsconfig.json`, add `"noFallthroughCasesInSwitch": true` inside `compilerOptions`. Run `tsc`, and write which `case` lines are errors.
2. Fix `getSugarText` by adding `break` where needed, and **nothing else**.
3. Log `getSugarText` for the levels `0`, `1`, `2`, `3` and `5` (one `forEach`):

```
[no sugar]
[a little sugar]
[sweet]
[very sweet]
[unknown level]
```

### Task 4 — The keypad: from `data-code` to a `Code`

1. Write the type predicate `isKnownCode(code: string | undefined): code is Code` with a `switch`: the 5 codes share one `return true;`, `default` returns `false`.
2. Select `.keypad` and `.screen`. Add **one** click listener on `.keypad`:
   - `e.target` is an `EventTarget | null`: check `instanceof HTMLElement` first, then find the clicked key with `closest('.key')` (typed as a button). No key → stop.
   - read `key.dataset.code`. First pass it straight to `getDrink` and write the error. Then check it with `isKnownCode`.
   - a known code → `getDrink(code)` on the screen, and remove `.screen--error`
   - else → `Unknown code: <code>` on the screen, with `.screen--error`

| Click | Screen |
|---|---|
| `A1` | `Espresso — 8 DH` |
| `B2` | `Mint tea — 7 DH` |
| `C2` | `Unknown code: C2` (red) |
| `C1` right after `C2` | `Hot chocolate — 12 DH` (not red anymore) |

## Rules

- No `any`, no `as`.
- `getDrink` and `getSize` have no `default` and nothing after the `switch`: the union types make them complete.
- Task 3: only `break`s added.
- The menu text is written only in `getDrink`. The click handler reuses it.
- Change the screen color only with `classList`.
- Don't name a variable `screen`: like `name` and `status`, the DOM types declare a global `screen` (use `screenEl`).

## Expected result

`tsc` prints nothing. **Console:**

```
Espresso — 8 DH
Americano — 10 DH
Mint tea — 7 DH
Mint tea — 7 DH
Hot chocolate — 12 DH
Medium cup
[no sugar]
[a little sugar]
[sweet]
[very sweet]
[unknown level]
```

**Page:** the 4 rows of the Task 4 table.

## Done when

- [ ] Task 1: `CODES`, `Code`, `getDrink` with returns, the 5 lines, the 3 errors, and the answer
- [ ] Task 2: `CupSize`, `getSize`, the 2 errors explained, `isCupSize`, and `Medium cup`
- [ ] Task 3: the option on, the error lines written down, only `break`s added, and the 5 lines
- [ ] Task 4: `isKnownCode`, the `dataset` error, and the 4 rows with one listener
- [ ] Rules: no `any` / `as`, no `default` in `getDrink` / `getSize`

## Bonus (optional)

Make `a1` work like `A1`: in the click handler, the code goes through `toUpperCase()` before `isKnownCode` ([JS S09 §21](../../../../md/JS_S09.md#21-strings--part-2)). `dataset.code` can be `undefined`: how do you call `toUpperCase` on it safely? (`?.`, [TS_S02 §11](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining).) To test it, change one `data-code` in `index.html` to `a1`.

## Hints

<details><summary>Task 1</summary>

`type Code = (typeof CODES)[number];`. When every possible `Code` has a `case` that returns, TypeScript knows the end of the function can't be reached. With one case missing, a `'C1'` would fall out of the `switch` with no `return` (the `TS2366` error of [TS_S04](../../../../../ts/md/TS_S04.md#9-cheat-sheet)).

</details>

<details><summary>Task 2</summary>

`Number('2')` has the type `number`: any number, `5` or `2.5` too. `CupSize` allows only 3 values. A type predicate checks the value at runtime and tells TypeScript the result ([TS_S07 §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates), "you can also write the type predicate yourself").

</details>

<details><summary>Task 3</summary>

The error is on the line of the `case` that **falls into** the next one ([TS_S03 §7](../../../../../ts/md/TS_S03.md#7-code-quality-checks)). `default` is the last one: it needs no `break`.

</details>

<details><summary>Task 4</summary>

`if (!(e.target instanceof HTMLElement)) return;`, then `e.target.closest<HTMLButtonElement>('.key')` gives a button or `null` ([JS S13 §8](../../../../md/JS_S13.md#8-event-delegation-page-navigation)). `dataset.code` is `string | undefined`: after `if (isKnownCode(code))`, it's a `Code`.

</details>
