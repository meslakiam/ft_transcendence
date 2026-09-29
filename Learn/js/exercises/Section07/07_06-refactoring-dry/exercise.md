# 07.06 — Refactoring (DRY): Water tracker

> **Main topic:** refactoring repeated code: select elements once, move repeated lines into functions, merge branches that only differ by a value (ternary), and name the magic numbers — [JS_S07.md §6](../../../md/JS_S07.md#6-refactoring-dry)
> **Also uses:** click events and `style` (S07 §3, §5), "state lives in JS" (S07 §4), functions (S03 §2–5)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → page

## Goal

`script.js` holds a water tracker that **works**, but every button handler is a copy of the others: about 90 lines where 30 would do. You refactor it step by step, and after **each** step you click through the same test to prove the app still behaves exactly the same. You train the most common job in real projects: cleaning code without breaking it.

## Revise first (10 min)

- [S07 §6 Refactoring (DRY)](../../../md/JS_S07.md#6-refactoring-dry): `displayMessage`, and merging the "too high / too low" branches.
- [S07 §7](../../../md/JS_S07.md#7-project-2--modal-window): "select once, store in variables".
- [S03 §5](../../../md/JS_S03.md#5-functions-calling-other-functions): change a rule in one place.

## Starting point

- `index.html`: `.amount`, `.goal`, `.bar__fill` (the colored part of the progress bar), `.message`, and 4 buttons: `.btn-glass`, `.btn-bottle`, `.btn-undo`, `.btn-reset`. It loads `script.js` with `defer`.
- `script.js`: the working, repetitive code, and 2 `// TODO` markers at the end.
- `style.css`: finished. The bar starts at `width: 0%` and blue.

**The behavior you must keep:** see **Expected result**. Click through it **before** you change anything, and again after every task.

## Tasks

### Task 1 — Measure the mess

Before changing anything, fill the comment under `// TODO Task 1`: how many times does `document.querySelector` appear in the code? The number `2000`? How many lines does the file have? Then click through the test table and check that every row is right.

### Task 2 — Select once

Store the 3 elements the handlers change (`.amount`, `.bar__fill`, `.message`) in `const` variables at the top of the file, and use them everywhere. Run the test.

### Task 3 — One function to show the state

The 4 handlers all end with the same block that writes the amount, the bar and the message. Write `updateUI()`: it reads `water` and updates the 3 elements. Each handler now only changes `water`, then calls `updateUI()`. Inside `updateUI`, write the message through a small `displayMessage(message)` helper, like the lesson.

The Reset handler had its own shorter version: make it use `updateUI()` too. Run the test: Reset must still show `Start drinking!`, an empty bar, and blue.

### Task 4 — Merge the branches

In `updateUI`, 3 of the 4 branches set the **same** blue color: only the message is different.
1. Set the color **once**, with a ternary: green when the goal is reached, else blue.
2. The width `if / else` becomes one line with a ternary too.
3. "Halfway there" and "Keep drinking" become one branch with a ternary for the message.

Run the test.

### Task 5 — One function to add water

Write `addWater(ml)`: it changes `water` (a negative `ml` removes water), never lets it go under `0`, and calls `updateUI()`. The glass, bottle and undo handlers each become **one line** that calls it.

Run the test.

### Task 6 — Name the numbers

Replace every `2000`, `250`, `500` and color code with constants at the top: `GOAL`, `GLASS`, `BOTTLE`, `GREEN`, `BLUE`. "Halfway" is `GOAL / 2`, not a second typed number.

The page also shows `Goal: 2000 ml` in `.goal`, typed in the HTML. Write it from `GOAL` once when the page loads, so it follows the constant too.

Then change `GOAL` to `3000` and check that **everything** follows (the `.goal` text too): the halfway message now comes at 1500, the bar fills at 3000, the goal message at 3000. Put it back to `2000`. Finally, count again (same 3 numbers as Task 1) and write the new ones next to the old ones.

## Rules

- The behavior never changes: after every task, the test table gives the same page.
- `water` is the only state. `updateUI` is the only function that writes to the page (except `displayMessage`, which it calls).
- In the final file, each element is selected **once**, and each number or color is typed **once**.
- Handlers are 1 line each (a call to `addWater`, or `water = 0` + `updateUI()` for Reset).

## Expected result

**Page**, clicks in this order (the same before and after the refactor):

| Click | `.amount` | Bar | `.message` | Bar color |
|---|---|---|---|---|
| *(page load)* | `0 ml` | empty | `Start drinking!` | blue |
| Glass | `250 ml` | 12.5% | `Keep drinking!` | blue |
| Bottle | `750 ml` | 37.5% | `Keep drinking!` | blue |
| Bottle | `1250 ml` | 62.5% | `💪 Halfway there!` | blue |
| Glass | `1500 ml` | 75% | `💪 Halfway there!` | blue |
| Bottle | `2000 ml` | 100% | `🎉 Goal reached!` | green |
| Bottle | `2500 ml` | 100% | `🎉 Goal reached!` | green |
| −250 | `2250 ml` | 100% | `🎉 Goal reached!` | green |
| −250 | `2000 ml` | 100% | `🎉 Goal reached!` | green |
| Reset | `0 ml` | empty | `Start drinking!` | blue |
| −250 | `0 ml` | empty | `Start drinking!` | blue |

The final file is about a third of the original length.

## Done when

- [ ] Task 1: the 3 counts, and the test passes on the original code
- [ ] Task 2: 3 elements selected once
- [ ] Task 3: `updateUI` and `displayMessage`, used by all 4 handlers
- [ ] Task 4: color, width and message branches merged with ternaries
- [ ] Task 5: `addWater(ml)`, handlers of 1 line
- [ ] Task 6: constants, the `GOAL = 3000` check, and the new counts
- [ ] Rules: the test table gives the same page after every task

## Bonus (optional)

Add a **Cup · 150 ml** button. How many lines do you add now? Compare with how many you'd have added to the original code.

## Hints

<details><summary>Task 3</summary>

If you find yourself copying a block for the 2nd time, it wants to be a function. The handlers keep only what is different: how `water` changes.

</details>

<details><summary>Task 4</summary>

`fillEl.style.backgroundColor = water >= GOAL ? GREEN : BLUE;`. Same idea for the width: `water > GOAL ? 100 : (water / GOAL) * 100`, then add `'%'`.

</details>

<details><summary>Task 5</summary>

Undo is `addWater(-GLASS)`. The "never under 0" check: only change `water` if `water + ml >= 0`.

</details>

