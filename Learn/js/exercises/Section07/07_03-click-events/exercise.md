# 07.03 — Handling Click Events: Café cup counter

> **Main topic:** `addEventListener('click', handler)`, the handler as a function **value** (not a call), anonymous vs named handlers, reading inputs at click time — [JS_S07.md §3](../../../md/JS_S07.md#3-handling-click-events)
> **Also uses:** `textContent` and `value` (S07 §2), functions (S03 §2–3), `if / else if` (S02 §15)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → page (+ console)

## Goal

A café counts the cups it sells with a small counter app: +1, −1, reset, boxes of 4, 6 or 12, and a free amount. The number lives in a JS variable, and every click changes it, then updates the page. You meet the 2 classic event bugs: calling the handler instead of passing it, and reading an input before the user typed anything.

## Revise first (10 min)

- [S07 §3 Handling Click Events](../../../md/JS_S07.md#3-handling-click-events): the example and the 3 bullet points.
- [S07 §4](../../../md/JS_S07.md#4-project-1--guess-my-number): "state lives in JS, not in the DOM".
- [S03 §3](../../../md/JS_S03.md#3-function-declarations-vs-expressions): functions are values.

## Starting point

- `index.html`: the counter: `.count`, `.message`, 3 buttons (`.btn-add`, `.btn-remove`, `.btn-reset`), 3 box buttons (`.btn-small`, `.btn-medium`, `.btn-large`), an input `#amount` and a `.btn-bulk` button. It loads `script.js` with `defer`.
- `script.js`: `GOAL` (50) and the state `let cups = 0;`, and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — The first click

Add a click listener to `.btn-add`, with an **anonymous** function. For now, it only logs `☕ +1 clicked`. Click it 3 times and check the console.

Then make it useful: it adds 1 to `cups` and writes `cups` into `.count`.

Answer in a comment: who calls your handler function, and when?

### Task 2 — One function to update the page

Write `updateDisplay()`. It writes `cups` into `.count`, and a message into `.message`:

| `cups` | `.message` |
|---|---|
| `0` | `No cups sold yet` |
| 1 to `GOAL − 1` | `<GOAL − cups> cups to reach today's goal` |
| `GOAL` or more | `🎉 Daily goal reached!` |

Call it once when the page loads, and use it in your `.btn-add` handler instead of writing `.count` there.

### Task 3 — A named handler, and the `()` bug

1. Write `resetCounter` as a function **expression**: it sets `cups` back to `0` and updates the page.
2. Attach it to `.btn-reset` by **passing** it: `addEventListener('click', resetCounter)`.
3. Now change that line to `addEventListener('click', resetCounter())`, with `()`. Reload, click +1 a few times, then Reset. Write in a comment what happens, and why there is no error. Put it back without `()`.

### Task 4 — Remove, but not below 0

`.btn-remove` removes 1 cup, but `cups` never goes under `0`. Click it 5 times at `0`: the page stays at `0`.

### Task 5 — Boxes: one function, 3 buttons

Write `addCups(n)`: it adds `n` cups and updates the page. The 3 box buttons add 4, 6 and 12.

You can't write `addEventListener('click', addCups(4))` (Task 3 showed why). Attach each button with an anonymous function that calls `addCups` with the right number.

### Task 6 — Read the input at the right moment

`.btn-bulk` adds the number typed in `#amount`.

1. First, write it the **wrong** way: read `Number(…value)` into a `const` **outside** the handler, at the top of Task 6, and use that `const` inside the handler. Type `40`, click **Add**: nothing is added. Write in a comment why.
2. Fix it: read the value **inside** the handler, at click time.
3. If the amount is not a positive number (empty input, `0`…), don't change `cups`, and show `Enter a number of cups` in `.message`.
4. After a good amount, clear the input.

## Rules

- `cups` is the only place where the number lives. Never read the count back from the page.
- Only `updateDisplay` writes `.count`. Every handler changes `cups`, then calls `updateDisplay()`.
- Named handlers are passed **without** `()`.
- No `onclick` in the HTML: only `addEventListener`.

## Expected result

**Page**, clicks in this order:

| Action | `.count` | `.message` |
|---|---|---|
| Page load | `0` | `No cups sold yet` |
| **+1 cup** × 3 | `3` | `47 cups to reach today's goal` |
| **−1 cup** | `2` | `48 cups to reach today's goal` |
| **−1 cup** × 5 | `0` | `No cups sold yet` |
| **Large box** | `12` | `38 cups to reach today's goal` |
| **Medium box** | `18` | `32 cups to reach today's goal` |
| **Add** with an empty input | `18` | `Enter a number of cups` |
| type `40`, **Add** | `58` | `🎉 Daily goal reached!` (the input is empty again) |
| **Small box** | `62` | `🎉 Daily goal reached!` |
| **Reset** | `0` | `No cups sold yet` |

**Console:** `☕ +1 clicked` from Task 1 (remove that log when you're done).

## Done when

- [ ] Task 1: the first listener, and "who calls the handler"
- [ ] Task 2: `updateDisplay` with the 3 messages
- [ ] Task 3: `resetCounter` passed by reference, and the `()` bug explained
- [ ] Task 4: never below 0
- [ ] Task 5: `addCups(n)` with 3 anonymous wrappers
- [ ] Task 6: the "read too early" bug explained and fixed, and the invalid input
- [ ] Rules: state in `cups`, one function writes `.count`

## Bonus (optional)

Press **Enter** in the input to add the amount too, without clicking. The input has a `keydown` event, and `e.key` tells you the key (S07 §9). Reuse the same handler function: give it a name, and attach it twice.

## Hints

<details><summary>Task 1</summary>

The browser calls it, every time the click happens. You only give it the function.

</details>

<details><summary>Task 3</summary>

With `()`, `resetCounter()` runs **right now**, while the page loads, and its **return value** (`undefined`) is what you give to `addEventListener`. A listener with `undefined` does nothing, silently.

</details>

<details><summary>Task 5</summary>

`function () { addCups(4); }` is a new function **value** that the browser can call later. Inside it, `addCups(4)` runs only at click time.

</details>

<details><summary>Task 6</summary>

Code outside a handler runs **once**, when the page loads. At that moment the input is empty: `Number('')` is `0`, forever.
`if (!amount)` catches `0` and `NaN`, like `if (!guess)` in [§4](../../../md/JS_S07.md#4-project-1--guess-my-number). Add a check for negative numbers too.

</details>
