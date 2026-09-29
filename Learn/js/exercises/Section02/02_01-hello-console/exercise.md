# 02.01 — Hello World & the Console: Café Luna order

> **Main topic:** the console and `alert` — [JS_S02.md §1](../../../md/JS_S02.md#1-hello-world--the-console)
> **Also uses:** `const` variables (S02 §4), template literals (S02 §10), `if` (S02 §11)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome (or Live Server) → console

## Goal

You take one café order, first in the DevTools console, then in `script.js`. At the end the console prints a small receipt, and the page shows one welcome popup. You train the two ways to use the console: typing code into it, and reading what your file logs, including errors.

## Revise first (10 min)

- [§1 Hello World & the Console](../../../md/JS_S02.md#1-hello-world--the-console): how to open the console. The console shows the value of an expression by itself. `alert` makes a popup.
- [§3 Linking a JS File](../../../md/JS_S02.md#3-linking-a-js-file): in a file, nothing shows unless you use `console.log()`.
- [§10 Template literals](../../../md/JS_S02.md#10-strings--template-literals): backticks and `${…}`.
- [§20 Statements vs Expressions](../../../md/JS_S02.md#20-statements-vs-expressions): read it before Task 1.

## Starting point

- `index.html`: the café page, with the menu and the prices. It already loads `script.js`. You don't need to change it.
- `style.css`: finished. You don't need to change it.
- `script.js`: one `// TODO Task N` marker per task. Task 1 has blanks for your answers. Task 5 has a broken line, commented out.

Open the console with **F12** or **Ctrl + Shift + J** (Mac: **Cmd + Option + J**).

## Tasks

### Task 1 — The console as a calculator (no file)

Don't write any code in `script.js` for this task. Type each line straight into the console and press Enter:

| You type | The console shows |
|---|---|
| `3.5 + 2 + 4.25` | `9.75` |
| `const total = 3.5 + 2 + 4.25` | `undefined` |
| `total` | `9.75` |
| `20 - total` | `10.25` |
| `alert('Order ready!')` | a popup. After you click OK, it shows `undefined` |

Then fill in the blanks under `// TODO Task 1` in `script.js` with what you saw, as comments. Add one more comment line that explains why `const total = …` shows `undefined` but `total` shows `9.75`.

Last, reload the page and type `total` again. Write in a comment what happens and why. Do this before you start Task 2.

### Task 2 — Move the order into the file

In `script.js`, create these `const` variables:

| Name | Value |
|---|---|
| `lattePrice` | `3.50` |
| `croissantPrice` | `2.00` |
| `juicePrice` | `4.25` |
| `total` | the sum of the three prices (compute it, don't type `9.75`) |

Reload the page. The console stays **empty**. That is expected: a file shows nothing without `console.log()`.

Now log `total` alone, then the three prices in **one** `console.log` call (separate the values with commas):

```
9.75
3.5 2 4.25
```

Look: you wrote `3.50` and `2.00`, but the console prints `3.5` and `2`. For JavaScript these are the same number.

### Task 3 — Print the receipt

Create two more `const` variables: `cafeName` = `'Café Luna'` and `orderNumber` = `12`.

Print the receipt with **one `console.log` per line**. Every line is a template literal that uses the variables. Don't type the prices or the name in the text:

```
☕ Café Luna — Order #12
Latte: 3.5
Croissant: 2
Orange juice: 4.25
Total: 9.75
```

### Task 4 — Welcome popup

Create `const cafeStatus = 'open';`.

If `cafeStatus` is `'open'`, show this popup with `alert` (build it with a template literal):

```
Welcome to Café Luna! Your order #12 is ready ☕
```

Test it: change `cafeStatus` to `'closed'` and reload. There is no popup. Then set it back to `'open'`.

### Task 5 — Read an error in the console

Under `// TODO Task 5` there is a broken line. Remove the `//` at its start and reload.

1. The console shows a red error. In a comment, write down the **error type**, the **message** and the **line number** the console gives you (`script.js:NN`).
2. Click the `script.js:NN` link in the console. DevTools jumps to the bad line.
3. Fix the bug in your file (change only the bug, not the rest of the line). Reload. The console now shows:

```
Change from 20: 10.25
```

## Rules

- Everything the file prints goes through `console.log()` (or `alert` in Task 4). Don't use `document` or change the page.
- Use `const` for every variable. No value changes.
- Use template literals for all text that has values in it. No `+` to join strings.
- Never type the results `9.75` or `10.25` in `script.js` (except in your Task 1 comments). Compute them.
- Only one `alert` in the file: the Task 4 one.

## Expected result

When you reload the page, the console shows exactly this, and nothing else:

```
9.75
3.5 2 4.25
☕ Café Luna — Order #12
Latte: 3.5
Croissant: 2
Orange juice: 4.25
Total: 9.75
Change from 20: 10.25
```

The popup `Welcome to Café Luna! Your order #12 is ready ☕` shows up after the receipt lines. `Change from 20: 10.25` shows after you click OK.

## Done when

- [x] Task 1: all the blanks are filled, plus the two "why" comments
- [x] Task 2: the console is empty before you add `console.log`, then shows `9.75` and `3.5 2 4.25`
- [x] Task 3: the 5 receipt lines are exactly like the example
- [x] Task 4: the popup shows when `'open'`, and doesn't show when `'closed'`
- [x] Task 5: the error is written down and fixed, and the change line shows
- [x] Rules: only `const`, no `+` between strings, no typed results, one `alert`

## Bonus (optional)

Add an `else` to Task 4. When the café is closed, don't show a popup. Print `Sorry, Café Luna is closed.` with `console.error()` (you used it in S16). Set `cafeStatus` to `'closed'` and see how it looks in the console: red, with an icon. Then set it back to `'open'`.

## Hints

<details><summary>Task 1</summary>

The console shows the value of what you type. A `const` declaration is a **statement**, not an expression, so it has no value to show. See [§20](../../../md/JS_S02.md#20-statements-vs-expressions). `alert(...)` makes the popup, but it gives back no value.
For the reload question: what you typed in the console was not in `script.js`.

</details>

<details><summary>Task 2</summary>

`console.log` can take many values: `console.log(a, b, c)`. It prints them on one line with spaces between them.

</details>

<details><summary>Task 3</summary>

Anything can go inside `${…}`: a variable or an expression. See the `jonasNew` example in [§10](../../../md/JS_S02.md#10-strings--template-literals).

</details>

<details><summary>Task 4</summary>

It's the same shape as the lesson's `if (javascript === 'amazing') alert(...)` in [§1](../../../md/JS_S02.md#1-hello-world--the-console). Use `===`.

</details>

<details><summary>Task 5</summary>

Read the red message word by word. It names the thing JavaScript can't find. Compare that name with the names you created in Task 2.

</details>

## Review notes

**2026-09-24 · 86/100 → 100/100 after the fixes**

- In `const total = a + b`, the value comes from the **right** side of `=`. The name is on the left.
- A space or accent in a string is part of the output: `'Cafe'` ≠ `'Café'`, and `order#12` ≠ `order #12`. Always compare your output with the expected output, character by character.
- When you finish testing a case (`'closed'`), set the code back to the state the task asks for (`'open'`).
- When you read an error, write down all 3 parts: type (`ReferenceError`), message (`totl is not defined`), place (`script.js:45`).
- In the console, `alert(...)` also shows `undefined` after you click OK: it gives back no value.
