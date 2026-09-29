# 08.03 — Execution Contexts & the Call Stack: Checkout call stack

> **Main topic:** the global execution context, one new execution context per function **call**, what's inside one (variable environment, scope chain, `this`), and the call stack that piles them up — [JS_S08.md §3](../../../md/JS_S08.md#3-execution-contexts--the-call-stack)
> **Also uses:** functions calling functions (S03 §5), `'  '.repeat()` (S09 §22), DevTools debugger, recursion
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + DevTools **Sources** tab

## Goal

A checkout computes a cart total through 5 small functions that call each other. You draw the call stack by hand, then make it **visible** in the console with indented logs, check it against the real one in the DevTools debugger, look inside an execution context, and finally break the stack on purpose.

## Revise first (10 min)

- [S08 §3 Execution Contexts & the Call Stack](../../../md/JS_S08.md#3-execution-contexts--the-call-stack): the flow, what's inside an EC, the ⚠️ about arrows, and the stack over time.

## Starting point

- `script.js`: **given, working code**: `checkout` → `calcSubtotal` → `lineTotal` (twice), then `addTax` → `round`. It prints `Total to pay: 228 DH`. Below it, one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Draw it first

Without running anything, write in a comment the call stack **over time**, one snapshot per change, from the first call to the end, like the lesson:

```
[Global] → [Global, checkout] → …
```

Then answer: how many execution contexts are created in total (count the global one)? Which function gets **2** execution contexts, and why?

### Task 2 — Make the stack visible

Add 2 helpers at the top of the file:
- `enter(name)` logs `→ <name>`, indented by 2 spaces per level, then adds 1 to a `depth` counter
- `leave(name)` removes 1 from `depth`, then logs `← <name>` with the same indentation

Call `enter` at the start of each of the 5 functions, and `leave` right **before** each `return` (store the result in a `const` first). The console now shows the shape of the stack:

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
```

Compare it with your Task 1 drawing.

### Task 3 — The real call stack

1. Open DevTools → **Sources**, open `script.js`, and click the line number of the `return` in `round` to add a breakpoint. Reload.
2. The code stops. Look at the **Call Stack** panel on the right. Write in a comment the list you see, top to bottom.
3. Look at the **Scope** panel: which variables are in **Local**, which are in **Script** / **Global**?
4. Remove the breakpoint. Add `console.trace('in round');` inside `round` and reload: it prints the same stack in the console. Remove it after.

### Task 4 — Inside an execution context

Answer in comments, for the **second** call of `lineTotal`:
1. its **variable environment**: which names, which values?
2. its **scope chain**: which outer variables can it reach?
3. its **`this`** (strict mode, simple call)?

Then 2 tests:
- log `arguments.length` inside `checkout`, then call `checkout(cart, 'extra', 42)` once: what do you see?
- turn `lineTotal` into an arrow function **for a moment**, and log `arguments` inside it. Write the error. Put it back.

### Task 5 — Overflow the stack

1. Write `countdown(n)`: it logs `n`, then calls `countdown(n - 1)`, with **no** stop condition. Call `countdown(3)`. Write the error in a comment, and why it happens.
2. Fix it: stop at `0` (log `Liftoff 🚀`). `countdown(3)` → `3 2 1 Liftoff 🚀` (one per line).
3. How deep can the stack go? Write `dive(n)`: it saves `n` in an outer variable `maxDepth`, then calls `dive(n + 1)` forever. Call `dive(1)` inside `try { … } catch (e) { … }` (S16 §18: `catch` receives the error) and log:

```
RangeError: Maximum call stack size exceeded after 10455 calls
```

(Your number will differ.)

## Rules

- Don't change what the 5 given functions compute: only add `enter` / `leave` (and the `const` before `return`).
- One `depth` variable, changed only by `enter` and `leave`.
- `countdown` is recursive: no loop.

## Expected result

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

(Plus your Task 4 tests while you do them.)

## Done when

- [ ] Task 1: the stack drawn, 7 ECs counted, and why `lineTotal` has 2
- [ ] Task 2: the indented trace
- [ ] Task 3: the Call Stack and Scope panels written down
- [ ] Task 4: variable environment, scope chain, `this`, and the 2 `arguments` tests
- [ ] Task 5: the overflow error, the fixed countdown, and the max depth

## Bonus (optional)

Make `calcSubtotal` recursive too (no loop): the subtotal of a cart = the first line + the subtotal of the rest. How does the trace of Task 2 change? With a cart of 20 000 items, what would happen?

## Hints

<details><summary>Task 1</summary>

One EC per **call**, not per function: a function called twice gets 2 ECs, one after the other. The global EC stays at the bottom the whole time.

</details>

<details><summary>Task 2</summary>

`'  '.repeat(depth)` gives `depth` × 2 spaces. In `enter`, log **then** add 1; in `leave`, remove 1 **then** log, so both arrows of one call have the same indent.

</details>

<details><summary>Task 4</summary>

A simple function call in strict mode gets `this = undefined` ([S08 §8](../../../md/JS_S08.md#8-the-this-keyword)). Arrow functions have no `arguments` and no own `this`.

</details>

<details><summary>Task 5</summary>

Every call adds an EC to the stack, and nothing ever pops. The stack has a size limit, so the engine throws a `RangeError`.

</details>
