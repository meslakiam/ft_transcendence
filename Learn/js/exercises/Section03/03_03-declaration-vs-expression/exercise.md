# 03.03 — Function Declarations vs Expressions: Currency converter

> **Main topic:** function declaration vs function expression, hoisting, and "functions are values" — [JS_S03.md §3](../../../md/JS_S03.md#3-function-declarations-vs-expressions)
> **Also uses:** `toFixed` (S02 §12), arrays (S03 §8), `typeof` (S02 §5)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A travel app converts dirhams (MAD) to euros and dollars. You write one converter as a **declaration** and one as an **expression**, then find out what really changes: one can be called before it's written, the other can't. Then you treat the functions as values: you store them, compare them, put them in an array, and hit the classic "forgot the `()`" bug.

## Revise first (10 min)

- [S03 §3 Function Declarations vs Expressions](../../../md/JS_S03.md#3-function-declarations-vs-expressions): the 2 syntaxes, hoisting, the `ReferenceError`, and "functions are values".
- [S03 §6 Reviewing Functions](../../../md/JS_S03.md#6-reviewing-functions): the table of the 3 types.

## Starting point

- `script.js`: 2 rates, `EUR_RATE` and `USD_RATE`, and one `// TODO Task N` marker per task. **The Task 2 marker is above the Task 1 marker**: that's on purpose.
- `index.html`: a converter card (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

All amounts are shown with **2 decimals** (`toFixed(2)`).

## Tasks

### Task 1 — One of each

Under `// TODO Task 1`:
- write `madToEur(amount)` as a function **declaration**: it returns `amount × EUR_RATE`
- write `madToUsd(amount)` as a function **expression** stored in a `const`: it returns `amount × USD_RATE`

Log:

```
100 MAD = 9.20 EUR
100 MAD = 10.00 USD
```

### Task 2 — Call them before they exist

Under `// TODO Task 2` (above your functions), log 2 lines: `250 MAD` in EUR with `madToEur`, and `250 MAD` in USD with `madToUsd`.

1. Reload. The first line works, then a red error. Write its **type** and **message** in a comment.
2. Write in a comment why the declaration can be called before its line, but the expression can't.
3. Comment out the USD line. The file runs again, and the first line of the console is:

```
250 MAD = 23.00 EUR
```

4. Now move the EUR line **above the 2 rates** (the very top of the file) and reload. It fails too, but this time the error names `EUR_RATE`. Write the message and explain why the function is ready but the rate is not. Then move the line back under `// TODO Task 2`.

### Task 3 — Functions are values

Under `// TODO Task 3`:
1. Log `typeof madToEur` and `typeof madToUsd`.
2. Store `madToUsd` in a new `const convert` (**no** `()`), and call `convert(250)`.
3. Log `convert === madToUsd`.

```
function function
250 MAD = 25.00 USD
true
```

Write in a comment: how many functions exist now, one or two?

### Task 4 — The forgotten `()`

Log this line exactly: `` `Result: ${madToEur}` ``. Write in a comment what you see, and why. Then fix it so it logs `Result: 92.00` for `1000` MAD.

```
Result: 92.00
```

### Task 5 — Functions in an array

Create `const converters = [madToEur, madToUsd];`. Using **only** the array (not the names), log:

```
40 MAD = 3.68 EUR
40 MAD = 4.00 USD
```

## Rules

- `madToEur` is a declaration, `madToUsd` is an expression. Don't change their type.
- Never type a converted amount (`9.20`, `23.00`…). Compute it.
- Task 5 uses `converters[0]` and `converters[1]`, never the function names.

## Expected result

```
250 MAD = 23.00 EUR
100 MAD = 9.20 EUR
100 MAD = 10.00 USD
function function
250 MAD = 25.00 USD
true
Result: 92.00
40 MAD = 3.68 EUR
40 MAD = 4.00 USD
```

(The broken `Result:` line from Task 4 is not in the final output.)

## Done when

- [ ] Task 1: one declaration, one expression, and the 2 lines
- [ ] Task 2: both errors written down, the hoisting "why", and the `EUR_RATE` explanation
- [ ] Task 3: `typeof`, `convert`, `true`, and "one or two functions?"
- [ ] Task 4: the forgotten `()` explained and fixed
- [ ] Task 5: 2 lines from the array
- [ ] Rules: types not changed, no typed results

## Bonus (optional)

Add a third converter with `var`: `var madToGbp = function (amount) { return amount * 0.08; };`, and call it at the top of the file, like in Task 2. The error is **different** from the `const` one. Write both messages side by side and explain the difference with hoisting and the TDZ ([S08](../../../md/JS_S08.md)).

## Hints

<details><summary>Task 2</summary>

Declarations are **hoisted**: the engine sets them up before the first line runs. A `const` exists too, but you can't touch it until its line has run.
For step 4: the declaration `madToEur` is ready, so the call works. But the line **inside** it, `amount * EUR_RATE`, runs right now, and `EUR_RATE` is a `const` whose line hasn't run yet. Hoisting the function doesn't hoist the values it uses.

</details>

<details><summary>Task 3</summary>

`const convert = madToUsd;` copies a **reference** to the same function, like two labels on one box.

</details>

<details><summary>Task 4</summary>

`madToEur` is the function itself. `madToEur(1000)` is the **result** of calling it. In a template literal, a function becomes its source code as text.

</details>

<details><summary>Task 5</summary>

`converters[1]` is a function, so you can call it: `converters[1](40)`.

</details>
