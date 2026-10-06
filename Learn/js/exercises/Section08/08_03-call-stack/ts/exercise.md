# 08.03 TS — Typed Calls on the Call Stack: Checkout call stack, typed

> **TS part of:** [08.03 — Execution Contexts & the Call Stack](../exercise.md) (the same checkout; do the JS part first)
> **Main topic:** every call is checked against the function's type **before** it can land on the call stack; `this` and `arguments` are checked too; you debug the TypeScript file itself thanks to **source maps**; and a caught error is `unknown` — [TS_S03.md §5](../../../../../ts/md/TS_S03.md#5-emit-the-output-files), [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on)
> **Also uses:** object type aliases (TS_S02 §9), return types (TS_S02 §10), `unknown` (TS_S02 §13), `instanceof` (TS_S07 §5), `'  '.repeat()` (JS S09 §22)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + DevTools **Sources** tab

## Goal

The checkout of the JS part is already typed in `src/app.ts`: 5 small functions with typed parameters and return types. You draw and trace the call stack again, then debug it in DevTools: thanks to `sourceMap`, the breakpoint is in your **TypeScript** file. You find out which of the JS part's experiments TypeScript refuses before anything runs (an extra argument, `arguments` in an arrow, `this` in a plain function), and which one it can't see (endless recursion). Last, the `RangeError` you catch arrives as `unknown`. You train reading the stack with the types next to it.

## Revise first (10 min)

- [JS S08 §3 Execution Contexts & the Call Stack](../../../../md/JS_S08.md#3-execution-contexts--the-call-stack).
- [TS_S03 §5 Emit](../../../../../ts/md/TS_S03.md#5-emit-the-output-files): `sourceMap`.
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `noImplicitThis`, `useUnknownInCatchVariables`.
- [TS_S07 §5 `instanceof`](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`, `sourceMap`).
- `src/app.ts`: the **given, working** checkout of the JS part, typed: `type Item`, `checkout` → `calcSubtotal` → `lineTotal` (twice), then `addTax` → `round`. It prints `Total to pay: 228 DH`. One `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_03-call-stack/ts
tsc            # src/app.ts → dist/app.js + dist/app.js.map
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Draw it first

1. Like the JS part, write the call stack over time in a comment, and count the execution contexts.
2. In `calcSubtotal`, change `lineTotal(cart[i])` to `lineTotal(cart)` once, and run `tsc`: write the error. In plain JavaScript, this call would have landed on the stack: what would `lineTotal` have returned? Undo.

### Task 2 — Make the stack visible

Write `enter(name: string): void` and `leave(name: string): void` like the JS part (one `let depth = 0;`, 2 spaces per level), and call them in the 5 functions. The console shows the trace of the JS part (see **Expected result**).

### Task 3 — The real call stack, in your TypeScript

1. Open DevTools → **Sources**. Find `src/app.ts` in the file tree (not only `dist/app.js`), open it, and put a breakpoint on the `return` line of `round`. Reload. (If `app.ts` doesn't show up, open the page with Live Server.)
2. Write in the comments: which file did the debugger stop in? Which `tsconfig.json` option makes that possible? Then the Call Stack panel, top to bottom, and the Scope panel (Local, then Script / Global).
3. In `tsconfig.json`, set `"sourceMap": false`, delete the `dist/` folder, run `tsc` and reload: can you still find `app.ts` in Sources? Set it back to `true` and run `tsc` again.

### Task 4 — Inside an execution context

Try the experiments of the JS part, one at a time. Run `tsc` and write each error, then undo:
1. log `arguments.length` inside `checkout`, and call `checkout(cart, 'extra', 42)`
2. turn `lineTotal` into an arrow function, and log `arguments` inside it
3. log `this` inside `round`

Answer in a comment: in the JS part these 3 tests **ran**. Which strict option is behind the third error?

### Task 5 — Overflow the stack

1. Write `countdown(n: number): void` with **no** stop condition, and call `countdown(3)`. Run `tsc`: what does it say? Reload: write the console error. Why can't TypeScript see it?
2. Fix it: stop at `0` (`Liftoff 🚀`).
3. Write `dive(n: number): void` and `let maxDepth = 0;` like the JS part. In `try { dive(1); } catch (e) { … }`, log `` `${e.name}: ${e.message} after ${maxDepth} calls` `` first: write the errors. Hover over `e`.
4. Narrow it with `if (e instanceof RangeError)` and log the line:

```
RangeError: Maximum call stack size exceeded after 10455 calls
```

(Your number will differ.)

## Rules

- Don't change what the 5 given functions compute: only add `enter` / `leave` (and the `const` before `return`).
- No `any`, no `as` on the caught error: narrow it.
- `countdown` is recursive: no loop.
- `sourceMap` is back to `true` at the end.

## Expected result

`tsc` prints nothing. **Console:**

```
→ checkout
  → calcSubtotal
    → lineTotal
    ← lineTotal
    → lineTotal
    ← lineTotal
  ← calcSubtotal
  → addTax
    → round
    ← round
  ← addTax
← checkout
Total to pay: 228 DH
3
2
1
Liftoff 🚀
RangeError: Maximum call stack size exceeded after … calls
```

## Done when

- [ ] Task 1: the stack drawn, the ECs counted, and the `lineTotal(cart)` error
- [ ] Task 2: the indented trace
- [ ] Task 3: the debugger in `app.ts`, the option behind it, and the 2 panels
- [ ] Task 4: the 3 errors, and the strict option behind `this`
- [ ] Task 5: the endless recursion TypeScript can't see, the countdown, the `unknown` error, and the `instanceof` fix
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, make `calcSubtotal` recursive (the first line + the subtotal of the rest, with `cart.slice(1)`). Give it a return type first and remove the stop condition once: does `tsc` complain? Hover over `cart[0]` when the cart is empty: what does TypeScript say it is, and what is it really?

## Hints

<details><summary>Task 1</summary>

`lineTotal` takes an `Item`, and `cart` is an `Item[]`: TypeScript checks every argument against the parameter's type. In JavaScript, `cart.price` is `undefined`, and `undefined * undefined` is `NaN`.

</details>

<details><summary>Task 3</summary>

A source map links each line of `dist/app.js` to the line of `src/app.ts` it came from, so DevTools can show (and stop in) the original file ([TS_S03 §5](../../../../../ts/md/TS_S03.md#5-emit-the-output-files)).

</details>

<details><summary>Task 4</summary>

TypeScript counts the arguments of every call. An arrow function has no `arguments`, so the name doesn't exist inside it. A plain function's `this` has no type: with `strict`, that's an error ([TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), the table).

</details>

<details><summary>Task 5</summary>

`countdown(n - 1)` is a valid call with a number: TypeScript doesn't run your code, so it can't count how deep it goes. Anything can be thrown in JavaScript, so `catch (e)` gives an `unknown` (`useUnknownInCatchVariables`). `RangeError` is a class, so `instanceof` narrows `e` ([TS_S07 §5](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof)).

</details>
