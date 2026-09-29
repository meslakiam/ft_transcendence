# 08.02 — The JavaScript Engine & Runtime: Engine vs runtime

> **Main topic:** the engine (call stack + heap), the JIT steps (parse → compile → execute → optimize), and the runtime around the engine (Web APIs or Node APIs, callback queue, event loop) — [JS_S08.md §2](../../../md/JS_S08.md#2-the-javascript-engine--runtime)
> **Also uses:** `typeof` (S02 §5), bracket notation (S03 §12), `setTimeout` (S12 §11), numeric separators (S12 §4)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console, **and** `node script.js` in a terminal

## Goal

Chrome and Node.js run the **same** engine, V8. So why does `document` work in one and not the other? You run one file in both places to separate what belongs to JavaScript from what the runtime adds. You also see the parsing step catch an error before any line runs, the callback queue wait for the stack to be empty, and the JIT make a function faster while it runs.

## Revise first (10 min)

- [S08 §2 The JavaScript Engine & Runtime](../../../md/JS_S08.md#2-the-javascript-engine--runtime): the table, the 4 JIT steps, the runtime in the browser and in Node.
- [S08 deep dive §9](../../../md/JS_S08_AST_to_Machine_Code.md#9-how-v8-really-does-it): how V8 really does it (Ignition, TurboFan).

## Starting point

- `script.js`: a first log, 2 commented-out broken lines (Task 1), the `names` array (Task 2), and `// TODO` markers.
- `index.html` / `style.css`: a simple page. Everything happens in the console.

To run it in Node: open a terminal in this folder and type `node script.js`.

## Tasks

### Task 1 — Parse first, run after

1. Remove the `//` of `const broken = ;` only, and reload. Write in a comment: does `Line 1 runs` appear? What is the error type? Put the `//` back.
2. Remove the `//` of `null.toString();` only, and reload. Does `Line 1 runs` appear now? What is the error type? Put the `//` back.
3. Explain the difference with the 4 JIT steps: at which step is each error found?

### Task 2 — Engine or runtime?

For each name in `names`, log its type, like `document: object`. Read it from the **global object** with brackets: `globalThis[name]` (`globalThis` is the global object in every runtime: `window` in the browser, `global` in Node).

Run it in the browser **and** in Node, and fill this table in a comment:

| Name | Browser | Node | Part of JS itself, or given by the runtime? |
|---|---|---|---|
| `console` | | | |
| … | | | |

Then answer: 4 names exist in **both** runtimes but are **not** part of the JavaScript language (the ECMAScript standard). Which ones? (Hint: who does the waiting, the printing, the network?)

### Task 3 — The callback queue

Log these, in this order in your code:
1. `A: sync start`
2. a `setTimeout` of **0 ms** that logs `C: timer callback`
3. a `for` loop that counts to 100 000 000 (it takes a moment), then `B: sync end after the loop`

```
A: sync start
B: sync end after the loop
C: timer callback
```

Write in a comment the path of the timer callback: who counts the 0 ms, where the callback waits, and who moves it to the call stack, and **when**.

### Task 4 — Watch the JIT warm up

Write `sumSquares(n)`: it adds `i * i` for `i` from `0` to `n - 1` with a `for` loop, and returns the sum.

Run `sumSquares(1_000_000)` **8 times** in a loop, and measure each run with `performance.now()` (it returns a time in milliseconds, with decimals). Log each run:

```
Run 1: 5.21 ms
Run 2: 3.87 ms
…
Run 8: 0.94 ms
```

(Your numbers will differ.) Run it in Node too. Write in a comment what trend you see, and which JIT step explains it.

## Rules

- `names` is looped over: no 11 copy-pasted `console.log` lines.
- Task 1: one broken line at a time.
- Times are shown with 2 decimals.

## Expected result

**Browser console:**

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
B: sync end after the loop
Run 1: … ms
…
Run 8: … ms
C: timer callback
```

**Node** (`node script.js`): the same, except `document`, `window`, `alert` and `localStorage` are `undefined`, and `process` is `object`.

Look at where `C: timer callback` ends up: after **all** the synchronous code of the file, even after Task 4.

## Done when

- [ ] Task 1: the 2 errors, and at which step each is found
- [ ] Task 2: the table for both runtimes, and the 4 "runtime, not language" names
- [ ] Task 3: `C` after `B`, and the path of the callback
- [ ] Task 4: 8 timed runs in both runtimes, and the trend explained

## Bonus (optional)

See V8's **bytecode** for your function: `node --print-bytecode --print-bytecode-filter=sumSquares script.js`. Find the loop in it (look for `JumpLoop`). This is what Ignition, the interpreter, runs before TurboFan compiles the hot function to machine code (deep dive §9).

## Hints

<details><summary>Task 1</summary>

A `SyntaxError` is found while **parsing**: the engine can't build the AST, so it never compiles or runs the file. A `TypeError` happens while **executing**: the lines before it already ran.

</details>

<details><summary>Task 2</summary>

`for (const name of names) console.log(`${name}: ${typeof globalThis[name]}`);` (`for-of`, S09 §9). The ECMAScript standard defines things like `Math`, `JSON`, `Promise`, `Array`. Timers, the console, `fetch`, the DOM are host APIs, even when both hosts have them.

</details>

<details><summary>Task 3</summary>

The timer lives in the Web APIs (or Node's APIs). After 0 ms, the callback goes to the callback queue. The event loop moves it to the call stack only when the stack is **empty**, so after the loop and every other synchronous line.

</details>

<details><summary>Task 4</summary>

`const start = performance.now(); sumSquares(1_000_000); const ms = performance.now() - start;`. The first runs use unoptimized code; the engine notices the function is "hot" and swaps in optimized machine code **during** execution.

</details>
