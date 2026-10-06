# 08.04 TS — Scopes the Compiler Knows: Scope chain explorer, typed

> **TS part of:** [08.04 — Scope & the Scope Chain](../exercise.md) (the same shop script; do the JS part first)
> **Main topic:** scoping is **lexical**, so TypeScript can check it by reading the code: every `ReferenceError` of the JS part becomes `TS2304` before anything runs; and a written return type turns a refactor into a list of errors — [TS_S05.md §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#return-value-types)
> **Also uses:** inferred types (TS_S02 §3), array types (TS_S02 §6), template literals accept anything (03.02 TS), the scope chain (JS S08 §4)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The JS part tested 4 scope errors one at a time, in the browser. Here the compiler finds all of them before the page runs, and the reason is the most important idea of the lesson: the scope chain depends on where the code is **written**, so a tool can check it by reading the file. You also refactor `openShop` to return the staff array: with a written return type, TypeScript shows you the contract you're breaking, and you find one caller it can't protect. You train trusting `TS2304` as "this name isn't in any scope above this line".

## Revise first (10 min)

- [JS S08 §4 Scope & the Scope Chain](../../../../md/JS_S08.md#4-scope--the-scope-chain): the 3 types of scope, "scope chain vs call stack".
- [TS_S05 §2 Block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope): `TS2304 Cannot find name`.
- [TS_S02 §10 Return value types](../../../../../ts/md/TS_S02.md#return-value-types).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the **given, working** shop script of the JS part, typed (`day: string`). It prints 6 lines. One `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_04-scope-chain/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Map the scopes

Draw the 5 scopes in a comment, like the JS part. Then hover over the 2 `staff` variables (the outer one and the one in the `if`): write their types. Does TypeScript warn you that the inner one hides the outer one?

### Task 2 — Who sees what?

Fill the table of the JS part in a comment (8 names: where declared, where readable), and answer the 2 Friday questions.

### Task 3 — One-way street

1. Add `console.log(opensAt);` at the global level. Run `tsc` and write the error.
2. Remove it. Inside `openShop`, after the `if` block, add `console.log(lateStart);`. Run `tsc`, write the error, remove it.
3. Answer: in the JS part, when did you see these errors? Here?

### Task 4 — Siblings, and a refactor with a contract

1. Inside `closeShop`, read `staff` to say who leaves last. Run `tsc` and write the error.
2. Before you refactor, write the return type `openShop`'s callers rely on today: `function openShop(day: string): number`.
3. Make `openShop` return `staff` (the array). Run `tsc`: write the error. TypeScript says the body broke the contract.
4. Change the return type to `string[]`. Run `tsc`: what does it say about the 2 `Staff count:` lines now? Reload: what do they print? Write why TypeScript let them through.
5. Fix the global code like the JS part: store Monday's team, log its `length`, and pass it to `closeShop(team: string[])`. Log Friday with `.length` too:

```
Souk Online opens at 9:00 (Monday)
Staff count: 3
Friday team: Amina
Souk Online opens at 14:00 (Friday)
Staff count: 3
Souk Online closes now · last out: Yassine
```

### Task 5 — Written, not called

1. At the **global** level, write `printOpening()`: it logs `` `${shopName} opens at ${opensAt}:00` ``. Run `tsc`: write the error.
2. Answer in a comment: `printOpening` would be **called** from inside `openShop`, where `opensAt` exists. TypeScript didn't run anything: how could it know the name is missing? What does that tell you about the scope chain?
3. Remove `printOpening`.

## Rules

- `staff` stays declared inside `openShop`.
- `openShop` has a written return type at the end.
- Each error test is removed after you wrote it down: the final file compiles and prints the 6 lines of Task 4.
- No `any`.

## Expected result

`tsc` prints nothing. **Console:**

```
Souk Online opens at 9:00 (Monday)
Staff count: 3
Friday team: Amina
Souk Online opens at 14:00 (Friday)
Staff count: 3
Souk Online closes now · last out: Yassine
```

The errors you wrote down are all `TS2304: Cannot find name '…'.` (`opensAt`, `lateStart`, `staff`, `opensAt`), plus the `TS2322` of the refactor.

## Done when

- [ ] Task 1: 5 scopes mapped, and the 2 `staff` types (no shadowing warning)
- [ ] Task 2: the table, and the 2 Friday answers
- [ ] Task 3: 2 `TS2304` errors, found before running
- [ ] Task 4: the sibling error, the return type contract, the caller TypeScript can't protect, and the 6 lines
- [ ] Task 5: the lexical scope error found by reading, explained
- [ ] Rules: written return type, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add `const shopName = 'Souk Express';` inside `printSign`, above `sign`. Hover over `shopName` in `sign`'s template literal: which declaration does VS Code point to (**F12** = Go to Definition)? Do the same in `closeShop`. Go to Definition follows the same lookup as the scope chain.

## Hints

<details><summary>Task 1</summary>

Shadowing is valid JavaScript: 2 variables with the same name in 2 different scopes. TypeScript gives each one its own type and doesn't complain.

</details>

<details><summary>Task 3</summary>

`TS2304` = "no variable with this name in this scope or any scope **around** it". TypeScript looks up the same chain as the engine, but by reading the file ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope), the `isOld` example).

</details>

<details><summary>Task 4</summary>

A written return type is checked against every `return` ([TS_S02 §10](../../../../../ts/md/TS_S02.md#return-value-types)). A template literal accepts any value, an array too: `` `${['A', 'B']}` `` gives `'A,B'`. Only the code that **needs** a number (`.length` vs the array) shows the difference.

</details>

<details><summary>Task 5</summary>

The parent scope of a function is decided where it's **written** ([JS S08 §4](../../../../md/JS_S08.md#4-scope--the-scope-chain), the last paragraph): that's information that's in the file, so a compiler can check it. The call stack only exists while the code runs.

</details>
