# 03.15 — The for Loop: Pomodoro study planner

> **Main topic:** the `for` loop and its 3 parts (initialization, condition, update), using the counter, and building results across iterations — [JS_S03.md §15](../../../md/JS_S03.md#15-for-loop)
> **Also uses:** `if` (S02 §11), `+=` (S02 §7), `push` and `join` (S03 §9, S11 §1)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A study app plans a Pomodoro session: 25 minutes of focus, 5 minutes of break, repeated. You print the plan with `for` loops, use the counter to compute start times, change the update part to count by 15, and build a total and a progress bar across the iterations. Everything follows one constant: change the number of sessions, and the whole plan changes.

## Revise first (10 min)

- [S03 §15 for Loop](../../../md/JS_S03.md#15-for-loop): the example and the 3 parts.
- [S02 §7](../../../md/JS_S02.md#7-basic-operators): `+=` and `++`.

## Starting point

- `script.js`: 3 constants (`SESSIONS` = 4, `FOCUS_MIN` = 25, `BREAK_MIN` = 5), and one `// TODO Task N` marker per task.
- `index.html`: a tomato timer (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — Repeat a line

With a `for` loop from 1 to `SESSIONS`, log:

```
🍅 Focus session 1: 25 min
🍅 Focus session 2: 25 min
🍅 Focus session 3: 25 min
🍅 Focus session 4: 25 min
```

In a comment, label the 3 parts of your loop header, and say when each one runs.

### Task 2 — Use the counter in a formula

A session starts after all the focus **and** break minutes before it. Log the start of each session, computed from the counter:

```
Session 1 starts at minute 0
Session 2 starts at minute 30
Session 3 starts at minute 60
Session 4 starts at minute 90
```

### Task 3 — Add up across iterations

With **one** loop, add up the focus minutes and the break minutes in 2 `let` variables. There is **no break after the last session**: use an `if` inside the loop. Log:

```
Total: 100 min focus + 15 min break = 115 min
```

### Task 4 — A different update

The app reminds you to drink water every 15 minutes, from minute 0 to the end of the plan (the total from Task 3, included when it falls on a multiple of 15). Write a loop whose **update** part adds 15, `push` each minute into an array, and log it joined:

```
Reminders at: 0 · 15 · 30 · 45 · 60 · 75 · 90 · 105
```

### Task 5 — Build a string, step by step

With one loop, start from an empty string, add one `▮` per session, and log the bar with the percentage done:

```
▮ 25%
▮▮ 50%
▮▮▮ 75%
▮▮▮▮ 100%
```

### Task 6 — Loops that go wrong

Don't run these: read them, and answer in comments.

1. `for (let s = 5; s <= SESSIONS; s++) { … }`: how many times does the body run? Why?
2. `for (let s = 1; s <= SESSIONS; s--) { … }`: what happens? Why is it dangerous?
3. `for (let s = 1; s < SESSIONS; s++) { … }`: which session is missing?

Then change `SESSIONS` to `5` and reload. Every line must follow by itself: 5 sessions, `Total: 125 min focus + 20 min break = 145 min`, reminders up to `135`, and a bar in 20% steps. Set it back to `4`.

## Rules

- Only `for` loops (no `while`: that's §18).
- Every limit comes from the constants: never type `4`, `25`, `115`… in a loop or a message.
- Task 5: build the bar with `+=` in the loop, not with `repeat()`.

## Expected result

```
🍅 Focus session 1: 25 min
🍅 Focus session 2: 25 min
🍅 Focus session 3: 25 min
🍅 Focus session 4: 25 min
Session 1 starts at minute 0
Session 2 starts at minute 30
Session 3 starts at minute 60
Session 4 starts at minute 90
Total: 100 min focus + 15 min break = 115 min
Reminders at: 0 · 15 · 30 · 45 · 60 · 75 · 90 · 105
▮ 25%
▮▮ 50%
▮▮▮ 75%
▮▮▮▮ 100%
```

## Done when

- [ ] Task 1: the 4 lines, and the 3 parts labeled
- [ ] Task 2: start times from the counter
- [ ] Task 3: 2 totals in one loop, no break after the last session
- [ ] Task 4: a loop that counts by 15
- [ ] Task 5: the progress bar built step by step
- [ ] Task 6: the 3 answers, and the plan follows `SESSIONS = 5`
- [ ] Rules: no typed limits

## Bonus (optional)

Every 4th break is a **long break** of 15 minutes. Change Task 3 so the total follows this rule, and test with `SESSIONS = 9` (8 breaks: 2 long ones). Use `%` (S12 §3) to find every 4th break.

## Hints

<details><summary>Task 1</summary>

Initialization runs **once**, before everything. The condition is checked **before** each iteration. The update runs **after** each iteration.

</details>

<details><summary>Task 2</summary>

Session `s` has `s - 1` sessions before it, and each one takes `FOCUS_MIN + BREAK_MIN` minutes.

</details>

<details><summary>Task 3</summary>

`if (s < SESSIONS) breaks += BREAK_MIN;`

</details>

<details><summary>Task 4</summary>

`for (let minute = 0; minute <= total; minute += 15)`. The update part can be any expression, not only `++`.

</details>

<details><summary>Task 5</summary>

`let bar = '';` **before** the loop. If you declare it inside, it starts empty again at every iteration.

</details>
