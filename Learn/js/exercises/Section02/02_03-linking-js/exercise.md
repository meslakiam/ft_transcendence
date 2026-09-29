# 02.03 — Linking a JS File: Bus 42 stop screen

> **Main topic:** inline `<script>` vs an external JS file — [JS_S02.md §3](../../../md/JS_S02.md#3-linking-a-js-file)
> **Also uses:** `textContent` (S07 §2), `defer` (S13 §18), template literals (S02 §10)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A bus stop screen shows when the next bus comes. You start with an inline script, then move the code into external files and link them yourself. You break the page three times on purpose (wrong order, wrong place, wrong file name) and read what the console tells you each time.

## Revise first (10 min)

- [S02 §3 Linking a JS File](../../../md/JS_S02.md#3-linking-a-js-file): inline script vs `<script src="…">`. In a file, nothing shows unless you use `console.log()`.
- [S02 §1 The console](../../../md/JS_S02.md#1-hello-world--the-console): the console shows the value of an expression, a file doesn't.
- [S13 §18 defer & async](../../../md/JS_S13.md#18-efficient-script-loading-defer--async): the table. When does a script run? In which order?

## Starting point

- `index.html`: the stop screen. It has **no** `<script>` tag yet: adding them is your job. The markers `<!-- TODO … -->` show where. The screen has 3 elements: `.line`, `.next-bus` and `.after`.
- `script.js` and `data.js`: empty files with one `// TODO Task N` marker per task.
- `style.css`: finished. You don't need to change it.

## Tasks

### Task 1 — Inline script

In `index.html`, just before `</body>`, add a `<script>` block (no `src`) with these 3 lines:

```js
console.log('Hello from the inline script');
7 + 15;
console.log(7 + 15);
```

Open the page. The console shows only 2 lines:

```
Hello from the inline script
22
```

Write an HTML comment next to the script (`<!-- … -->`): why does the line `7 + 15;` show nothing, when the same line typed in the console shows `22`?

### Task 2 — Move it to an external file

1. Delete the inline `<script>` block (and your comment).
2. In `script.js`, create these 4 `const` variables:

| Name | Value |
|---|---|
| `lineNumber` | `42` |
| `stopName` | `'Central Station'` |
| `minutesToNext` | `7` |
| `minutesBetween` | `15` |

3. Log 3 lines with template literals. The last number is computed (`minutesToNext + minutesBetween`), not typed:

```
🚌 Line 42 — Central Station
Next bus in 7 min
The one after in 22 min
```

4. Link the file: add `<script src="script.js"></script>` just before `</body>`. Reload and check the 3 lines.

### Task 3 — Two files: the order matters

1. **Move** the 4 variables from `script.js` into `data.js`. `script.js` keeps only the 3 `console.log` lines.
2. Link `data.js` too, but put its tag **after** the `script.js` tag, on purpose.
3. Reload. The console shows a red error. In `script.js`, under `// TODO Task 3`, write the **error type**, the **message** and the **file:line** the console gives you.
4. Swap the two tags. Reload: the 3 lines are back.
5. Answer in a comment: `script.js` uses `lineNumber` but never declares it. Why does it still work?

### Task 4 — Show it on the page, then move the scripts to `<head>`

1. At the end of `script.js`, write to the page with `textContent`:

| Element | Text |
|---|---|
| `.line` | `Line 42 · Central Station` |
| `.next-bus` | `7 min` |
| `.after` | `then 22 min` |

Every number and name comes from the variables. Reload: the screen shows the times.

2. Now **move both `<script>` tags** from the end of `<body>` into `<head>` (keep the same order, no attribute). Reload. The console lines still print, then a red error shows up and the screen stays empty. Write the **error type** and **message** in a comment, and explain in one sentence why the element is `null`.
3. Fix it **without moving the tags back**: add `defer` to both tags. Reload: everything works.
4. Answer in a comment: with `defer`, is `data.js` still run before `script.js`? Why? (See the S13 §18 table.)

### Task 5 — The silent bug: a wrong file name

1. In `index.html`, change `src="script.js"` to `src="scripts.js"` (one extra `s`). Reload.
2. The screen is empty, but **no line of your code** shows an error. Find the red line in the console anyway (it's about loading a file, not about your code). Write it in a comment in `script.js`.
3. Open DevTools → **Network** tab and reload. Find the file that failed and its status.
4. Put the right name back.

## Rules

- No inline `<script>` in the final `index.html`: only `<script defer src="…"></script>` tags in `<head>`.
- The 4 variables live **only** in `data.js`. `script.js` never declares them.
- Never type `22` in a JS file. Compute it.
- Use template literals for every text that has a value in it.

## Expected result

The final `<head>` has exactly two script tags: `data.js` first, then `script.js`, both with `defer`.

**Console** (after a reload):

```
🚌 Line 42 — Central Station
Next bus in 7 min
The one after in 22 min
```

**Page:** the screen shows `Line 42 · Central Station`, the big `7 min`, and `then 22 min` under it.

## Done when

- [ ] Task 1: the inline script prints 2 lines, and the "why" comment is written
- [ ] Task 2: `script.js` is linked and prints the 3 lines
- [ ] Task 3: the order error is written down (type, message, place), and the "why does it work" comment is answered
- [ ] Task 4: the page shows the times; the `null` error is written down and fixed with `defer`
- [ ] Task 5: the loading error and the Network status are written down
- [ ] Rules: no inline script, data only in `data.js`, `22` is computed

## Bonus (optional)

Add a third file `clock.js`, linked with `defer` **between** `data.js` and `script.js`. It declares `const now = '08:15';`. In `script.js`, log `It's 08:15 at Central Station` using `now` and `stopName`. Then try `async` instead of `defer` on all three tags and reload many times (Ctrl+Shift+R). Does it always work? Write why in a comment, then go back to `defer`.

## Hints

<details><summary>Task 1</summary>

The console prints the value of the last expression you type. A script in a page doesn't print anything by itself. See the note under the example in [§3](../../../md/JS_S02.md#3-linking-a-js-file).

</details>

<details><summary>Task 3</summary>

Scripts run one after the other, from top to bottom. When `script.js` runs first, `data.js` hasn't run yet.
For the "why": classic scripts (no `type="module"`) all share **one global scope**. A top-level `const` in one file can be used in the next file.

</details>

<details><summary>Task 4</summary>

A script in `<head>` with no attribute runs **as soon as the browser reads the tag**. At that moment, the `<body>` doesn't exist yet, so `querySelector` finds nothing and returns `null`. Read the `defer` column of the table in [S13 §18](../../../md/JS_S13.md#18-efficient-script-loading-defer--async): when does it run, and in which order?

</details>

<details><summary>Task 5</summary>

The message is different on `file://` and on Live Server. Look for `ERR_FILE_NOT_FOUND` or `404`. In the Network tab, the failed file is red.

</details>
