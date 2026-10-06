# 08.05 TS — What the Compiler Sees, and What It Can't: Report card scopes, typed

> **TS part of:** [08.05 — Scoping in Practice](../exercise.md) (the same report card; do the JS part first)
> **Main topic:** TypeScript checks scopes in the order the code is **written**: a `var` that may be unassigned (`TS2454`), block-scoped names used outside (`TS2304`)… but the TDZ is about **time**, so a variable read inside a function that runs too early is invisible to it — [TS_S05.md §2](../../../../../ts/md/TS_S05.md#var-only-global--function-scope), [TS_S02.md §6](../../../../../ts/md/TS_S02.md#tuples)
> **Also uses:** return types & `void` (TS_S02 §10), shadowing (08.04 TS), the TDZ (JS S08 §6)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the report-card function of the JS part again, typed. TypeScript refuses the `var` trick of the lesson: a variable read after an `if` that may never have given it a value. You fix it the clear way, then watch the block-scope tests of the JS part fail at compile time. And you meet the one scoping error TypeScript can't predict: the TDZ, which depends on **when** a line runs, not where it's written. You train reading `TS2304` and `TS2454`, and knowing where they stop.

## Revise first (10 min)

- [TS_S05 §2 `var`](../../../../../ts/md/TS_S05.md#var-only-global--function-scope) and [block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope): the `isOld` example and `TS2454`.
- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [JS S08 §5 Scoping in Practice](../../../../md/JS_S08.md#5-scoping-in-practice) and [§6 Hoisting & the TDZ](../../../../md/JS_S08.md#6-hoisting--the-tdz).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_05-scoping-practice/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The function, typed

1. Write `gradeReport(name, scores)` and `printResult()` exactly like the JS part (with `var honors = true;` inside the `if`), with types: `name` is a string, `scores` is a **tuple** of 3 numbers, `printResult` returns `void`, `badge(stars: number)` returns a string, and `gradeReport` returns a number.
2. Run `tsc` and write the error about `honors`. Answer in a comment: in the JS part, what did this line log for Omar? Why does TypeScript refuse it?
3. Fix it the clear way: declare `let honors = false;` above the `if`, and set it to `true` inside.
4. Call `gradeReport('Omar', [12, 14])` once: write the error, then undo.

### Task 2 — Predict, then run

Below the function, declare `const school = 'Lycée Ibn Sina';` and call `gradeReport('Sara', [17, 16, 18])` and `gradeReport('Omar', [12, 14, 10])`. Write your predictions first, then run:

```
Sara: average 17 (Lycée Ibn Sina)
🏅 Top student!
⭐ x3
true
Excellent work!
Omar: average 12 (Lycée Ibn Sina)
false
Omar: average 12 (Lycée Ibn Sina)
```

Answer the 3 questions of the JS part (the 2 `name`s, `honors`, the `output` without keyword). Hover over each `name`: which one is the parameter?

### Task 3 — Block scope tests

Inside `printResult`, after the `if`, add each line **alone**: `console.log(str);`, then `console.log(badge(1));`. Run `tsc` and write each error. In the JS part, when did you find them?

### Task 4 — "Exists when called", not "when written"

1. Move `const school = …` **below** the 2 calls. Run `tsc`: what does it say? Reload: write the console error. Move it back.
2. Answer in a comment: TypeScript caught every other error of this exercise. Why not this one? (Where is `school` read, and **when** does that line run?)
3. Log `average` at the global level after the calls: write the error, then remove the line.

### Task 5 — `var` in a loop

Write `countPasses(scores: number[]): void` like the JS part (`var i` in the loop header, log `i` after the loop):

```
i after the loop: 3
```

Change `var` to `let`: write the error. Put `var` back.

## Rules

- Every parameter and return has a type. No `any`.
- `honors` is declared with `let` above the `if` (after Task 1).
- The final file compiles and prints the 8 lines of Task 2 + the line of Task 5.

## Expected result

`tsc` prints nothing. **Console:**

```
Sara: average 17 (Lycée Ibn Sina)
🏅 Top student!
⭐ x3
true
Excellent work!
Omar: average 12 (Lycée Ibn Sina)
false
Omar: average 12 (Lycée Ibn Sina)
i after the loop: 3
```

The errors you wrote down: `TS2454` (`honors`), `TS2345` (2 grades), `TS2304` (`str`, `badge`, `average`, `i`), and one **runtime** error that TypeScript couldn't see: `ReferenceError: Cannot access 'school' before initialization`.

## Done when

- [ ] Task 1: the typed function, the `honors` error explained and fixed, and the tuple error
- [ ] Task 2: predictions first, the 8 lines, and the 3 answers
- [ ] Task 3: 2 block-scope errors, found before running
- [ ] Task 4: the TDZ error TypeScript can't see, explained, and `average`
- [ ] Task 5: `var` leaks out of the loop, `let` doesn't
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus: what if strict mode were off? In TypeScript you can't turn it off (tsc 7 removed `alwaysStrict: false`, 03.01 TS), so a function declared in a block **always** stays in its block. Is that a loss or a win? Write 2 sentences.

## Hints

<details><summary>Task 1</summary>

With `var`, `honors` exists in the whole function, but it only gets a value when the `if` runs. TypeScript sees a path where it's read with no value: `TS2454`, the same as the `isOld` example ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)). `[number, number, number]` accepts exactly 3 numbers.

</details>

<details><summary>Task 4</summary>

`school` is read **inside** `printResult`. TypeScript checks a function's body once, where it's written, and doesn't follow when it's called. The TDZ is about the moment the line runs ([JS S08 §6](../../../../md/JS_S08.md#6-hoisting--the-tdz)): that's runtime information.

</details>
