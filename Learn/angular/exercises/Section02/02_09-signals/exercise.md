# 02.09 — Signals: Water Tracker

> **Main topic:** signals: `signal()`, `.set()`, reading with `()`, and `computed()` — [NG_S02_2.md §10](../../../md/NG_S02_2.md#10-signals)
> **Also uses:** event binding (S02.2 §7), property binding (S02.2 §4), change detection in v22 (S02.2 §9)
> **Time:** ~60 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

You build a small water tracker: a count of glasses with **+1**, **−1** and **Reset**, a progress bar, and a status text. The count is a **signal**, and the bar and the text are **computed** signals that follow it on their own. At the end, a "remind me later" button shows you, live, the difference between a plain property and a signal in Angular 22.

## Revise first (10 min)

- [§10 Signals](../../../md/NG_S02_2.md#10-signals): create, change, read; the **Warning!** about executing signals; `computed()`.
- [§9 Change Detection](../../../md/NG_S02_2.md#9-behind-the-scenes-change-detection-with-zonejs): read the **v22** note (OnPush, and the `setTimeout` example).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/water-tracker/water-tracker.ts`: the `WaterTracker` class, with only `goal = 8` (a plain number: it never changes).
- `src/app/water-tracker/water-tracker.html`: the tracker, with words in CAPITALS where the values go, three buttons, and a reminder box.
- `water-tracker.css`: finished.
- `answers.md`: blanks for Tasks 1 and 5.

Use only `signal`, `.set()`, `()` and `computed` from §10.

## Tasks

### Task 1 — The count is a signal

1. Create a property `glasses`: a signal that starts at `0`.
2. Show it in place of `GLASSES`, by **reading** the signal. The page shows `0 / 8 glasses`.
3. Try a mistake on purpose: write `{{ glasses }}` (without `()`). Save. Write in `answers.md` what the page shows, and the first warning code in the terminal. Put the `()` back.

### Task 2 — Change it

Write three methods and bind each one to its button:

| Button | Method | What it does |
|---|---|---|
| `+ 1 glass` | `onAddGlass()` | the count goes up by 1 |
| `− 1` | `onRemoveGlass()` | the count goes down by 1, but never below `0` |
| `Reset` | `onReset()` | the count goes back to `0` |

Change the signal only with `.set(…)`. To compute the new value, read the current one with `()`.

### Task 3 — The progress bar

Create a **computed** signal `percent`: the count as a percentage of the goal, rounded, and never more than `100`.

| Glasses | `percent` |
|---|---|
| 0 | `0` |
| 3 | `38` (3 / 8 = 37.5 %) |
| 8 | `100` |
| 9 | `100` |

Bind the `<progress>` element's `value` to it.

### Task 4 — The status text

Create a **computed** signal `status` and show it in place of `STATUS`:

- `8 glasses to go` at 0 glasses, `5 glasses to go` at 3 glasses, and so on;
- `Goal reached! 🎉` at 8 glasses or more.

### Task 5 — A plain property vs a signal

The **Remind me in 2 seconds** button should show `Time to drink a glass! 🥤` two seconds after the click.

1. First with a **plain property**: add `reminderText = ''`, show it in place of `REMINDER`, and write `onRemind()`: it calls `setTimeout` with a function that sets `reminderText` to the message after `2000` ms. Bind it to the button.
2. Click **Remind me**, wait 3 seconds: nothing shows. Now click **+ 1 glass**: the message appears at once. Write in `answers.md` why (the **v22** note in §9 explains it).
3. Now make the reminder a **signal**: replace `reminderText` with a signal `reminder` that starts as `''`, use `.set(…)` in the timeout, and read it in the template. Reload, click **Remind me** and don't click anything else: after 2 seconds, the message shows by itself.

## Rules

- `glasses`, `percent`, `status` and `reminder` are signals. `goal` stays a plain number.
- Change signals only with `.set()`. Every signal is read with `()`, in the template and in the class.
- No getters in this exercise: computed values are `computed()` signals.
- `8` is only typed once: in `goal = 8`.

## Expected result

| You do | The page shows |
|---|---|
| (start) | `0 / 8 glasses` · empty bar · `8 glasses to go` |
| − 1 | still `0 / 8 glasses` |
| + 1 three times | `3 / 8 glasses` · bar a bit more than one third · `5 glasses to go` |
| + 1 five more times | `8 / 8 glasses` · full bar · `Goal reached! 🎉` |
| + 1 once more | `9 / 8 glasses` · full bar · `Goal reached! 🎉` |
| − 1 | `8 / 8 glasses` · `Goal reached! 🎉` |
| Reset | `0 / 8 glasses` · empty bar · `8 glasses to go` |
| Remind me, then wait | after 2 seconds: `Time to drink a glass! 🥤` (with the signal version) |

## Done when

- [ ] Task 1: `glasses` is a signal, and the `[Signal …]` mistake is written down
- [ ] Task 2: the three buttons work, and the count never goes below 0
- [ ] Task 3: the bar follows the count and stops at 100
- [ ] Task 4: the status text switches to `Goal reached! 🎉` at 8
- [ ] Task 5: you saw the plain property fail, and the signal version works without another click
- [ ] Rules: only `.set()`, no getters, `8` typed once

## Bonus (optional)

Add a computed signal `glassesLeft` that returns the number of glasses still needed (never below `0`), and use it inside `status` instead of computing the difference there. Does `status` still update? (A computed signal can read other computed signals.)

## Hints

<details><summary>Task 1</summary>

`import { Component, signal } from '@angular/core';`. The **Warning!** in [§10](../../../md/NG_S02_2.md#create-change-read) says what you must do to get a signal's value.

</details>

<details><summary>Task 2</summary>

`this.glasses.set(this.glasses() + 1)`: the inner `this.glasses()` reads the old value. For `− 1`, check the current value with an `if` first.

</details>

<details><summary>Task 3</summary>

`computed(() => …)` takes a function that **returns** the value. `Math.round(…)` rounds, `Math.min(value, 100)` keeps it at 100 at most. Read `this.glasses()` inside it, so Angular knows when to compute it again.

</details>

<details><summary>Task 4</summary>

A function with an `if` and two `return`s works inside `computed` too: `computed(() => { if (…) { return …; } return …; })`.

</details>

<details><summary>Task 5</summary>

`setTimeout(() => { … }, 2000)`. Since Angular 22, a component is only checked when something marks it: an event in its template, a new input value, or a signal it reads. A timer changing a plain property does none of these.

</details>
