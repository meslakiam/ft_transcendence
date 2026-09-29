# 10.09 — IIFE: Private scopes

> **Main topic:** the Immediately Invoked Function Expression `(function () { … })();`: code that runs once, in its own private scope; the arrow version; and the modern alternative with a block `{ }` for `let` / `const` — [JS_S10.md §9](../../../md/JS_S10.md#9-iife)
> **Also uses:** scope (S08 §4), classic scripts sharing one global scope (S13 §18), closures (S10 §10), the module pattern (S17 §5)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console

## Goal

A page loads a tracking snippet and then the app, 2 classic scripts that share **one** global scope. When the app declares its own `visits`, the whole app crashes. You fix it the way libraries did before modules: wrap the snippet in an IIFE so its variables become private. Then you use IIFEs for run-once code and to expose only a small public API.

## Revise first (10 min)

- [S10 §9 IIFE](../../../md/JS_S10.md#9-iife): the syntax, "why?", and the block alternative.
- [S08 §4](../../../md/JS_S08.md#4-scope--the-scope-chain): function scope.

## Starting point

- `analytics.js`: a tracking snippet with top-level `sessionId`, `visits` and `trackPage` (given; you'll wrap it in Task 2).
- `script.js`: the app, with 2 commented-out lines for Task 1 and one `// TODO Task N` marker per task.
- `index.html`: loads `analytics.js`, then `script.js`, both with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — The crash

Uncomment the 2 lines under `// TODO Task 1` and reload. The app doesn't run at all. Write the error in a comment, and explain why a variable in **another file** matters.

### Task 2 — Wrap the snippet

Wrap the whole content of `analytics.js` in an IIFE (don't change the lines inside). Reload:

```
[analytics] S-4821 viewed home (1)
Your visits this week: 3
```

In the console, type `typeof sessionId` and `typeof trackPage`: both are `'undefined'` now. Write in a comment what happened to them.

### Task 3 — Run once at startup

In `script.js`, write an **arrow** IIFE that logs `🚀 App started` (before the visits line). Write in a comment why the `( )` around the function are needed: what does JavaScript think `function () {}()` is?

```
[analytics] S-4821 viewed home (1)
🚀 App started
Your visits this week: 3
```

### Task 4 — An IIFE that returns an object

Create `cart` with an IIFE that:
- keeps a **private** `let items = [];`
- returns an object with 2 methods: `add(name)` (pushes and logs `🛒 <name> added (<count>)`), and `count()` (returns the number of items)

```
🛒 Mint tea added (1)
🛒 Honey added (2)
Items: 2 · cart.items: undefined
```

Nobody outside can change `items` directly. Write in a comment how `add` can still reach it after the IIFE has finished (S10 §10).

### Task 5 — A block instead of an IIFE

Write a block `{ }` with `const secretCode = 'A-12';` and `var leak = 'oops';` inside. After the block, log `typeof secretCode` and `leak`:

```
secretCode outside: undefined · leak outside: oops
```

When is a block enough, and when do you still need a function scope?

## Rules

- Don't rename the app's `visits` to avoid the clash: fix it with a private scope.
- The lines inside the IIFE in `analytics.js` stay the same.
- `items` in Task 4 is never reachable from outside.

## Expected result

```
[analytics] S-4821 viewed home (1)
🚀 App started
Your visits this week: 3
🛒 Mint tea added (1)
🛒 Honey added (2)
Items: 2 · cart.items: undefined
secretCode outside: undefined · leak outside: oops
```

The Task 1 error: `SyntaxError: Identifier 'visits' has already been declared`.

## Done when

- [ ] Task 1: the clash explained
- [ ] Task 2: the snippet wrapped, its names private
- [ ] Task 3: an arrow IIFE, and why the `( )`
- [ ] Task 4: a private variable with a public API
- [ ] Task 5: a block for privacy, and the `var` leak

## Bonus (optional)

Change `index.html` to load both files with `type="module"` instead of `defer`, and remove the IIFE from `analytics.js`. Does the clash come back? Why not? (S17 §2: each module has its own scope.)

## Hints

<details><summary>Task 1</summary>

Classic scripts (no `type="module"`) all put their top-level `let` / `const` in the **same** global scope. Declaring `visits` twice in that scope is a `SyntaxError`, found before `script.js` runs any line.

</details>

<details><summary>Task 2</summary>

`(function () { … all the lines … })();`: every name declared inside now lives in the function's scope, which exists only while it runs.

</details>

<details><summary>Task 3</summary>

A line that starts with `function` is read as a function **declaration**, which needs a name and can't be called right away. The `( )` make it an **expression**.

</details>

<details><summary>Task 4</summary>

Store the **result** of the IIFE in `cart`: the IIFE declares `items`, then returns an object literal whose 2 methods use `items`. The methods were created inside the IIFE, so they keep access to `items` (a closure).

</details>
