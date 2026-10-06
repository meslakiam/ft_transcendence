# 08.06 TS — A Static TDZ Check: Boarding gate, typed

> **TS part of:** [08.06 — Hoisting & the TDZ](../exercise.md) (the same probes; do the JS part first)
> **Main topic:** TypeScript knows the hoisting rules and reports them **before** the code runs: `TS2448` (a `let` / `const` used before its declaration: the TDZ), `TS2454` (used before being assigned: `var`'s `undefined`), `TS2304` (never declared); but it checks the order of the **lines**, so a TDZ hit through a function call only shows up at runtime — [TS_S05.md §2](../../../../../ts/md/TS_S05.md#2-let--const), [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on)
> **Also uses:** function types (TS_S02 §10), `unknown` & `instanceof` in `catch` (TS_S02 §13, TS_S07 §5), the TDZ (JS S08 §6)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The JS part tested hoisting with small probes that caught their own errors at runtime. In TypeScript, most of those probes don't even compile: the compiler knows that `var` is `undefined` before its line, that `let` is in its TDZ, and that a name was never declared. You collect each compile error, keep only the probes that compile, and find the one TDZ bug TypeScript can't see: the one that depends on **when** a function runs. You train reading `TS2448` and `TS2454` as "the TDZ" and "the `undefined` of `var`".

## Revise first (10 min)

- [TS_S05 §2 `let` & `const`](../../../../../ts/md/TS_S05.md#2-let--const): `TS2454` and `TS2304` in the examples.
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `useUnknownInCatchVariables`.
- [JS S08 §6 Hoisting & the TDZ](../../../../md/JS_S08.md#6-hoisting--the-tdz): the table, the 2 errors, "why TDZ?".

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `probe(label, fn)` helper of the JS part, **typed**: `fn` is a function that takes nothing and returns `unknown`, and the `catch` checks the error with `instanceof Error`. One `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_06-hoisting-tdz/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The table, and the helper

1. Copy your table of the JS part into the Task 1 comment, with a 5th column: **TypeScript's error when the name is used too early** (you fill it in Tasks 2–4).
2. Read the typed `probe`. Answer: why does the `catch` check `e instanceof Error` before it reads `e.name`? (Remove the `if` for a moment and run `tsc`.)

### Task 2 — 4 probes

Write the 4 probes of the JS part (`var before:`, `function before:`, `let before:`, `never declared:`), with `boardingPass(name: string)`. Run `tsc` and write each error (code + message) in the comment. Which probe compiles?

Comment out the 3 probes that don't compile, so the file compiles again. Answer: `TS2448` and the runtime message of the JS part (`Cannot access 'gate' before initialization`) describe the same rule: which one?

### Task 3 — The `typeof` trap

Write the 2 probes of the JS part (`typeof never declared:`, `typeof in TDZ:`). Run `tsc` and write both errors. In JavaScript, `typeof ghost` was "safe": is TypeScript stricter or looser here? Comment them out.

### Task 4 — Proof that `let` is hoisted

Declare `const terminal = 'T1 (global)';` at the global level, and write the `shadow test:` probe of the JS part. Run `tsc`: write the error. Which `terminal` is it about, the global one or the inner one? What does that prove about hoisting, for TypeScript too? Comment the probe out.

### Task 5 — The TDZ is about **time**

1. Write the `gate read too early:` probe of the JS part (`checkGate(): string` declared **after** `let gate`, called **before** it). Run `tsc`: what does it say?
2. Reload: the console shows the TDZ error at runtime.
3. Write `gate read in time:` with the 2 lines swapped.
4. Answer in the comment: TypeScript found every TDZ bug of Tasks 2–4. Why not this one?

```
function before: Pass for Nora
gate read too early: ReferenceError: Cannot access 'gate' before initialization
gate read in time: open
```

### Task 6 — Why?

Answer the 3 questions of the JS part. Then a 4th one: with TypeScript, would you still need the TDZ at runtime? Why? (Think about Task 5.)

## Rules

- Every test is a probe. The probes that don't compile are commented out, with their error written next to them.
- No `any`. The `catch` keeps its `instanceof` check.
- The final file compiles and prints the 3 lines of Task 5.

## Expected result

`tsc` prints nothing. **Console:**

```
function before: Pass for Nora
gate read too early: ReferenceError: Cannot access 'gate' before initialization
gate read in time: open
```

The compile errors you wrote down: `TS2454` (`var before`), `TS2448` + `TS2454` (`let before`, `typeof in TDZ`, `shadow test`), `TS2304` (`never declared`, `typeof never declared`).

## Done when

- [ ] Task 1: the table with TypeScript's column, and the `instanceof` answer
- [ ] Task 2: 4 probes, 3 compile errors, and the TDZ rule behind `TS2448`
- [ ] Task 3: `typeof` of an undeclared name is a compile error
- [ ] Task 4: the shadow test error, and what it proves
- [ ] Task 5: the TDZ bug only the runtime sees, explained
- [ ] Task 6: 4 "why" answers
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, call a function **expression** before its line, once stored in a `const` and once in a `var`, each in its own probe. Write what `tsc` says for each. Then make the `var` version compile by calling it **through** another function declared before it: what does the console say now?

## Hints

<details><summary>Task 1</summary>

Anything can be thrown in JavaScript (a string, a number…), so `catch (e)` gives an `unknown` ([TS_S02 §13](../../../../../ts/md/TS_S02.md#13-the-unknown-type)). `instanceof Error` narrows it, because `Error` is a class ([TS_S07 §5](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof)).

</details>

<details><summary>Task 2</summary>

`TS2454` is the `undefined` that `var` hoisting gives you, `TS2448` is the TDZ of `let` and `const`. Both are found by reading the lines of the probe in order ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)).

</details>

<details><summary>Task 4</summary>

If the inner `terminal` didn't exist on that line, TypeScript would look up the chain and find the global one, with no error. It complains about the **inner** one: it knows it's declared lower in the same scope.

</details>

<details><summary>Task 5</summary>

`gate` is read inside `checkGate`. TypeScript checks a function body where it's written, and doesn't follow the call to see that `let gate` hasn't run yet ([JS S08 §6](../../../../md/JS_S08.md#6-hoisting--the-tdz), "the TDZ is about time").

</details>
