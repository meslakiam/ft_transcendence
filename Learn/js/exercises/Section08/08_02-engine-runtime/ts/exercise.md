# 08.02 TS — Which Runtime Do the Types Describe?: Engine vs runtime, typed

> **TS part of:** [08.02 — The JavaScript Engine & Runtime](../exercise.md) (the same file, run in the browser and in Node; do the JS part first)
> **Main topic:** `tsc` finds syntax **and** type errors before any engine runs the file; and `lib` is a description of **one** runtime: `"es2022"` is the language, `"dom"` adds the browser, `@types/node` would add Node — so the same types can lie when the file runs somewhere else — [TS_S03.md §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows), [TS_S03.md §11](../../../../../ts/md/TS_S03.md#11-installing-type-packages-types)
> **Also uses:** `Record` & `unknown` (TS_S02 §7, §13), function return types (TS_S02 §10), numeric separators (JS S12 §4), the engine & runtime (JS S08 §2)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console, **and** `node dist/app.js` in a terminal

## Goal

The JS part ran one file in Chrome and in Node to separate the JavaScript language from what each runtime adds. TypeScript makes the same split, before anything runs: with only `"es2022"` in `lib`, it knows the language; with `"dom"`, it also knows the browser, and nothing about Node. You find the 2 broken lines of the JS part at compile time, read what each `lib` teaches TypeScript, and catch the types saying something that is only true in the browser. You train knowing which runtime your types describe.

## Revise first (10 min)

- [TS_S03 §3 `lib`](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows): your list replaces the default.
- [TS_S03 §11 Installing Type Packages](../../../../../ts/md/TS_S03.md#11-installing-type-packages-types): why `node:fs` is unknown, and the error that says what to install.
- [TS_S02 §13 The `unknown` Type](../../../../../ts/md/TS_S02.md#13-the-unknown-type).
- [JS S08 §2 The JavaScript Engine & Runtime](../../../../md/JS_S08.md#2-the-javascript-engine--runtime).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`, `lib` `["es2022", "dom"]`). You change `lib` in Task 2, then put it back.
- `src/app.ts`: the first log, the 2 commented-out broken lines (Task 1), the `names` array (Task 2), and `// TODO` markers with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_02-engine-runtime/ts
tsc                 # src/app.ts → dist/app.js
node dist/app.js    # the same file in Node
```

Then open `index.html` and the console.

## Tasks

### Task 1 — Before any engine

1. Remove the `//` of `const broken = ;` only, and run `tsc`. Write the error (code + message). Put the `//` back.
2. Remove the `//` of `null.toString();` only, and run `tsc`. Write the error. Put the `//` back.
3. Answer in the comment: in the JS part, one error was found while the engine was **parsing**, the other while it was **running**. Which is which? When did `tsc` find them?

### Task 2 — What TypeScript knows about the runtime

1. Below `names`, write one line per name: `typeof console;`, `typeof Math;`, … (11 lines, just expressions). Run `tsc`: with `"dom"`, which name is unknown? Read the whole message.
2. Change `lib` to `["es2022"]` and run `tsc` again. Which names are still known? Those are the JavaScript **language**. Put `"dom"` back and delete the 11 lines.
3. Now the runtime test of the JS part: create `const globals: Record<string, unknown> = globalThis;` and, with a loop over `names`, log `<name>: <typeof globals[name]>`. Run it in the browser **and** in Node.
4. Fill the table in the comment: for each name, the browser result, the Node result, and where TypeScript knows it from (`es2022`, `dom`, or nowhere).

### Task 3 — The callback queue, and a type that's only true in the browser

1. Like the JS part: log `A: sync start`, start a 0 ms timer that logs `C: timer callback`, run the 100 000 000 loop, then log `B: sync end after the loop`.
2. Store what `setTimeout` returns in a `const`, hover over it, and log `` `Timer id type: ${typeof timerId}` `` right after it. Run it in the browser, then in Node. Answer in the comment: is the type TypeScript showed you true in both runtimes? Why?

### Task 4 — Watch the JIT warm up

Write `sumSquares(n: number): number` like the JS part, and time 8 runs of `sumSquares(1_000_000)` with `performance.now()` (2 decimals). Run it in both runtimes. Answer: is `dist/app.js` faster or slower than the same code written in a `.js` file? Why?

## Rules

- `names` is looped over: no 11 copy-pasted `console.log` lines (the 11 `typeof` lines of Task 2.1 are deleted after).
- No `any`. The values read from `globalThis` by name are `unknown`.
- One broken line at a time in Task 1. `lib` is back to `["es2022", "dom"]` at the end.

## Expected result

`tsc` prints nothing. **Browser console:**

```
Line 1 runs
console: object
Math: object
JSON: object
Promise: function
setTimeout: function
fetch: function
document: object
window: object
alert: function
localStorage: object
process: undefined
A: sync start
Timer id type: number
B: sync end after the loop
Run 1: … ms
…
Run 8: … ms
C: timer callback
```

**Node** (`node dist/app.js`): the same, except `document`, `window`, `alert` and `localStorage` are `undefined`, `process` is `object`, and `Timer id type: object`.

## Done when

- [ ] Task 1: `TS1109` and `TS18050`, and when the engine vs `tsc` find each one
- [ ] Task 2: the unknown name with `"dom"`, the 3 language names, the loop with `Record<string, unknown>`, and the table
- [ ] Task 3: `C` after `B`, and the timer id type that's only true in the browser
- [ ] Task 4: 8 timed runs in both runtimes, and the speed answer
- [ ] Rules: no `any`, `lib` back to normal, `tsc` gives 0 errors

## Bonus (optional)

Make TypeScript know Node too, like [TS_S03 §11](../../../../../ts/md/TS_S03.md#step-2-install-the-type-package): run `npm init -y` and `npm install --save-dev @types/node` in this `ts/` folder, and add `"types": ["node"]` to `tsconfig.json`. Write `typeof process;` again: is it known now? Hover over `setTimeout`'s return value again: what changed, and why is that a problem for code that runs in the browser? Undo it all (delete `node_modules`, `package.json`, `package-lock.json` and the `types` line).

## Hints

<details><summary>Task 1</summary>

`tsc` has its own parser and type checker: a file that can't be parsed gives a syntax error (`TS1xxx`), and using `null` as an object is a type error. Both are reported before any `.js` file is written (`noEmitOnError`).

</details>

<details><summary>Task 2</summary>

`lib` decides which built-in names exist for TypeScript ([TS_S03 §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)). The message for `process` even tells you which package would describe it. `Record<string, unknown>` says "an object with any keys, and I don't know the values": the honest type for names looked up at runtime ([TS_S02 §13](../../../../../ts/md/TS_S02.md#13-the-unknown-type)).

</details>

<details><summary>Task 3</summary>

With `"dom"`, TypeScript uses the browser's description of `setTimeout`, which returns a number. Node has its own `setTimeout`, which returns an object. TypeScript doesn't know where you'll run the file: it trusts `lib`.

</details>

<details><summary>Task 4</summary>

Compare a function in `src/app.ts` and in `dist/app.js`: only the types are gone. The engine runs and optimizes the same JavaScript either way ([JS S08 §2](../../../../md/JS_S08.md#2-the-javascript-engine--runtime)).

</details>
