# 03.01 TS — The Compiler Finds the Silent Bugs: Wallet app, typed

> **TS part of:** [03.01 — Strict Mode](../exercise.md) (the same wallet, the same 2 typos; do the JS part first)
> **Main topic:** TypeScript checks every name before the code runs, and `strict` writes `"use strict"` into every compiled file for you — [TS_S03.md §6](../../../../../ts/md/TS_S03.md#6-type-checking-strict), [TS_S01.md §3](../../../../../ts/md/TS_S01.md#errors-while-compiling)
> **Also uses:** `noEmitOnError` (TS_S03 §5), type inference (TS_S02 §3), `const` literal types (TS_S10 §2), `interface` & `private` (TS_S06 §4, §10), `!` & typed `querySelector` (TS_S02 §11, TS_S15 §5), `classList` (JS S07 §8)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

In the JS part, the wallet had 2 typos that gave a wrong balance with no error, and strict mode found them at runtime, one at a time. Here the same typos meet the TypeScript compiler: both are found **at once**, before the page runs, with the right name suggested. You find out where `"use strict"` comes from when you never write it, meet the reserved words again (TypeScript uses two of them), and show the wallet with typed DOM elements. You train reading `tsc` errors and trusting the compiler with the "silent" bugs.

## Revise first (10 min)

- [TS_S01 §3 Errors while compiling](../../../../../ts/md/TS_S01.md#errors-while-compiling): the error appears in the editor **and** in `tsc`.
- [TS_S03 §5 Emit](../../../../../ts/md/TS_S03.md#5-emit-the-output-files): `noEmitOnError`.
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): the table, last line.
- [TS_S10 §2 `const` vs `let`](../../../../../ts/md/TS_S10.md#const-vs-let): a `const` gets a literal type.
- [JS S03 §1 Strict Mode](../../../../md/JS_S03.md#1-strict-mode): the typo, and the reserved words.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). Each line has a comment.
- `src/app.ts`: the wallet code of the JS part, with no `'use strict';`. The 2 lines with the typos are **commented out**, so the file compiles. One `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the wallet card of the JS part (`../style.css`): `.balance` and `.fees` (`<p>`), `.premium-badge` (`<span>`, with the class `hidden`). It loads `dist/app.js`.

**The wallet rules** (the same as the JS part): add the deposit to the balance. If the balance is at least `PREMIUM_LIMIT`, the user becomes premium. Premium users pay `PREMIUM_FEE`, the others `NORMAL_FEE`. The fee is taken from the balance and added to `totalFees`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_01-strict-mode/ts
tsc            # src/app.ts → dist/app.js
```

No output means no errors. Then open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Two bugs, found at once

1. Run `tsc` and open the page. The console shows the wrong wallet of the JS part: `Balance: 145 DH`, `Premium: false`, `Fees paid: 0 DH` (the 2 lines that should change it are commented out).
2. Remove the `//` in front of the 2 lines under `// TODO Task 1`. Don't fix anything yet. Delete the `dist/` folder, then run `tsc`. Write **both** errors: the **file(line,col)**, the **code** and the **message**.
3. Is there a new `dist/` folder? Write why.
4. Answer: in the JS part, **when** did you find the typos, and **how many at a time**? And here?
5. Fix the 2 typos (change only the wrong name, like the compiler suggests). Run `tsc` and reload:

```
Balance: 148 DH
Premium: true
Fees paid: 2 DH
```

### Task 2 — Where is `'use strict'`?

1. Open `dist/app.js`. Its first line is `"use strict";`, but `src/app.ts` doesn't have it. Write which `tsconfig.json` option adds it (look at the table of the options `strict` turns on).
2. Add `'use strict';` on the line **right after** `let balance = 100;` (the wrong place, like Task 2 of the JS part). Run `tsc` and look at `dist/app.js`: where is your line? Is the file still in strict mode? Write why.
3. Remove your line. Answer: why don't you need to write `'use strict';` in a `.ts` file compiled with this `tsconfig.json`?

### Task 3 — The reserved words

1. Under `// TODO Task 3`, add the 3 lines of the JS part **all at once**:

```ts
const interface = 'dark';
const private = true;
const package = 'gold';
```

2. Run `tsc`. Write how many errors you get, their code and their message. In the browser, the first of these lines stopped the whole file: compare.
3. TypeScript uses **two** of these 3 words as its own keywords. Write which ones, and what each one does.
4. Rename them to `theme`, `isPrivate` and `plan`, and log:

```
Settings: dark theme · private: true · gold plan
```

### Task 4 — Types catch more than names

Strict mode only catches names that were never declared. TypeScript also checks what you put **in** a variable.

1. Hover over `isPremium`, `NORMAL_FEE` and `fee` where they are declared (at the top of the file, and `let fee = NORMAL_FEE;`). Write the 3 types. Why is `NORMAL_FEE` not just `number`, while `fee`, which gets the same value, is?
2. Add `isPremium = 'yes';` at the end of the file. Run `tsc`, write the error, then delete the line.
3. In the JS part you tested the wallet with a deposit of `10`. Add `deposit = 10;` at the end of the file. Run `tsc`, write the error, then delete the line. How do you test a deposit of `10`, then?

### Task 5 — Show the wallet

1. Under `// TODO Task 5`, select `.balance`, `.fees` and `.premium-badge` with `document.querySelector`, with the element type between `< >`, and **no** `!` yet. Set the `textContent` of the balance. Run `tsc` and write the error (code + message).
2. Add `!` at the end of the 3 `querySelector` calls. Write in a comment what `!` promises.
3. Fill the page:
   - `.balance` gets `148 DH`
   - `.fees` gets `Fees paid: 2 DH`
   - `.premium-badge` loses `hidden` only when the user is premium (one `classList.toggle` with 2 arguments)
4. Change `'.balance'` to `'.balanse'` (a typo) once. `tsc` says nothing: run it, reload, and write the red error of the console. Answer: who was wrong, TypeScript or you? Then undo the typo.
5. Test: change the **declaration** of `deposit` to `10`. The page shows `105 DH`, no badge, `Fees paid: 5 DH`. Set it back to `50`.

## Rules

- Fix each typo by changing **only** the wrong name.
- No `any`. Don't change `tsconfig.json` (except in the bonus).
- No type annotations on the variables: TypeScript infers them. Only the element types in `querySelector<…>`.
- Every value on the page comes from the variables.
- Show or hide the badge only with `classList`.

## Expected result

`tsc` prints nothing (0 errors). **Console:**

```
Balance: 148 DH
Premium: true
Fees paid: 2 DH
Settings: dark theme · private: true · gold plan
```

**Page:** `148 DH`, the **PREMIUM** badge, and `Fees paid: 2 DH`. With `deposit` = `10`: `105 DH`, no badge, `Fees paid: 5 DH`.

## Done when

- [ ] Task 1: both errors written down (place, code, message), the `dist/` answer, the JS-vs-TS answer, and the typos fixed
- [ ] Task 2: the option found, the misplaced `'use strict'` explained, and the "why" answer
- [ ] Task 3: the reserved-word errors written down, the 2 TypeScript keywords, and the 3 renamed settings
- [ ] Task 4: the 3 hover types, and the 2 errors written down
- [ ] Task 5: the "possibly null" error, what `!` promises, the page, and the `.balanse` error
- [ ] Rules: only the typos changed, no `any`, `tsc` gives 0 errors

## Bonus (optional)

1. In `tsconfig.json`, add `"alwaysStrict": false` inside `compilerOptions` and run `tsc`. Write what tsc 7 says. Remove the line.
2. In the JS part's bonus, the typo became `window.isPremuim`. Add `window.isPremuim = true;` at the end of `app.ts`, run `tsc`, and write the error. Then try `console.log(window.isPremium);` (the right name): it's an error too. Why? (A `let` at the top level of a script doesn't become a property of `window`, and TypeScript knows that.) Delete both lines.

## Hints

<details><summary>Task 1</summary>

`TS2552` means "I don't know this name, but I know one that looks like it". TypeScript reads the **whole file** before anything runs, so it can list every error at once. With `"noEmitOnError": true`, a run with errors writes nothing ([TS_S03 §5](../../../../../ts/md/TS_S03.md#5-emit-the-output-files)).

</details>

<details><summary>Task 2</summary>

`alwaysStrict` is in the table of [TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on). A directive only works as the **first** statement of the file ([JS S03 §1](../../../../md/JS_S03.md#1-strict-mode)). Which `"use strict"` is the first statement of `dist/app.js`?

</details>

<details><summary>Task 3</summary>

With `strict` on, TypeScript reads the `.ts` file in strict mode. One keyword makes a property usable only inside its class ([TS_S06 §4](../../../../../ts/md/TS_S06.md#4-public--private)), the other one describes the shape of an object ([TS_S06 §10](../../../../../ts/md/TS_S06.md#10-what-are-interfaces)). JavaScript itself still doesn't use them: it got `#` for private fields instead.

</details>

<details><summary>Task 4</summary>

A `const` can never get another value, so its type can be the value itself ([TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let)). A `let` can change later, so TypeScript gives it the general type. For `deposit = 10`: [TS_S05 §2](../../../../../ts/md/TS_S05.md#const-the-value-cant-be-changed), the error TypeScript gives **before** the browser's `TypeError`.

</details>

<details><summary>Task 5</summary>

`querySelector` returns `null` when nothing matches ([TS_S02 §11](../../../../../ts/md/TS_S02.md#inferred-null-the-form-example)). `document.querySelector<HTMLParagraphElement>('.balance')!`: the type between `< >` says which element it is, and `!` says "never `null`" ([TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project), the `main.ts` part). TypeScript doesn't read `index.html`, so it can't check your selectors. `classList.toggle('hidden', !isPremium)` adds the class when the second argument is `true` and removes it when it's `false`.

</details>
