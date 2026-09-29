# 03.18 — The while Loop: Savings jar, dice and PIN

> **Main topic:** the `while` loop: only a condition, a counter you manage yourself, and the loop you use when you **don't know** how many iterations there will be — [JS_S03.md §18](../../../md/JS_S03.md#18-while-loop)
> **Also uses:** `Math.random` and `Math.trunc` (S03 §18, S12 §2), `prompt` (S02 §15), click events and `classList` (S07 §3, §8)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → console + page

## Goal

Three small features where you can't know the number of turns in advance: how many months until a savings goal, how many dice rolls until a 6, how many tries until the right PIN. You first turn a `for` loop into a `while` loop to see the parts move, then write the 3 features, each with a clear stop condition, and a safety limit where the loop could run forever.

## Revise first (10 min)

- [S03 §18 while Loop](../../../md/JS_S03.md#18-while-loop): the counter by hand, the dice example, the random formula, and the `for` vs `while` table.
- [S03 §15](../../../md/JS_S03.md#15-for-loop): the 3 parts of a `for` loop.

## Starting point

- `script.js`: a `for` loop to rewrite (Task 1), the savings constants, `MAX_ROLLS`, `PIN` and `MAX_ATTEMPTS`, and one `// TODO Task N` marker per task.
- `index.html`: a phone lock screen with a `.btn-unlock` button and a `.status` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. It has `.status--ok` (green) and `.status--locked` (red).

## Tasks

### Task 1 — `for` → `while`

Under `// TODO Task 1` there is a `for` loop. Write the **same** loop with `while`, right below it, and log a separator between them:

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
```

In a comment, show where each of the 3 parts of the `for` header went in your `while` version. Then: what happens if you forget the update line? **Don't run it.**

### Task 2 — Until the goal

The jar already has `START_SAVINGS` DH. Each month adds `MONTHLY` DH. Loop **while** the savings are under `GOAL`, and log each month. Then log how many months it took:

```
Month 1: 650 DH
Month 2: 1050 DH
Month 3: 1450 DH
Month 4: 1850 DH
Month 5: 2250 DH
Month 6: 2650 DH
Month 7: 3050 DH
🎉 Goal reached in 7 months (3050 DH)
```

Write in a comment why a `while` fits better here than a `for`. What would happen with `START_SAVINGS = 3000`?

### Task 3 — Until a 6 (random)

Roll a die (a random whole number from 1 to 6) until you get a 6. Log every roll that is **not** a 6, then the result:

```
Rolled a 3
Rolled a 1
Rolled a 5
🎲 Got a 6 after 4 rolls
```

(Your numbers will be different at every reload. Sometimes the first roll is a 6: then there is only the last line, `after 1 roll`… check you write `roll` for 1 and `rolls` otherwise.)

Add a safety limit: the loop also stops after `MAX_ROLLS` rolls, with the message `😴 No 6 after 50 rolls`. To test it, temporarily change the target from 6 to 7 (impossible), check the message, and put 6 back.

### Task 4 — Until the right PIN

When the user clicks `.btn-unlock`, ask for the PIN with `prompt`, up to `MAX_ATTEMPTS` times:
- right PIN → stop at once, show `🔓 Unlocked after <n> attempt(s)` in `.status` with the class `.status--ok`
- wrong PIN → log `❌ Wrong PIN (<n> attempts left)` and ask again
- all attempts used → show `🔒 Locked: too many attempts` with `.status--locked`

One `while` loop, whose condition checks **both** "attempts left" and "not unlocked yet". Remove the old status class before adding the new one.

| You type | Console | `.status` |
|---|---|---|
| `4242` | — | `🔓 Unlocked after 1 attempt(s)` (green) |
| `1111`, `4242` | `❌ Wrong PIN (2 attempts left)` | `🔓 Unlocked after 2 attempt(s)` (green) |
| `1111`, `0000`, `9999` | `❌ Wrong PIN (2 attempts left)` · `❌ Wrong PIN (1 attempts left)` · `❌ Wrong PIN (0 attempts left)` | `🔒 Locked: too many attempts` (red) |

### Task 5 — `for` or `while`?

In comments, choose `for` or `while` for each case, and say why in a few words:
1. print the 12 months of the year
2. read answers from the user until they type `quit`
3. add up all the values of an array
4. a bacteria colony doubles every hour: how many hours until it's over 1,000,000?

Then write case 4 in code, starting from 1 bacterium:

```
After 20 hours: 1048576 bacteria
```

## Rules

- Tasks 1–4: `while` loops (except the given `for` loop of Task 1).
- Every `while` loop has a line in its body that moves it toward its stop condition. No infinite loop, ever.
- The random die uses the formula of the lesson: `Math.trunc(Math.random() * 6) + 1`.
- The PIN is compared as a **string** (`prompt` gives a string, and `PIN` is a string).
- Never type `7`, `20` or `3050`: they must come out of the loops.

## Expected result

**Console** (Task 3 lines are random, so only their shape is fixed):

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

**Page:** the 3 rows of the Task 4 table.

## Done when

- [ ] Task 1: the same 4 lines with `while`, and the parts explained
- [ ] Task 2: the 7 months and the result, and the 2 answers
- [ ] Task 3: rolls until a 6, `roll` / `rolls`, and the safety limit tested
- [ ] Task 4: the PIN loop with 2 conditions, and the status on the page
- [ ] Task 5: 4 choices explained, and the bacteria loop
- [ ] Rules: no infinite loop, nothing typed that the loops compute

## Bonus (optional)

Fix `(1 attempts left)`: write `1 attempt left`, and `0 attempts left`. Then make the lock screen wait: after `🔒 Locked`, the button stays disabled (`btn.disabled = true`) and is enabled again 10 seconds later with `setTimeout` (S12 §11).

## Hints

<details><summary>Task 1</summary>

Initialization goes **before** the `while`. The condition goes in the `while ( )`. The update goes at the **end** of the body.

</details>

<details><summary>Task 2</summary>

`let savings = START_SAVINGS; let months = 0;` then `while (savings < GOAL) { savings += MONTHLY; months++; … }`. If the condition is already `false` at the start, the body never runs.

</details>

<details><summary>Task 3</summary>

Roll once before the loop, like the lesson. Inside the loop: log the roll, then roll again. Count every roll, including the last one. The safety check can go in the condition: `dice !== 6 && rolls < MAX_ROLLS`. After the loop, check **why** it stopped.

</details>

<details><summary>Task 4</summary>

`let attempts = 0; let unlocked = false;` inside the click handler. Condition: `attempts < MAX_ATTEMPTS && !unlocked`. In the body: `prompt`, `attempts++`, then compare with `PIN` using `===`.

</details>

