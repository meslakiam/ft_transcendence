# 08.01 — High-Level Overview of JavaScript: One thread lab

> **Main topic:** the "monster definition" of JavaScript, word by word, proven with code: dynamic, first-class functions, prototype-based, single-threaded, non-blocking event loop — [JS_S08.md §1](../../../md/JS_S08.md#1-high-level-overview-of-javascript)
> **Also uses:** arrow functions (S03 §4), click events (S07 §3), `setTimeout` (S12 §11), `hasOwnProperty` (S14 §5)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → page + console

## Goal

The lesson gives a long definition of JavaScript. Instead of learning it by heart, you **prove** each word with a few lines of code, and you **feel** the most important one: JavaScript has only one thread. A page button freezes the whole page for 3 seconds, and another does the same wait without freezing anything.

## Revise first (10 min)

- [S08 §1 High-Level Overview](../../../md/JS_S08.md#1-high-level-overview-of-javascript): the definition and the table.
- [S08 §2](../../../md/JS_S08.md#2-the-javascript-engine--runtime): the runtime, the callback queue and the event loop.

## Starting point

- `index.html`: a counter (`.count`, `.btn-plus`), 2 task buttons (`.btn-heavy`, `.btn-timer`) and a `.status` line. It loads `script.js` with `defer`.
- `script.js`: `'use strict';` and one `// TODO Task N` marker per word of the definition.
- `style.css`: finished.

## Tasks

### Task 1 — Dynamic

Create `let value = 42;`, then give it `'forty-two'`, then `true`. After each value, log the value and its type:

```
42 number
forty-two string
true boolean
```

Write in a comment which one has the type: the variable or the value.

### Task 2 — First-class functions

Prove the 3 things you can do with a function **value**:
1. **store** it: `const double = …` (an arrow that doubles a number)
2. **pass** it: `applyTwice(fn, x)` calls `fn` on `x`, then again on the result
3. **return** it: `makeGreeter(greeting)` returns a **new function** that takes a `name` and returns `'<greeting>, <name>!'`

```
Double of 5: 10
Twice double 3: 12
Salam, Nora!
```

The last line comes from `makeGreeter('Salam')` stored in `salam`, then `salam('Nora')`.

### Task 3 — Prototype-based

Create `const tags = ['js', 'dom'];`. Arrays don't carry their own `push`: they get it from `Array.prototype`. Prove it:

```
push comes from Array.prototype: true
tags has its own push: false
```

- line 1 compares `tags.push` with `Array.prototype.push`
- line 2 uses `tags.hasOwnProperty('push')`

### Task 4 — Single-threaded

1. `.btn-plus` adds 1 to a `count` variable and shows it in `.count`.
2. `.btn-heavy` runs a **blocking** task: it writes `Heavy task running…` in `.status`, then keeps the thread busy for 3 seconds with a loop that checks the clock (`Date.now()`) until 3000 ms have passed, then writes `Heavy task done`.
3. Click **Heavy task**, then click **+1** five times quickly.

Write in a comment what you see: when does the counter change? Did you ever see `Heavy task running…`? Why not?

### Task 5 — Non-blocking event loop

1. `.btn-timer` writes `Timer task waiting…`, and uses `setTimeout` to write `Timer task done` 3 seconds later.
2. Click **Timer task**, then **+1** five times. Write in a comment how this is different from Task 4, and **who** waits during those 3 seconds (the JS thread, or the browser?).
3. Log these 3 lines in this order in your code: `Step 1`, then a `setTimeout` of **0 ms** that logs `Step 3 (timer, 0 ms)`, then `Step 2`:

```
Step 1
Step 2
Step 3 (timer, 0 ms)
```

Write in a comment why a 0 ms timer still runs **after** `Step 2`.

### Task 6 — The rest, in your words

Complete the 4 lines of comments in `script.js`: one short sentence each for **high-level**, **garbage-collected**, **interpreted or JIT compiled** and **multi-paradigm**. For multi-paradigm, name the 3 paradigms and one exercise of yours that used each.

## Rules

- `'use strict';` stays the first line.
- Task 2: `makeGreeter` returns a function; it doesn't log.
- Task 4: the blocking loop must be a real busy loop (no `setTimeout` there).
- The counter's value lives in a variable, not in the page.

## Expected result

**Console:**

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

**Page:**
- **Heavy task** + five **+1**: the page freezes for 3 s. Then `Heavy task done` and the counter jump **at once** (+5). `Heavy task running…` never shows.
- **Timer task** + five **+1**: `Timer task waiting…`, the counter goes up at each click, and after 3 s `Timer task done`.

## Done when

- [ ] Task 1: 3 types, and "variable or value"
- [ ] Task 2: store, pass, return
- [ ] Task 3: `push` comes from the prototype
- [ ] Task 4: the frozen page explained
- [ ] Task 5: the non-blocking timer, and why `Step 3` is last
- [ ] Task 6: the 4 definitions in your words

## Bonus (optional)

Make the heavy task **not** freeze the page, without making it shorter: split the 3 seconds of work into 30 slices of 100 ms, and run each slice with `setTimeout(…, 0)` after the previous one. Now **+1** answers between the slices. Why?

## Hints

<details><summary>Task 2</summary>

`const makeGreeter = greeting => name => …;` is an arrow that returns an arrow. Or write it with `function` and `return function (name) { … }` inside.

</details>

<details><summary>Task 4</summary>

`const end = Date.now() + 3000; while (Date.now() < end) {}`. While this loop runs, the only thread is busy: it can't run click handlers, and the browser can't even repaint the page, so the `running…` text is never drawn.

</details>

<details><summary>Task 5</summary>

`setTimeout` gives the waiting to the browser (a Web API). The JS thread is free. When the time is up, the callback goes to the **callback queue**, and the **event loop** runs it only when the call stack is empty, so after all the current code ([S08 §2](../../../md/JS_S08.md#2-the-javascript-engine--runtime)).

</details>
