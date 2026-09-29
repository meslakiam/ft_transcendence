# 02.04 — Values & Variables: FitZone membership card

> **Main topic:** values, variables and the naming rules — [JS_S02.md §4](../../../md/JS_S02.md#4-values--variables)
> **Also uses:** template literals (S02 §10), `textContent` (S07 §2)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console + page

## Goal

You make the membership card of a gym member: first as plain values, then with well-named variables that you reuse and change. At the end the console prints the card and the page shows it. You train the difference between a value and a variable, and the naming rules, including the errors that bad names give.

## Revise first (10 min)

- [S02 §4 Values & Variables](../../../md/JS_S02.md#4-values--variables): what a value is, what a variable is, the naming rules, and the valid/invalid examples.
- [S02 §10 Template literals](../../../md/JS_S02.md#10-strings--template-literals): backticks and `${…}`.

## Starting point

- `index.html`: the gym page with an empty member card: `#card-name`, `#card-since`, `#card-price`. It loads `script.js` with `defer`.
- `style.css`: finished.
- `script.js`: a list of 10 names to check (Task 2), and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Values only

Log 3 values straight away, with **no variable**: the text `FitZone`, the number `2026`, and the expression `29 * 12`.

```
FitZone
2026
348
```

Answer in a comment: which of the 3 is an **expression** that makes a **new** value?

### Task 2 — Check the names

In `script.js` there is a list of 10 names. After each name, write one of:
- `❌ invalid` + the rule it breaks
- `⚠️ valid, bad style` + why
- `✅ good`

Then test the 4 names you marked `❌`, **one at a time**:
1. write `let <the name> = 1;` under the list (for `member name`, write `let member name = 'Salma';`)
2. reload and write the error message the console gives you next to the name
3. delete the line before you test the next one

While one bad line is in the file, look at the console: do the Task 1 lines still print? Write why in a comment.

### Task 3 — The member card

Create these variables with `let`. Use the good names from Task 2 when they fit.

| Name | Value |
|---|---|
| `firstName` | `'Salma'` |
| `lastName` | `'Bennani'` |
| `memberSince` | `2023` |
| `currentYear` | `2026` |
| `monthlyPrice` | `29` |
| `MAX_FREEZE_DAYS` | `30` |
| `yearsAsMember` | computed from 2 variables above |
| `yearlyPrice` | computed from `monthlyPrice` |

Print the card, one `console.log` per line:

```
=== FitZone member card ===
Name: Salma Bennani
Member for: 3 years
Monthly price: 29 DH
Yearly price: 348 DH
Max freeze: 30 days
```

### Task 4 — A new year, a new price

It's now 2027 and the price goes up to 35. Give `currentYear` and `monthlyPrice` their new values. **Don't** use `let` again: the variables already exist.

1. Log the 2 lines below **without** computing anything again:

```
--- 2027 ---
Member for: 3 years
Yearly price: 348 DH
```

The numbers are wrong! Write in a comment why `yearlyPrice` is still `348` after you changed `monthlyPrice`.

2. Fix it: give `yearsAsMember` and `yearlyPrice` their new values (same formulas as in Task 3), **before** the 2 log lines. Now they print:

```
--- 2027 ---
Member for: 4 years
Yearly price: 420 DH
```

### Task 5 — Show the card on the page

Fill the card with `textContent`, from your variables:

| Element | Text |
|---|---|
| `#card-name` | `Salma Bennani` |
| `#card-since` | `Member since 2023 · 4 years` |
| `#card-price` | `35 DH / month` |

## Rules

- Use `let` for every variable (`const` is for the next exercise, §6).
- Names in camelCase, except `MAX_FREEZE_DAYS`, a value that never changes.
- Outside Task 1, each raw value (`'Salma'`, `2023`, `29`…) is typed **once**. Everything else uses the variables.
- Never type a result (`3`, `348`, `4`, `420`). Compute it.
- Use template literals for text with values in it.

## Expected result

**Console:**

```
FitZone
2026
348
=== FitZone member card ===
Name: Salma Bennani
Member for: 3 years
Monthly price: 29 DH
Yearly price: 348 DH
Max freeze: 30 days
--- 2027 ---
Member for: 4 years
Yearly price: 420 DH
```

**Page:** the card shows `Salma Bennani`, `Member since 2023 · 4 years` and `35 DH / month`.

## Done when

- [ ] Task 1: 3 values logged, and the expression is named
- [ ] Task 2: all 10 names are marked, and the 4 error messages are written down, plus the "do the lines still print?" answer
- [ ] Task 3: the 6 card lines, with computed years and price
- [ ] Task 4: the "why is it still 348" comment, then the right 2027 lines
- [ ] Task 5: the page card is filled from the variables
- [ ] Rules: only `let`, each raw value typed once, no typed results

## Bonus (optional)

Salma's friend joins: `Karim Alaoui`, member since `2025`. Print his card **without copying the 6 `console.log` lines**: write a function `printCard()` (S03 §2) that logs the card from the variables, change the variables, and call it again. What happens to Salma's data? Write why in a comment.

## Hints

<details><summary>Task 1</summary>

`'FitZone'` and `2026` are values already. `29 * 12` is computed into a new value.

</details>

<details><summary>Task 2</summary>

The rules are in the list under **Naming rules** in [§4](../../../md/JS_S02.md#4-values--variables). A name that starts with an upper-case letter is valid, but by convention it's kept for classes (S14).

To check your 4 messages, the console should show:
`Unexpected identifier 'name'`, `Invalid or unexpected token`, `Unexpected token 'new'`, `Unexpected token '-'` (not in this order).

For the "do they still print?" question: a `SyntaxError` is found **before** any line runs.

</details>

<details><summary>Task 4</summary>

`yearlyPrice = monthlyPrice * 12` runs once: it stores the **value** `348` in the box, not the formula. Changing `monthlyPrice` later doesn't touch that box.

</details>

<details><summary>Task 5</summary>

`document.querySelector('#card-name').textContent = …` ([S07 §2](../../../md/JS_S07.md#2-selecting--manipulating-elements)).

</details>
