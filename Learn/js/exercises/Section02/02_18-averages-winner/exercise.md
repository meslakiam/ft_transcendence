# 02.18 — Challenge #3 (averages + winner): Hackathon finals

> **Main topic:** the idea behind Challenge #3: compute averages, then pick a winner with `if / else if / else` and conditions joined with `&&` (a minimum score, a draw) — [JS_S02.md §18](../../../md/JS_S02.md#18-challenge-3--gymnastics-teams)
> **Also uses:** functions (S03 §2–4), logical operators (S02 §17), precedence (S02 §8)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

Every year, two teams, Alpha and Beta, meet in a hackathon final. 3 judges give each team a score out of 10. The team with the best average wins, but only with an average of at least 7, and a draw only counts if both teams reach 7. You write the average function and the winner logic, run 5 finals, then break the logic on purpose to see why every condition is there.

## Revise first (10 min)

- [S02 §18 Challenge #3](../../../md/JS_S02.md#18-challenge-3--gymnastics-teams): the 4 branches of the final solution.
- [S03 §7 Challenge #1 (functions)](../../../md/JS_S03.md#7-challenge-1--gymnastics-functions): `calcAverage` as a function.
- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): where `===` and `>=` are in the list.

## Starting point

- `script.js`: the constant `MIN_AVERAGE` (`7`), the judges' scores of each final in a comment, and one `// TODO Task N` marker per task.
- `index.html`: a trophy page (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The scores** (3 judges each):

| Final | Alpha | Beta |
|---|---|---|
| 2023 | 8, 7, 9 | 6, 9, 7.5 |
| 2024 | 6, 8, 7 | 9, 8, 8.5 |
| 2025 | 7, 6, 8 | 7.5, 6.5, 7 |
| 2026 | 9, 4, 5 | 5, 5, 5 |
| 2027 | 6, 5, 7 | 6, 6, 6 |

## Tasks

### Task 1 — The average

Write `calcAverage(a, b, c)`: it returns the average of 3 scores, as a number.

`calcAverage(8, 7, 9)` → `8` · `calcAverage(6, 9, 7.5)` → `7.5`

### Task 2 — The winner

Write `announceWinner(year, avgAlpha, avgBeta)`. It logs 2 lines: the averages, then the result.

| # | When | Second line |
|---|---|---|
| 1 | Alpha has the higher average **and** at least `MIN_AVERAGE` | `🏆 Alpha wins by <gap> points!` |
| 2 | Beta has the higher average **and** at least `MIN_AVERAGE` | `🏆 Beta wins by <gap> points!` |
| 3 | same average **and** both at least `MIN_AVERAGE` | `🤝 Both teams win!` |
| 4 | anything else | `😭 No winner this year.` |

The `<gap>` is the difference between the two averages (always positive).

`announceWinner(2023, 8, 7.5)` logs:

```
Final 2023 — Alpha: 8, Beta: 7.5
🏆 Alpha wins by 0.5 points!
```

### Task 3 — 5 finals

Call `announceWinner` once per final. Compute each average **inside** the call with `calcAverage` and the scores of the table. Don't store the averages in variables.

```
Final 2023 — Alpha: 8, Beta: 7.5
🏆 Alpha wins by 0.5 points!
Final 2024 — Alpha: 7, Beta: 8.5
🏆 Beta wins by 1.5 points!
Final 2025 — Alpha: 7, Beta: 7
🤝 Both teams win!
Final 2026 — Alpha: 6, Beta: 5
😭 No winner this year.
Final 2027 — Alpha: 6, Beta: 6
😭 No winner this year.
```

### Task 4 — Why is each condition there?

Make each change below **alone**, run, write in a comment what goes wrong and for which year, then undo it:

1. In branch 1, remove `&& avgAlpha >= MIN_AVERAGE`.
2. In branch 3, write the draw condition as `avgAlpha === avgBeta >= MIN_AVERAGE` (one `>=` for both, "to save time"). Before you run it, predict what 2025 prints. Then explain the result with the precedence list.
3. Put branch 3 **first** (before branch 1). Does any result change? Why, or why not?

## Rules

- `calcAverage` returns a number. It never logs.
- The number `7` is never typed in your code: use `MIN_AVERAGE`.
- One `if / else if / else if / else` in `announceWinner`.
- The gap is computed, never typed.
- Task 3: 5 calls, averages computed inside the calls.

## Expected result

```
Final 2023 — Alpha: 8, Beta: 7.5
🏆 Alpha wins by 0.5 points!
Final 2024 — Alpha: 7, Beta: 8.5
🏆 Beta wins by 1.5 points!
Final 2025 — Alpha: 7, Beta: 7
🤝 Both teams win!
Final 2026 — Alpha: 6, Beta: 5
😭 No winner this year.
Final 2027 — Alpha: 6, Beta: 6
😭 No winner this year.
```

## Done when

- [ ] Task 1: `calcAverage` returns the right numbers
- [ ] Task 2: the 4 branches, with `&&` and `MIN_AVERAGE`
- [ ] Task 3: the 5 finals give the expected result
- [ ] Task 4: the 3 changes are tested and explained, then undone
- [ ] Rules: no typed `7`, no typed gap

## Bonus (optional)

A third team, Gamma, joins in 2028: Alpha `8, 8, 8`, Beta `9, 7, 8`, Gamma `7, 9, 9.5`. Write `announceWinner3(year, avgA, avgB, avgC)`: a team wins if its average is **higher than both others** and at least `MIN_AVERAGE`. Keep it to one `if / else if / … / else`. What prints for 2028?

## Hints

<details><summary>Task 1</summary>

`( )` around the sum: without them, only `c` is divided by 3 ([§8](../../../md/JS_S02.md#8-operator-precedence)).

</details>

<details><summary>Task 2</summary>

Branch 1 is `avgAlpha > avgBeta && avgAlpha >= MIN_AVERAGE`. The gap in branch 1 is `avgAlpha - avgBeta`; in branch 2, the other way around.

</details>

<details><summary>Task 4</summary>

1. 2026: Alpha has the higher average, but is it high enough?
2. `>=` is above `===` in the list, so it runs first. What is `avgBeta >= MIN_AVERAGE`? Then, is `7 === true`?
3. When branch 3 is true, can branch 1 or 2 also be true? The branches never overlap, so their order doesn't change the result here.

</details>
