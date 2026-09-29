# 17.02 — An overview of modules

> **Main topic:** a module is a reusable piece of code (usually one file) with a **public API** (its exports); the modules it imports are its **dependencies**; ES6 module vs script: top-level variables **scoped to the module**, **strict mode** by default, top-level `this` is `undefined`, imports / exports, `<script type="module">`, downloaded **asynchronously**; imports are **hoisted**: imported modules are downloaded, linked and **executed first** — [JS_S17.md §2](../../../md/JS_S17.md#2-an-overview-of-modules)
> **Also uses:** `randomInt` (S12 §2), `Array.from` (S11 §24), strict mode and `this` (S08)
> **Time:** ~30 min · **Run:** open `index.html` with **Live Server** (modules need a server) → page + console

## Goal

Put a classic script and a module side by side and see what changes. Then split a tiny dice app into 3 modules and watch the order in which they run.

## Revise first (10 min)

- [S17 §2 An Overview of Modules](../../../md/JS_S17.md#2-an-overview-of-modules): the module vs script table, and the import diagram.

## Starting point

- `index.html`: loads `legacy.js` as a **classic** script, and `script.js` as a **module**. A `.dice` paragraph shows the dice.
- `legacy.js`, `math.js` (with a private `secret`), `dom.js`, `script.js`: `// TODO` markers only.
- `style.css`: finished.

## Tasks

### Task 1 — Script vs module

In **both** `legacy.js` and `script.js`, at the top level: declare a `var` (`legacyVar` / `moduleVar`), then log 3 checks:

- is top-level `this` the `window`?
- is the code in strict mode? (Test: inside a normal function, `this` is `undefined` only in strict mode.)
- is your `var` a property of `window`?

```
legacy.js · this is window: true · strict mode: false · var on window: true
script.js · this is window: false · strict mode: true · var on window: false
```

### Task 2 — Who runs first?

- In `math.js` and `dom.js`: log `math.js runs` / `dom.js runs`.
- In `script.js`: the **first line** logs `script.js starts`, then the imports come **below** it (Task 3).

Predict, then check the order of the 4 lines (`legacy`, `math`, `dom`, `script`). Why is `script.js starts` not before `math.js runs`, even though it's the first line of the file?

### Task 3 — Roll 2 dice

- `math.js` exports `rand(min, max, count)`: an array of `count` random whole numbers.
- `dom.js` exports `showDice(dice)`: writes them in `.dice` like `🎲 3 · 5`.
- `script.js` imports both and shows 2 dice.

### Task 4 — Private by default

In `script.js`, log `typeof secret`. Then try `console.log(secret)`. What do you get, and why? (`secret` is a top-level `const` in `math.js`.)

### Task 5 — Without a server (in comments)

Open `index.html` by double-clicking it (a `file://` URL). What error do you get in the console, and why do modules need a server?

## Rules

- `math.js` doesn't touch the DOM; `dom.js` doesn't do maths.
- No `'use strict'` in any file: see what each kind of file does by default.

## Expected result

```
legacy.js · this is window: true · strict mode: false · var on window: true
math.js runs
dom.js runs
script.js starts
script.js · this is window: false · strict mode: true · var on window: false
undefined
```

(then `Uncaught ReferenceError: secret is not defined`). Page: 2 dice like `🎲 4 · 1`, different on each reload.

## Done when

- [ ] Task 1: 3 differences between a script and a module
- [ ] Task 2: the run order predicted and explained (hoisted imports)
- [ ] Task 3: 3 modules working together
- [ ] Task 4: module variables are private
- [ ] Task 5: why `file://` fails

## Bonus (optional)

DevTools → Network: reload and look at the order and the **Initiator** column of `script.js`, `math.js` and `dom.js`. Who asked for `math.js`?

## Hints

<details><summary>Task 1</summary>

`(function () { return this === undefined; })()` is `true` only in strict mode.

</details>

<details><summary>Task 2</summary>

Before `script.js` runs **any** line, the engine parses it, finds the imports, downloads and **executes** `math.js` and `dom.js`.

</details>
