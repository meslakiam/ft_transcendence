# 08.07 TS — The Disappearing Cart, Caught by the Compiler

> **TS part of:** [08.07 — Hoisting in Practice](../exercise.md) (the same startup code with its bug; do the JS part first)
> **Main topic:** the 3 silent hoisting bugs of the JS part are **3 compile errors** in TypeScript (`TS2454`), `const` turns them into `TS2448`, and TypeScript's type of `window` knows which names your `var`s add and which names the browser already owns (`name`, `top`, `status`) — [TS_S05.md §2](../../../../../ts/md/TS_S05.md#2-let--const), [TS_S05.md §7](../../../../../ts/md/TS_S05.md#name-clashes)
> **Also uses:** `void` (TS_S02 §10), the global scope of scripts (TS_S02 §1), hoisting (JS S08 §6–7)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part, the startup script greeted `undefined` and emptied the cart, with no error, and you had to reason with the hoisting table to understand why. Here you give the same code to the compiler: it points at the 3 bad lines at once, before the page loads. Then you fix the file with the lesson's best practices, and see that TypeScript also knows what a top-level `var` does to `window`, and which names the browser already uses. You train letting the compiler do the hoisting reasoning for you.

## Revise first (10 min)

- [TS_S05 §2 `let` & `const`](../../../../../ts/md/TS_S05.md#2-let--const): `TS2454`, `var` vs block scope.
- [TS_S05 §7 Name clashes](../../../../../ts/md/TS_S05.md#name-clashes): the global `name`.
- [TS_S02 §1 The warning](../../../../../ts/md/TS_S02.md#1-setup-running-the-code-with-nodejs): scripts share one global scope.
- [JS S08 §7 Hoisting in Practice](../../../../md/JS_S08.md#7-hoisting-in-practice).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the shop's startup code of the JS part, **commented out** (so the file compiles), and the `// TODO` markers with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_07-hoisting-practice/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The compiler reads the bug

1. Remove the `//` in front of the 9 code lines of the startup code. Run `tsc` and write the 3 errors.
2. Match each error with the symptom of the JS part: the `undefined` name, the cleared cart, `showBadge is not a function`.
3. Answer: `clearCart()` is also called above its line. Why is there no error for it?
4. Is there a `dist/app.js` with this bug in it? Why not?

### Task 2 — `const` instead of `var`

Change the 3 `var` to `const`, without moving any line. Run `tsc` and write the errors. Answer: what's the difference between what `TS2454` says and what `TS2448` says? Which one is the TDZ?

### Task 3 — Fix it with the best practices

Like the JS part: the 2 `const` variables first, then the functions (`showBadge` becomes a function declaration with the return type `void`), then the code that uses them. Run `tsc` (0 errors) and reload:

```
Welcome back, Imane!
🛒 3 items
```

Change `itemsInCart` to `0`: `🗑️ Cart cleared!` shows up, and is correct. Put `3` back.

### Task 4 — `var` and `window`

1. Change `userName` back to `var` for a moment, and add `console.log(window.userName);`. Run `tsc`: no error. Reload: what does it log?
2. Change it to `const` again: write the error. Answer: how does TypeScript know that a top-level `var` becomes a property of `window`, but a `const` doesn't?
3. Remove the test line.

### Task 5 — The `name` trap, before it happens

At the end of the file, add these lines **one at a time**, run `tsc`, write the error, then remove it:

```ts
var name = 42;
let name = 42;
var top = 'hello';
```

Answer in a comment: in the JS part, `var name = 42` silently became the string `'42'`, and `var top = 'hello'` silently did nothing. What does TypeScript know about these names? Which simple fix makes all 3 lines valid?

## Rules

- Task 2: only `var` → `const`, no moved lines.
- Task 3: `const` / `let` only, declarations before use, functions declared before they are called. No `any`.
- The final file compiles and prints the 2 lines of Task 3.

## Expected result

`tsc` prints nothing. **Console:**

```
Welcome back, Imane!
🛒 3 items
```

The errors you wrote down: 3 × `TS2454` (Task 1), `TS2448` + `TS2454` (Task 2), `TS2339` (Task 4), and `TS2451` / `TS2451` / `TS2403` (Task 5).

## Done when

- [ ] Task 1: the 3 errors matched with the 3 JS symptoms, the `clearCart` answer, and the `dist/` answer
- [ ] Task 2: `TS2454` vs `TS2448` explained
- [ ] Task 3: the reorganized file prints the 2 right lines
- [ ] Task 4: `window.userName` with `var` vs `const`
- [ ] Task 5: the 3 errors, and what TypeScript knows about `name` and `top`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, look for more names the browser already has: write `let status = 'open';` and `let length = 3;` at the top level, one at a time, and run `tsc`. Which ones are taken? Where does TypeScript get this list from (which `tsconfig.json` option)?

## Hints

<details><summary>Task 1</summary>

`TS2454` = "this variable exists here (hoisted), but no value was given to it yet": that's the `undefined` of `var`. A function declaration is hoisted **with** its body, so calling it early is fine ([JS S08 §6](../../../../md/JS_S08.md#6-hoisting--the-tdz), the table). With `noEmitOnError`, a file with errors is never written.

</details>

<details><summary>Task 2</summary>

`TS2448` = "used before its declaration": a `let` / `const` name is unusable before its line. That rule **is** the TDZ.

</details>

<details><summary>Task 4</summary>

TypeScript's type of `window` (`Window & typeof globalThis`) includes your top-level `var`s, like the browser does. `let` and `const` live in a separate global scope, not on `window`.

</details>

<details><summary>Task 5</summary>

TypeScript's DOM types (`lib: ["dom"]`) declare the browser's own globals: `name` as a constant, `top` as a window. Your file is a script, so it shares that global scope ([TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes), the note). A different name, like `userName`, avoids it.

</details>
