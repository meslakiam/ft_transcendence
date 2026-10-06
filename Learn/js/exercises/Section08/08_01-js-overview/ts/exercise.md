# 08.01 TS — Static Types on a Dynamic Language: One thread lab, typed

> **TS part of:** [08.01 — High-Level Overview of JavaScript](../exercise.md) (the same lab page; do the JS part first)
> **Main topic:** JavaScript is **dynamic**, TypeScript adds **static** types that only exist before the code runs; first-class functions get **function types**; and "compiled" means 2 different things: `tsc` (TypeScript → JavaScript) and the engine's JIT (JavaScript → machine code) — [TS_S01.md §1](../../../../../ts/md/TS_S01.md#1-what-is-typescript), [TS_S01.md §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling)
> **Also uses:** union types (TS_S02 §5), function types (TS_S02 §10), `Array<T>` (TS_S08 §2), typed DOM elements (TS_S15 §5), the JS engine (JS S08 §1–2)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

The JS part proved each word of the "monster definition" of JavaScript. Here you add TypeScript to the picture. "Dynamic" meets "static": the same 3 values don't fit in one variable anymore, until you say so with a union type. First-class functions get types that describe what they take and return. And you sort out the word "compiled": your `tsc` and the engine's JIT are 2 different compilers, at 2 different times. You train placing TypeScript correctly in how JavaScript works.

## Revise first (10 min)

- [TS_S01 §1 What Is TypeScript?](../../../../../ts/md/TS_S01.md#1-what-is-typescript): strict and **static** typing.
- [TS_S01 §3 Compiling](../../../../../ts/md/TS_S01.md#compiling-a-file): what changes in the `.js` file.
- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types).
- [JS S08 §1 High-Level Overview](../../../../md/JS_S08.md#1-high-level-overview-of-javascript) and [§2 The JavaScript Engine & Runtime](../../../../md/JS_S08.md#2-the-javascript-engine--runtime): the JIT steps.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per word of the definition, with blanks for your answers.
- `index.html`: the lab page of the JS part (`../style.css`): `.count`, `.btn-plus`, `.btn-heavy`, `.btn-timer` and `.status`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_01-js-overview/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Dynamic, and static

1. Write `let value = 42;`, then `value = 'forty-two';`. Run `tsc` and write the error.
2. Give `value` a union type that accepts the 3 values (`number | string | boolean`). Like the JS part, after each value log the value and its `typeof`:

```
42 number
forty-two string
true boolean
```

3. Answer in a comment: in JavaScript, which one has the type, the variable or the value? In TypeScript? Look at `dist/app.js`: is your union type still there when the code runs?

### Task 2 — First-class functions, typed

1. **Store**: `const double` with a function type on the constant (`(n: number) => number`), and an arrow with no types inside.
2. **Pass**: `applyTwice(fn, x)`, where `fn` has the type `(x: number) => number`. Pass it a function that takes a **string** once: write the error.
3. **Return**: `makeGreeter(greeting: string)` returns an arrow that takes a `name` and returns `'<greeting>, <name>!'`. Hover over `makeGreeter` and write its type: find the 2 arrows in it.

```
Double of 5: 10
Twice double 3: 12
Salam, Nora!
```

### Task 3 — Prototype-based

Create `const tags = ['js', 'dom'];` and log the 2 lines of the JS part. Hover over `tags.push`: where does TypeScript say the method comes from?

```
push comes from Array.prototype: true
tags has its own push: false
```

### Task 4 — Single-threaded

Build the counter and the **blocking** heavy task of the JS part (`.btn-plus`, `.btn-heavy`, a busy loop on `Date.now()` for 3000 ms), with typed elements and a typed `count`. Click **Heavy task**, then **+1** five times.

Answer in a comment: does TypeScript change anything about the frozen page? Compare the busy loop in `src/app.ts` and in `dist/app.js`.

### Task 5 — Non-blocking event loop

1. `.btn-timer`: `Timer task waiting…`, then `Timer task done` 3 seconds later, with `setTimeout`. Store what `setTimeout` returns in a `const`, and hover over it.
2. Log `Step 1`, a 0 ms timer with `Step 3 (timer, 0 ms)`, then `Step 2`, like the JS part:

```
Step 1
Step 2
Step 3 (timer, 0 ms)
```

### Task 6 — 2 compilers

Answer in the Task 6 comments:
1. `tsc` compiles **what** into **what**, and **when**? Who runs it?
2. The engine's JIT compiles **what** into **what**, and **when**?
3. Is `dist/app.js` faster than the same code written by hand in a `.js` file? Why?
4. The JS part asked for "interpreted or just-in-time compiled": with TypeScript in your project, is the answer still the same?

## Rules

- No `any`. Every function parameter has a type (on the parameter or from a function type).
- The counter's value lives in a variable, never read back from the page.
- Task 4: a real busy loop (no `setTimeout` there).

## Expected result

`tsc` prints nothing. **Console:**

```
42 number
forty-two string
true boolean
Double of 5: 10
Twice double 3: 12
Salam, Nora!
push comes from Array.prototype: true
tags has its own push: false
Step 1
Step 2
Step 3 (timer, 0 ms)
```

**Page:** the same as the JS part: **Heavy task** freezes the page for 3 s, **Timer task** doesn't.

## Done when

- [ ] Task 1: the `TS2322` error, the union type, the 3 lines, and "variable or value" in both languages
- [ ] Task 2: store, pass and return, typed; the string-function error; and the 2 arrows of the hover type
- [ ] Task 3: the 2 lines, and where `push` comes from for TypeScript
- [ ] Task 4: the frozen page, and what TypeScript changes about it
- [ ] Task 5: the non-blocking timer, its return type, and the 3 steps
- [ ] Task 6: the 4 answers about the 2 compilers
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, split the heavy task into 30 slices of 100 ms, each one started with `setTimeout(…, 0)`. Write the slice as a named arrow with a type: `const runSlice: (slicesLeft: number) => void = …`. TypeScript can't tell you whether a loop blocks the page: what in your code tells the **reader** that a function will run later?

## Hints

<details><summary>Task 1</summary>

With an initial value, TypeScript infers the type of the variable from it: `number`. In TypeScript, the **variable** gets a type too, before the code runs ([TS_S02 §3](../../../../../ts/md/TS_S02.md#3-type-inference)). After `tsc`, only JavaScript is left: values with types, variables without ([TS_S01 §3](../../../../../ts/md/TS_S01.md#compiling-a-file)).

</details>

<details><summary>Task 2</summary>

`const double: (n: number) => number = n => n * 2;` ([TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses)). The type of `makeGreeter` is "a function that takes a string and returns a function that takes a string and returns a string".

</details>

<details><summary>Task 3</summary>

`tags` is a `string[]`, which is the generic `Array<string>` ([TS_S08 §2](../../../../../ts/md/TS_S08.md#2-a-generic-type-you-already-know)): TypeScript describes the methods every array gets from `Array.prototype`.

</details>

<details><summary>Task 6</summary>

`tsc` runs once, on your machine, before anything runs: it removes the types and writes plain JavaScript ([TS_S01 §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling)). The browser never sees TypeScript: it parses and JIT-compiles `dist/app.js`, every time the page loads ([JS S08 §2](../../../../md/JS_S08.md#2-the-javascript-engine--runtime)).

</details>
