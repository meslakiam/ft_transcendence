# 08.13 — Memory: Garbage Collection: GC lab

> **Main topic:** how the heap is cleaned: mark-and-sweep from the **roots**, why unreachable cycles are still collected, and memory leaks (things you don't need anymore but are still reachable) — [JS_S08.md §13](../../../md/JS_S08.md#13-memory-garbage-collection)
> **Also uses:** recursion (08.03), `Set` (S09 §14), `Object.keys` (S09 §12), `setInterval` / `clearInterval` (S12 §11), `classList` (S07 §8)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

You can't call the garbage collector yourself, so you **write** a tiny one: a mark-and-sweep that runs on a pretend heap of 7 objects. You see which objects survive and why a cycle alone can't keep itself alive. Then you meet a real leak on a page: a stopwatch widget whose timers keep running after you close it, and you fix it.

## Revise first (10 min)

- [S08 §13 Memory: Garbage Collection](../../../md/JS_S08.md#13-memory-garbage-collection): stack vs heap cleaning, the 2 steps of mark-and-sweep, the roots, memory leaks.
- [S12 §11 Timers](../../../md/JS_S12.md#11-timers-settimeout--setinterval): `setInterval` returns an id; `clearInterval(id)` stops it.

## Starting point

- `script.js`:
  - Part 1: the pretend `heap` (each key is an object, its array lists the objects it references) and `roots` (`['A']`)
  - Part 2: the widget elements selected, and a `runningTimers` counter
- `index.html`: 2 buttons (`.btn-open`, `.btn-close`), a `.widget.hidden` with `.seconds`, and a `.timers` line.
- `style.css`: finished.

The pretend heap as a picture (arrows are references):

```
roots → A → B ⇄ D
         ↘ C
         E ⇄ F        G
```

## Tasks

### Task 1 — Mark

Write `mark(roots, heap)`: it returns a `Set` of every object reachable from the roots. Walk the references **recursively**; skip an object you've already marked (else the `B ⇄ D` cycle loops forever).

Log the marked objects, **sorted**:

```
GC 1 marked: A, B, C, D
```

### Task 2 — Sweep

Write `sweep(heap, marked)`: it deletes from `heap` every object that is **not** marked, and returns an array of the deleted ids. Log them, and what's left:

```
GC 1 freed: E, F, G · heap: A, B, C, D
```

Answer in a comment: `E` and `F` reference each other, so each one is "used" by the other. Why are they still collected?

### Task 3 — Cut a reference

The program stops using `C`: set `heap.A = ['B'];`. Run mark and sweep again:

```
GC 2 marked: A, B, D
GC 2 freed: C · heap: A, B, D
```

Write in a comment: in real code, what is a **root**? Give 3 examples from the lesson.

### Task 4 — A real leak

The widget counts the seconds it has been open.

- **Open widget**: show the widget (remove `.hidden`), set the seconds to `0`, and start a `setInterval` every 1000 ms that adds 1 to the seconds shown. Add 1 to `runningTimers` and show it in `.timers` (`Running timers: 1`).
- **Close widget**: hide it (add `.hidden`). That's all, for now.

Open, wait 3 s, close, open again, wait: the seconds now go up by **2** every second. Open and close 3 more times: `Running timers: 5`, and the widget counts 5 times too fast. Write in a comment: why are the old intervals never collected, even though you "closed" the widget? What is still referencing them?

### Task 5 — The fix

Store the interval id in a `let` variable. On **Close**, call `clearInterval` with it, and remove 1 from `runningTimers`. On **Open**, if a timer is already running, don't start a second one.

Open / close 5 times: `.timers` never goes above `Running timers: 1`, and it's `Running timers: 0` when closed. The seconds always count 1 per second.

## Rules

- `mark` is recursive and handles cycles.
- `sweep` really deletes the keys from `heap` (`delete`), and returns the freed ids.
- Part 2: show and hide only with `classList`.

## Expected result

**Console:**

```
GC 1 marked: A, B, C, D
GC 1 freed: E, F, G · heap: A, B, C, D
GC 2 marked: A, B, D
GC 2 freed: C · heap: A, B, D
```

**Page:** with the fix, the widget counts 1 per second, `.timers` shows `Running timers: 1` while open and `Running timers: 0` when closed, whatever you click.

## Done when

- [ ] Task 1: `mark` with a `Set`, cycles handled
- [ ] Task 2: `sweep`, and why the `E ⇄ F` cycle is collected
- [ ] Task 3: the second GC, and 3 kinds of roots
- [ ] Task 4: the leak reproduced and explained
- [ ] Task 5: the leak fixed with `clearInterval`

## Bonus (optional)

Open DevTools → **Performance monitor** (Ctrl + Shift + P, type "performance monitor") and watch **JS event listeners** while you add a `document.addEventListener('keydown', …)` **inside** the Open handler, then open/close 10 times. The number keeps growing. Fix it with a named handler and `removeEventListener` in Close (S13 §5).

## Hints

<details><summary>Task 1</summary>

`const marked = new Set();` and an inner `visit(id)`: if `marked.has(id)`, return; else `marked.add(id)` and visit each id in `heap[id]`. Call `visit` for every root. To sort: `[...marked].sort()`.

</details>

<details><summary>Task 2</summary>

`for (const id of Object.keys(heap))`, and `delete heap[id]` when `!marked.has(id)`. Mark-and-sweep never asks "is this object used by someone?", only "can the program **reach** it from a root?".

</details>

<details><summary>Task 4</summary>

An active timer is a **root**: the browser keeps its callback alive (and everything the callback can reach) until the timer is cleared. Hiding the widget doesn't stop anything.

</details>

<details><summary>Task 5</summary>

`let timerId = null;`. Open: `if (timerId) return;` … `timerId = setInterval(…)`. Close: `clearInterval(timerId); timerId = null;`.

</details>
