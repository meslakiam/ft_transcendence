# 16.12 — The event loop: asynchronous behind the scenes

> **Main topic:** the JS engine has **one** call stack (one thread: no multitasking); slow work (timers, loading images, fetching data) happens in the browser's **Web APIs**; finished callbacks wait in the **callback queue**, promise callbacks in the **microtasks queue** (which has **priority**); the **event loop** moves them to the call stack **only when it is empty** (one tick at a time); timers give a **minimum** delay, not an exact one — [JS_S16.md §12](../../../md/JS_S16.md#12-the-event-loop-asynchronous-behind-the-scenes)
> **Also uses:** `setTimeout` (S12 §11), the `load` event (S13 §15), `Promise.resolve` (S16 §14, a first look)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome (Live Server is fine too) → console

## Goal

Understand **why** the console shows lines in an order that isn't the order of the code: follow each line of a small program through the call stack, the Web APIs, the 2 queues and the event loop.

## Revise first (15 min)

- [S16 §12 The Event Loop](../../../md/JS_S16.md#12-the-event-loop-asynchronous-behind-the-scenes): the runtime table and the 8-step walkthrough.

## Starting point

- `index.html` / `style.css`: finished. An empty `<img class="photo">` and a **Click me** button.
- `img/tea.svg`: the picture.
- `script.js`: a small program to study (lines **A** to **F**), then `// TODO` markers. `Promise.resolve(x)` makes a promise that is already fulfilled with `x`.

## Tasks

### Task 1 — The pieces of the runtime (in comments)

In one line each: what is the **heap**, the **call stack**, the **Web APIs**, the **callback queue**, the **microtasks queue**, the **event loop**? Which of them are **inside** the JS engine?

### Task 2 — Follow each line (in comments)

For each of `B`, `C`, `D`, `E`: where does its callback wait while the rest of the code runs (which Web API, or nowhere), and which queue does it go to when it's ready?

### Task 3 — Predict, then check

Write the order you expect for the 5 lines that appear **without** clicking, then reload and compare. Then click the button: where does `E` go, and why can it never appear before `F`?

```
A: start
F: end
D: promise callback
B: timer (0 ms)
C: image loaded
E: button clicked      (only when you click)
```

(`C` usually comes after `B`, because loading even a small file takes longer than a 0 ms timer; with a slow disk or network it can come much later, never earlier than `F`.)

### Task 4 — True or false (in comments)

1. "`setTimeout(fn, 0)` runs `fn` immediately."
2. "The JavaScript engine can run 2 callbacks at the same time."
3. "The image downloads inside the call stack."
4. "A promise callback can run before a timer callback that was ready earlier."
5. "`addEventListener` makes the code after it wait for the event."

## Rules

- Don't change the studied code before Task 3's prediction is written.

## Expected result

The console order of Task 3, and your comments for Tasks 1, 2 and 4.

## Done when

- [ ] Task 1: 6 pieces, and which are in the engine
- [ ] Task 2: where `B`–`E` wait, and which queue they use
- [ ] Task 3: the order predicted and checked
- [ ] Task 4: 5 statements judged, with a reason each

## Bonus (optional)

Add `setTimeout(() => console.log('G: timer 5 s'), 5000);` and click the button 3 seconds after loading. Draw (in comments) what the callback queue looks like when the page has been open for 5 seconds.

## Hints

<details><summary>Task 3</summary>

First all the synchronous lines (the global code, top to bottom). Then the event loop empties the **whole** microtasks queue. Only then does it take callbacks from the callback queue, one per tick.

</details>
