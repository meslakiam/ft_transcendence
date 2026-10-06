# 03.15 TS — A Typed Plan Built in a Loop: Pomodoro study planner, typed

> **TS part of:** [03.15 — The for Loop](../exercise.md) (the same Pomodoro plan; do the JS part first)
> **Main topic:** a `for` loop that **builds typed data**: a typed empty array, a **discriminated union** for the 2 kinds of blocks (focus or break), and a second loop that narrows each block by its `kind` — [TS_S04.md §5](../../../../../ts/md/TS_S04.md#step-3-set-up-local-variables), [TS_S07.md §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)
> **Also uses:** block scope of `let` (TS_S05 §2), literal types of `const` (TS_S10 §2), object type aliases (TS_S02 §9), union types (TS_S02 §5), `+=` (JS S02 §7)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part, every loop printed something right away. Real apps usually loop to **build data** first, and show it later. Here your first loop builds the study plan as an array of typed blocks: focus blocks and break blocks, told apart by a `kind` property. A second loop reads the plan, and TypeScript only lets you use `session` on a block it knows is a focus block. You also find which loop bugs TypeScript can't see at all. You train typing the data a loop produces.

## Revise first (10 min)

- [TS_S04 §5 Step 3](../../../../../ts/md/TS_S04.md#step-3-set-up-local-variables): a typed empty array, checked at every `push`.
- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): a shared property with a literal type in each type.
- [TS_S05 §2 Block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope).
- [JS S03 §15 for Loop](../../../../md/JS_S03.md#15-for-loop): the 3 parts.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 3 constants (`SESSIONS` = 4, `FOCUS_MIN` = 25, `BREAK_MIN` = 5), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the tomato timer of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_15-for-loop/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Repeat a line

1. With a `for` loop from 1 to `SESSIONS`, log the 4 lines of the JS part:

```
🍅 Focus session 1: 25 min
🍅 Focus session 2: 25 min
🍅 Focus session 3: 25 min
🍅 Focus session 4: 25 min
```

2. Hover over the counter and over `SESSIONS`, and write their types. Why is one of them `4`?
3. Add `console.log(s);` (your counter's name) **after** the loop: write the error and why. Delete it.

### Task 2 — Build the plan

1. Create the types of the 2 kinds of blocks, and their union:
   - `FocusBlock`: `kind` is exactly `'focus'`, plus `session`, `start` and `minutes` (numbers)
   - `BreakBlock`: `kind` is exactly `'break'`, plus `start` and `minutes`
   - `type Block = FocusBlock | BreakBlock;`
2. Create `const plan: Block[] = [];`.
3. With **one** `for` loop from 1 to `SESSIONS`, `push` a focus block for each session, then a break block, **except** after the last session (an `if`). The `start` of each block is the minute it begins: compute it from the counter, or keep a running `let minute = 0;` that grows after each push.
4. Push one block with `kind: 'pause'` on purpose: write the error, delete it.

### Task 3 — Read the plan

1. Create `let focusTotal = 0;` and `let breakTotal = 0;`. Loop over `plan` with a `for` loop from `0` to `plan.length - 1`, and store each element in `const block`.
2. Inside the loop, first try `console.log(block.session);` before any check: write the error. Why can't TypeScript allow it? Delete it.
3. If `block.kind` is `'focus'`, log the start of the session and add its minutes to `focusTotal`; else add them to `breakTotal`. After the loop:

```
Session 1 starts at minute 0
Session 2 starts at minute 30
Session 3 starts at minute 60
Session 4 starts at minute 90
Total: 100 min focus + 15 min break = 115 min
```

### Task 4 — A different update

Create `const reminders: number[] = [];`. Write a loop whose **update** part adds 15, from minute 0 to the end of the plan (the total of Task 3, included when it's a multiple of 15). `push` each minute and log:

```
Reminders at: 0 · 15 · 30 · 45 · 60 · 75 · 90 · 105
```

### Task 5 — Build a string, step by step

With one loop, start from `let bar = '';`, add one `▮` per session with `+=`, and log the bar with the percentage done:

```
▮ 25%
▮▮ 50%
▮▮▮ 75%
▮▮▮▮ 100%
```

### Task 6 — Loops that go wrong

1. Answer the 3 questions of the JS part in the Task 6 comments (don't run the loops).
2. Paste the 3 loop headers into the file for a moment, each with an empty body `{}`, and run `tsc`. **Don't reload the page now**: the second loop never ends. Which of the 3 bugs does TypeScript report? Write why. Delete them and run `tsc` again before you reload.
3. Change `SESSIONS` to `5`: every line follows (5 sessions, `Total: 125 min focus + 20 min break = 145 min`, reminders up to `135`, 20% steps). Hover over `SESSIONS` again. Set it back to `4`.

## Rules

- Only `for` loops.
- Every limit comes from the constants: never type `4`, `25`, `115`… in a loop or a message.
- `plan` and `reminders` are typed empty arrays. No `any`.
- Task 3 reads `session` only after checking `kind`.
- Task 5: build the bar with `+=` in the loop, not with `repeat()`.

## Expected result

`tsc` prints nothing. **Console:**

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

- [ ] Task 1: the 4 lines, the 2 hover types, and the block-scope error
- [ ] Task 2: `FocusBlock`, `BreakBlock`, `Block`, the plan built in one loop, and the `'pause'` error
- [ ] Task 3: the `session` error explained, the narrowing by `kind`, the 5 lines
- [ ] Task 4: a typed `number[]` filled by a loop that counts by 15
- [ ] Task 5: the progress bar built step by step
- [ ] Task 6: the 3 answers, which bugs TypeScript sees, and the plan follows `SESSIONS = 5`
- [ ] Rules: no typed limits, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, every 4th break is a **long break** of 15 minutes. Change only your Task 2 loop so those break blocks get `minutes: 15` (use `%`). Test with `SESSIONS = 9` (8 breaks, 2 long ones). Did you have to change the types or the Task 3 loop? Why not?

## Hints

<details><summary>Task 1</summary>

A `const` can never change, so TypeScript gives it the literal type of its value ([TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let)). The counter is declared with `let` in the loop header: it only exists inside the loop ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)).

</details>

<details><summary>Task 2</summary>

```ts
type FocusBlock = { kind: 'focus'; session: number; start: number; minutes: number };
```

An empty array gets its type from the annotation, and every `push` is checked against it ([TS_S04 §5](../../../../../ts/md/TS_S04.md#step-3-set-up-local-variables)). The session `s` starts at minute `(s - 1) × (FOCUS_MIN + BREAK_MIN)`.

</details>

<details><summary>Task 3</summary>

`block` is a `Block`: it could be a `BreakBlock`, which has no `session`. Inside `if (block.kind === 'focus') { … }`, TypeScript knows it's a `FocusBlock` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)).

</details>

<details><summary>Task 6</summary>

All 3 headers are valid code with numbers: the types are right, only the **logic** is wrong. TypeScript checks types, it doesn't run your loop to count the iterations.

</details>
