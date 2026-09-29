# 03.07 — Challenge #1 (functions): Streamer of the month

> **Main topic:** the idea behind Challenge #1: an arrow function for the average, a function that decides the winner with a "at least double" rule, and the same variables reused with `let` for new data — [JS_S03.md §7](../../../md/JS_S03.md#7-challenge-1--gymnastics-functions)
> **Also uses:** arrow functions and function expressions (S03 §3–4), `return` values (S03 §6), `else if` (S02 §15)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

Two streamers, Nora and Sami, compete for the "streamer of the month" badge. The badge is given only to a streamer whose average viewers is **at least double** the other's. You write the functions of the challenge, run 3 months of data, then make the function general (any names, any factor) and use its return value to count the badges.

## Revise first (10 min)

- [S03 §7 Challenge #1](../../../md/JS_S03.md#7-challenge-1--gymnastics-functions): `calcAverage`, `checkWinner`, and the 2 data sets.
- [S03 §6 Reviewing Functions](../../../md/JS_S03.md#6-reviewing-functions): returning different values from different branches.

## Starting point

- `script.js`: the viewers of each month in a comment, and one `// TODO Task N` marker per task.
- `index.html`: the 2 streamers (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**Viewers of the 3 streams of each month:**

| Month | Nora | Sami |
|---|---|---|
| July | 120, 90, 150 | 50, 70, 60 |
| August | 80, 100, 90 | 150, 140, 160 |
| September | 30, 45, 30 | 200, 180, 190 |

## Tasks

### Task 1 — The average

Write `calcAverage(a, b, c)` as a **one-line arrow** function.

`calcAverage(120, 90, 150)` → `120` · `calcAverage(50, 70, 60)` → `60`

### Task 2 — Who gets the badge?

Write `checkBadge(avgNora, avgSami)` as a function **expression**. It logs one line:
- Nora's average is at least double Sami's → `Nora wins the badge 🏆 (120 vs. 60)` (the winner's average first)
- Sami's average is at least double Nora's → `Sami wins the badge 🏆 (190 vs. 35)`
- else → `No badge this month...`

### Task 3 — 3 months, the same variables

Declare `let avgNora` and `let avgSami` **once**. For each month, give them the new averages (with `calcAverage`), then call `checkBadge`:

```
Nora wins the badge 🏆 (120 vs. 60)
No badge this month...
Sami wins the badge 🏆 (190 vs. 35)
```

July is an edge case: 120 is **exactly** double 60. Change `>=` to `>` in `checkBadge`, reload, and write in a comment what changes and why. Put `>=` back.

### Task 4 — Make it general

`checkBadge` only works for Nora and Sami with a factor of 2. Write `checkWinner(name1, avg1, name2, avg2, factor)`:
- it logs `<name> wins (<winner avg> vs. <loser avg>, ×<factor> rule)`, or `No winner (×<factor> rule)`
- it **returns** the winner's name, or `'none'`

Log the return value of these 3 calls:

```
Sami wins (150 vs. 90, ×1.5 rule)
Sami
No winner (×2 rule)
none
Lina wins (40 vs. 40, ×1 rule)
Lina
```

The calls are `checkWinner('Nora', 90, 'Sami', 150, 1.5)`, `checkWinner('Nora', 90, 'Sami', 150, 2)` and `checkWinner('Lina', 40, 'Omar', 40, 1)`.

The last one is wrong: it's a draw, but Lina "wins". Answer in a comment:
1. Why does the first branch win in a draw?
2. The challenge says "ignore draws". With a factor of `2`, can both conditions ever be `true` at the same time? (Try a few numbers.)

### Task 5 — Count the badges

Start with `let noraBadges = 0;` and `let samiBadges = 0;`. For the 3 months, call `checkWinner` with factor `2` (compute the averages **inside** the calls), and use its **return value** to add 1 to the right counter. Then log the count:

```
Nora wins (120 vs. 60, ×2 rule)
No winner (×2 rule)
Sami wins (190 vs. 35, ×2 rule)
Badges this quarter: Nora 1 · Sami 1
```

## Rules

- `calcAverage` is a one-line arrow. `checkBadge` and `checkWinner` are function expressions.
- `avgNora` and `avgSami` are declared once with `let`, then only reassigned.
- `checkWinner` has one `return` per branch.
- Task 5: the counters change only from the return value of `checkWinner`, never by reading the averages again.

## Expected result

```
Nora wins the badge 🏆 (120 vs. 60)
No badge this month...
Sami wins the badge 🏆 (190 vs. 35)
Sami wins (150 vs. 90, ×1.5 rule)
Sami
No winner (×2 rule)
none
Lina wins (40 vs. 40, ×1 rule)
Lina
Nora wins (120 vs. 60, ×2 rule)
No winner (×2 rule)
Sami wins (190 vs. 35, ×2 rule)
Badges this quarter: Nora 1 · Sami 1
```

## Done when

- [ ] Task 1: one-line arrow `calcAverage`
- [ ] Task 2: `checkBadge` with 3 branches
- [ ] Task 3: 3 months with the same `let` variables, and the `>` vs `>=` comment
- [ ] Task 4: `checkWinner` logs and returns, and the 2 answers about draws
- [ ] Task 5: badges counted from the return values
- [ ] Rules: the right kind for each function

## Bonus (optional)

Fix the draw in `checkWinner`: when both averages are equal, log `Draw (×1 rule)` and return `'draw'`. Where must this check go in the `if / else if` chain, and why?

## Hints

<details><summary>Task 2</summary>

"Nora's average is at least double Sami's" → `avgNora >= 2 * avgSami`. It's the same shape as `checkWinner` in [§7](../../../md/JS_S03.md#7-challenge-1--gymnastics-functions).

</details>

<details><summary>Task 4</summary>

With `factor` = `1`, the first condition is `avg1 >= avg2`. In a draw, it's `true`, and the `else if` is never checked.
With `factor` = `2`: if `a >= 2b` and `b >= 2a`, then `a >= 4a`. For which numbers is that true?

</details>

<details><summary>Task 5</summary>

`const winner = checkWinner(…);` then `if (winner === 'Nora') noraBadges++;` and the same for Sami.

</details>
