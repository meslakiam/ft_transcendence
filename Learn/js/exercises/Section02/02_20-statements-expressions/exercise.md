# 02.20 — Statements vs Expressions: Weather card

> **Main topic:** an expression produces a value, a statement does something; only expressions can go inside `${}` — [JS_S02.md §20](../../../md/JS_S02.md#20-statements-vs-expressions)
> **Also uses:** template literals (S02 §10), ternary (S02 §21), `toUpperCase` (S09 §21), DOM `textContent` and `classList` (S07 §2, §8)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console + page

## Goal

You build the text of a weather card. First you sort 11 pieces of code into expressions and statements, and prove it in the console. Then you write the card with only expressions inside `${}`, and solve the classic problem "I want an `if` inside my template literal" in two ways. At the end the card shows on the page.

## Revise first (10 min)

- [S02 §20 Statements vs Expressions](../../../md/JS_S02.md#20-statements-vs-expressions): the definitions and "why it matters".
- [S02 §21 Ternary Operator](../../../md/JS_S02.md#21-ternary-operator): the ternary is an **expression**.
- [S02 §1 The console](../../../md/JS_S02.md#1-hello-world--the-console): the console shows the value of what you type.

## Starting point

- `script.js`: the weather data (4 `const`), the list of 11 pieces to sort (Task 1), and one `// TODO Task N` marker per task.
- `index.html`: the weather card: `.card`, `.card__city`, `.card__temp`, `.card__advice`. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.card--rain` gives the card a rainy look.

Formula: °F = °C × 9 ÷ 5 + 32.

## Tasks

### Task 1 — Sort the pieces

In `script.js`, write `E` (expression) or `S` (statement) after each of the 11 pieces:

| # | Code |
|---|---|
| 1 | `24` |
| 2 | `'Casablanca'` |
| 3 | `tempC * 9 / 5 + 32` |
| 4 | `const unit = 'C'` |
| 5 | `tempC < 10` |
| 6 | `if (tempC < 10) { console.log('Cold'); }` |
| 7 | `isRaining && !hasUmbrella` |
| 8 | `city.toUpperCase()` |
| 9 | `let advice` |
| 10 | `tempC < 10 ? 'jacket' : 't-shirt'` |
| 11 | `switch (city) { case 'Ifrane': console.log('Snow?'); }` |

### Task 2 — Prove it in the console

Open the page, then the console. The data of `script.js` is available there (`tempC`, `city`…). For each piece, type:

```
`Value: ${ <the piece> }`
```

- an **expression** gives a string, like `'Value: 42.8'`
- a **statement** gives a red `SyntaxError`

Check your `E` / `S` from Task 1. For each statement, write the error message next to it. There are 4 statements, and 4 messages to write down.

### Task 3 — The report, with expressions only

Log 3 lines. Each value is an expression **inside** `${}`, with no helper variable:

```
Ifrane: 6°C (42.8°F)
Cold: true
Buy an umbrella: true
```

- `Cold` is `true` under 10 °C
- `Buy an umbrella` is `true` when it rains **and** you don't have one

### Task 4 — "I want an `if` in my string"

You want: `Advice: wear a jacket 🧥` under 10 °C, else `Advice: t-shirt weather 😎`.

You saw in Task 2 that an `if` can't go inside `${}`. Write it two ways, and log both lines:

1. **With a statement, outside**: declare `let advice;`, set it with an `if / else`, then use `${advice}`.
2. **With an expression, inside**: a ternary directly in `${}`.

```
Advice: wear a jacket 🧥
Advice: wear a jacket 🧥
```

### Task 5 — The card on the page

- `.card__city`: the city in upper case (`IFRANE`)
- `.card__temp`: `6°C`
- `.card__advice`: the advice (use your ternary version)
- when it rains, add `.card--rain` to `.card`. Use an `if` **statement** here: it's not inside a template literal, so a statement is fine.

Then change the data to `'Marrakech'`, `31`, `false`, `true` and reload. Everything must update from the data only.

## Rules

- Inside `${}`: only expressions. No helper variable in Task 3.
- Task 4: one version with `if / else` outside the string, one with a ternary inside.
- Don't type `42.8`, `IFRANE`, `true`… Compute everything from the 4 `const`.
- The page changes only through `textContent` and `classList`.

## Expected result

**Console** (Ifrane data):

```
Ifrane: 6°C (42.8°F)
Cold: true
Buy an umbrella: true
Advice: wear a jacket 🧥
Advice: wear a jacket 🧥
```

**Console** (Marrakech data):

```
Marrakech: 31°C (87.8°F)
Cold: false
Buy an umbrella: false
Advice: t-shirt weather 😎
Advice: t-shirt weather 😎
```

**Page:** `IFRANE`, `6°C`, `wear a jacket 🧥`, rainy look. With the Marrakech data: `MARRAKECH`, `31°C`, `t-shirt weather 😎`, sunny look.

## Done when

- [ ] Task 1: 11 pieces marked `E` or `S`
- [ ] Task 2: each piece tested in the console, and the 4 error messages written down
- [ ] Task 3: 3 lines with expressions only
- [ ] Task 4: the same advice two ways
- [ ] Task 5: the card shows the data, and updates with the Marrakech data
- [ ] Rules: no statement inside `${}`

## Bonus (optional)

A function call is an expression, a function declaration is a statement. Write `function formatTemp(celsius) { … }` that returns `'6°C (42.8°F)'`, and use it inside `${}` in Task 3. Then, in the console, type `` `${function test() {}}` ``. It works! Why? (Hint: here `function` is not at the start of a statement.)

## Hints

<details><summary>Task 1</summary>

Ask: "can I put it on the right side of `const x = …`?" If yes, it's an expression. `const x = if (…) {…}` makes no sense, `const x = tempC < 10` does.

</details>

<details><summary>Task 2</summary>

Don't type the `;` at the end of a piece. One of the 4 statements gives a message about a missing `}` instead of an "unexpected token": that's still a `SyntaxError`, just found in a different place.

</details>

<details><summary>Task 3</summary>

`${tempC * 9 / 5 + 32}`: `*` and `/` run before `+`, left to right, so no `( )` are needed.

</details>

<details><summary>Task 4</summary>

Version 1 is the `drink2` example of [§21](../../../md/JS_S02.md#21-ternary-operator). Version 2 is the last line of that example.

</details>
