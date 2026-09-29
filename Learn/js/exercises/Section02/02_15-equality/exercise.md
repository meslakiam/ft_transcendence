# 02.15 — Equality `==` vs `===`: Quiz night

> **Main topic:** strict vs loose equality, `!==`, and `prompt()` that always returns a string — [JS_S02.md §15](../../../md/JS_S02.md#15-equality--vs-)
> **Also uses:** `else if` (S02 §15), `trim` / `toLowerCase` (S09 §21), click events and `classList` (S07 §3, §8)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → click **Start quiz** → popups + console + page

## Goal

You build a 3-question quiz with `prompt()`. The first version never accepts the right answer, because of a type problem. You fix it, compare every answer with `===` / `!==`, handle the Cancel button, and show the score on the page. You train why `===` is the rule and how to convert before you compare.

## Revise first (10 min)

- [S02 §15 Equality](../../../md/JS_S02.md#15-equality--vs-): the table, the `favourite` example with `prompt`, and the rule.
- [S02 §13 Coercion](../../../md/JS_S02.md#13-type-conversion--coercion): what `Number()` gives for text.
- [S09 §21 Strings — Part 2](../../../md/JS_S09.md#21-strings--part-2): `trim()` and `toLowerCase()`.

## Starting point

- `script.js`: a list of 10 expressions to predict (Task 1), and one `// TODO Task N` marker per task.
- `index.html`: the quiz page with a `.btn-start` button and a `.score` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.perfect` makes the score gold.

**The 3 questions:**

| # | Question (text for `prompt`) | Right answer | Points |
|---|---|---|---|
| 1 | `How many continents are there?` | `7` | 1 |
| 2 | `In which year did ES6 come out?` | `2015` | 2 |
| 3 | `Which keyword should you use by default: let, const or var?` | `const` | 1 |

## Tasks

### Task 1 — Predict, then check

Write your prediction after each expression in `script.js`, then log the 10 expressions in order and compare. For each wrong prediction, write the rule you missed.

| # | Expression |
|---|---|
| 1 | `'7' == 7` |
| 2 | `'7' === 7` |
| 3 | `0 == ''` |
| 4 | `0 === ''` |
| 5 | `null == undefined` |
| 6 | `null === undefined` |
| 7 | `'1' != 1` |
| 8 | `'1' !== 1` |
| 9 | `'' == false` |
| 10 | `NaN === NaN` |

### Task 2 — Question 1: the type bug

1. Ask question 1 with `prompt()` and store the answer, **without** converting it. Compare it with `=== 7`:
   - right: `✅ Correct! +1 point`
   - wrong: `❌ Wrong. The answer is 7.`
2. Reload and type `7`. It says wrong! Log `typeof` of the answer and write in a comment why.
3. Fix it by converting the answer with `Number()` **where you read it**. Keep `===`.

Also try: type ` 7 ` (with spaces), then click **Cancel**. Write what each one gives after `Number()`.

### Task 3 — Question 2: several answers

Ask question 2 (convert it). Use `if / else if / else` with `===`:

| Answer | Message |
|---|---|
| `2015` | `✅ Correct! +2 points` |
| `2009` | `❌ That's ES5. The answer is 2015.` |
| `1995` | `❌ That's when JavaScript was created. The answer is 2015.` |
| anything else | `❌ Wrong. The answer is 2015.` |

Then, with **one** `if` and `!==`: when the answer is not `2015`, also log `📖 Tip: re-read S02 §23`.

### Task 4 — Question 3: a text answer, and the score

1. Ask question 3. The answer is text: **don't** convert it with `Number()`.
2. If the user clicked **Cancel**, `prompt` returns `null`. Check that first, with `===`, and log `❌ Skipped.`
3. Else, clean the answer (remove spaces around it, make it lower case) and compare with `'const'`:
   - right: `✅ Correct! +1 point`
   - wrong: `❌ Wrong. The answer is const.`
4. Keep a `score` for the 3 questions (the points in the table), and log it at the end: `Score: 3 / 4`. The `4` is the total of the points, computed.

### Task 5 — Start button and page

1. Put the whole quiz (Tasks 2–4) inside the click handler of `.btn-start`, so the popups don't open on every reload. Each click starts a new quiz with the score at `0`.
2. Show the score in `.score`: `Score: 3 / 4`.
3. When the score is the maximum, add the class `.perfect`. When it isn't, remove it.

## Rules

- No `==` and no `!=` in the quiz code (only in Task 1).
- Numbers: convert with `Number()` once, where you read the answer.
- Text: `trim()` and `toLowerCase()` before you compare. Never `Number()`.
- Check `null` (Cancel) **before** you call a method on the answer.
- The `4` in `Score: … / 4` is computed from the points, not typed.

## Expected result

**Console, Task 1:**

```
true
false
true
false
true
false
false
true
true
false
```

**Quiz runs** (click **Start quiz**, then type the answers):

| Answers typed | Console | Page |
|---|---|---|
| `7`, `2015`, ` Const ` | `✅ Correct! +1 point` · `✅ Correct! +2 points` · `✅ Correct! +1 point` · `Score: 4 / 4` | `Score: 4 / 4` in gold |
| `6`, `2009`, `var` | `❌ Wrong. The answer is 7.` · `❌ That's ES5. The answer is 2015.` · `📖 Tip: re-read S02 §23` · `❌ Wrong. The answer is const.` · `Score: 0 / 4` | `Score: 0 / 4` |
| `7`, `1995`, *Cancel* | `✅ Correct! +1 point` · `❌ That's when JavaScript was created. The answer is 2015.` · `📖 Tip: re-read S02 §23` · `❌ Skipped.` · `Score: 1 / 4` | `Score: 1 / 4` |

Each `·` is a new console line. Run 1 then run 2 on the same page: the gold color goes away.

## Done when

- [ ] Task 1: 10 predictions written first, and the rules you missed
- [ ] Task 2: the `typeof` explanation, the fix with `Number()`, and the ` 7 ` / Cancel notes
- [ ] Task 3: 4 messages with `else if`, and the tip with `!==`
- [ ] Task 4: Cancel handled, the text answer cleaned, the score
- [ ] Task 5: the quiz runs on click, the page shows the score, `.perfect` on 4/4 only
- [ ] Rules: no `==` / `!=` in the quiz

## Bonus (optional)

Question 1 has a hole: **Cancel** gives `0` after `Number()`, so it says `Wrong`, not `Skipped`. Fix it: check `null` on the raw answer first, like question 3. And an empty answer (OK with nothing typed) gives `0` too: skip it as well.

## Hints

<details><summary>Task 1</summary>

`==` converts both sides, then compares. `===` never converts: if the types are different, the answer is `false`. `NaN` is the only value that is not equal to itself (S12 §1 has the right way to check it).

</details>

<details><summary>Task 2</summary>

Everything a user types in a popup is text. Look at the `favourite` example in [§15](../../../md/JS_S02.md#15-equality--vs-).

</details>

<details><summary>Task 4</summary>

`answer.trim().toLowerCase()` fails on `null`: `null` has no methods. That's why the `null` check comes first, in its own `if`, and the cleaning goes in the `else`.

</details>

<details><summary>Task 5</summary>

Declare `let score = 0;` **inside** the handler, so every click starts again from 0.

</details>
