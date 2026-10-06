# 03.18 TS — Loops That Stop: Savings jar, dice and PIN, typed

> **TS part of:** [03.18 — The while Loop](../exercise.md) (the same 3 features; do the JS part first)
> **Main topic:** the values that decide when a `while` loop stops, typed: a die face as a **literal union** (so an impossible target is a compile error), `as` to promise what a formula returns, and `prompt`'s `string | null` — [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types), [TS_S02.md §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as)
> **Also uses:** `const` vs `let` types (TS_S10 §2), narrowing `null` (TS_S02 §11), `TS2367` (TS_S07 §4), DOM globals in a script (TS_S05 §7), `Math.random` & `Math.trunc` (JS S03 §18, JS S12 §2)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You write the 3 "until" features of the JS part again. TypeScript can't tell whether a loop ever stops, but it can check the **values** the stop condition compares. The die gets a type with exactly 6 faces, so the "impossible target" test of the JS part becomes a compile error. The PIN comes from `prompt`, which can also give `null` when the user clicks Cancel: TypeScript makes you handle that button too. You train typing the values that drive your loops.

## Revise first (10 min)

- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types): unions of numbers, like `1 | -1`.
- [TS_S02 §12 Type Casting with `as`](../../../../../ts/md/TS_S02.md#12-type-casting-with-as): the warning.
- [TS_S02 §11 `null` & narrowing](../../../../../ts/md/TS_S02.md#type-narrowing-with-if).
- [TS_S05 §7 Name clashes](../../../../../ts/md/TS_S05.md#name-clashes): DOM globals in a script.
- [JS S03 §18 while Loop](../../../../md/JS_S03.md#18-while-loop).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `for` loop to rewrite (Task 1), the savings constants, `MAX_ROLLS`, `PIN` and `MAX_ATTEMPTS`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the lock screen of the JS part (`../style.css`): a `.btn-unlock` button and a `.status` paragraph. It loads `dist/app.js`.
- `../style.css` has `.status--ok` (green) and `.status--locked` (red).

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_18-while-loop/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `for` → `while`

Write the same loop with `while` below the given `for` loop, with a `---` line between them, like the JS part. Answer in the comment: if you forget the update line, what does `tsc` say, and what does the browser do? **Don't run it.**

### Task 2 — Until the goal

1. Loop **while** the savings are under `GOAL`, like the JS part, and log each month, then the result:

```
Month 1: 650 DH
…
Month 7: 3050 DH
🎉 Goal reached in 7 months (3050 DH)
```

2. Hover over `START_SAVINGS` and over your savings variable (a `let` that starts with `START_SAVINGS`). Write both types, and why they are different.

### Task 3 — Until a 6 (random), with a typed die

1. Create `type DieFace = 1 | 2 | 3 | 4 | 5 | 6;` and write `rollDie(): DieFace` that returns `Math.trunc(Math.random() * 6) + 1`. Run `tsc` and write the error. Why can't TypeScript see that the formula only gives 1 to 6?
2. Fix it with `as DieFace`. Write in a comment what `as` promises, and who checks that promise.
3. Roll until you get a 6, like the JS part, with the `MAX_ROLLS` safety limit: log every roll that is not a 6, then `🎲 Got a 6 after <n> rolls` (`roll` for 1), or `😴 No 6 after 50 rolls`.
4. The JS part tested the limit with an impossible target: change the target from `6` to `7`. Run `tsc` and write the error. TypeScript proved that the loop could never find it. To test the limit here, set `MAX_ROLLS` to `1` and reload until you see `😴 No 6 after 1 roll`. Put `6` and `50` back.

### Task 4 — Until the right PIN

1. Select `.btn-unlock` and `.status`. Name the paragraph `const status = …` first: write the 2 errors. Why is the name taken? Rename it (`statusEl`).
2. In the click handler, ask with `prompt`. Hover over the answer and write its type: when is it `null`?
3. Users type spaces by mistake: compare the **trimmed** answer with `PIN`. Run `tsc` and write the error. Handle `null` with an `if` first: the user clicked **Cancel**, so stop asking at once, show `🔒 Unlock cancelled` with `.status--locked`.
4. The rest is like the JS part: one `while` loop whose condition checks "attempts left" **and** "not unlocked yet"; a wrong PIN logs `❌ Wrong PIN (<n> attempts left)`; at the end, `🔓 Unlocked after <n> attempt(s)` (`.status--ok`) or `🔒 Locked: too many attempts` (`.status--locked`). Remove the old class before you add the new one.
5. Try `PIN === Number(answer)` once: write the error. The JS part had a rule "compare as a string": what enforces it now?

| You type | Console | `.status` |
|---|---|---|
| `4242` | — | `🔓 Unlocked after 1 attempt(s)` (green) |
| ` 4242 ` (with spaces) | — | `🔓 Unlocked after 1 attempt(s)` (green) |
| `1111`, `4242` | `❌ Wrong PIN (2 attempts left)` | `🔓 Unlocked after 2 attempt(s)` (green) |
| `1111`, `0000`, `9999` | `❌ Wrong PIN (2 attempts left)` · `❌ Wrong PIN (1 attempts left)` · `❌ Wrong PIN (0 attempts left)` | `🔒 Locked: too many attempts` (red) |
| Cancel | — | `🔒 Unlock cancelled` (red) |

### Task 5 — `for` or `while`?

Answer the 4 questions of the JS part, then write case 4 in code, starting from 1 bacterium:

```
After 20 hours: 1048576 bacteria
```

## Rules

- Tasks 1–4: `while` loops (except the given `for` loop).
- Every `while` loop has a line that moves it toward its stop condition. No infinite loop, ever.
- The die uses the formula of the lesson, and `rollDie` returns a `DieFace`.
- The PIN is compared as a **string**, trimmed. `null` is handled with an `if`, never with `!`.
- No `any`. Never type `7`, `20` or `3050`: they come out of the loops.

## Expected result

`tsc` prints nothing. **Console** (Task 3 lines are random, so only their shape is fixed):

```
Week 1: put 100 DH in the jar
Week 2: put 100 DH in the jar
Week 3: put 100 DH in the jar
Week 4: put 100 DH in the jar
---
Week 1: put 100 DH in the jar
Week 2: put 100 DH in the jar
Week 3: put 100 DH in the jar
Week 4: put 100 DH in the jar
Month 1: 650 DH
Month 2: 1050 DH
Month 3: 1450 DH
Month 4: 1850 DH
Month 5: 2250 DH
Month 6: 2650 DH
Month 7: 3050 DH
🎉 Goal reached in 7 months (3050 DH)
Rolled a <1–5>
…
🎲 Got a 6 after <n> rolls
After 20 hours: 1048576 bacteria
```

**Page:** the 5 rows of the Task 4 table.

## Done when

- [ ] Task 1: the same 4 lines with `while`, and the "no update line" answer
- [ ] Task 2: the 7 months, and the 2 hover types explained
- [ ] Task 3: `DieFace`, the `number` error, `as` explained, the rolls, and the `7` error
- [ ] Task 4: the `status` clash, `string | null`, the `trim` error, Cancel handled, the PIN loop, and the `Number` error
- [ ] Task 5: 4 choices explained, and the bacteria loop
- [ ] Rules: no infinite loop, no `!`, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `1 attempt left` and `0 attempts left` correctly, and keep the button disabled for 10 seconds after `🔒 Locked` (`disabled` on the `HTMLButtonElement`, then `setTimeout`). Hover over `setTimeout` and write the type of what it returns (you'd need it to cancel the timer with `clearTimeout`).

## Hints

<details><summary>Task 2</summary>

A `const` keeps its literal type, a `let` gets the general type, because it will change ([TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let)).

</details>

<details><summary>Task 3</summary>

`Math.random()`, `*`, `Math.trunc` and `+` all give a `number`: TypeScript doesn't do the math to find the range. `as` tells TypeScript "trust me", and nobody checks it: if the formula were wrong (`* 7`), you'd get a `7` typed as a `DieFace` ([TS_S02 §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as), the warning). Comparing a `DieFace` with `7` can never be true: `TS2367`.

</details>

<details><summary>Task 4</summary>

In a script (no `import`/`export`), your top-level names share one scope with the browser's globals, and the DOM already has a global `status` ([TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes), the same problem with `name`). `prompt` returns `null` when the user clicks Cancel. After `if (answer === null) { …; return; }`, `answer` is a `string` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)).

</details>
