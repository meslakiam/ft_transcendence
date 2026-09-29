# 09.23 — Challenge #4 (strings): CSS → JS property names

> **Main topic:** the idea behind Challenge #4: read a textarea, split it into lines, clean and transform each line with string methods, and print aligned results with `padEnd` and `repeat` — [JS_S09.md §23](../../../md/JS_S09.md#23-challenge-4--camelcase)
> **Also uses:** rest in destructuring (S09 §4), `for-of` with `.entries()` (S09 §9), click events (S07 §3), `el.style` names (S07 §5)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → page + console

## Goal

In S07 you learned that `background-color` in CSS becomes `backgroundColor` in `el.style`. You build a small tool that does this conversion for any list of CSS properties typed in a textarea, one per line, even with messy capitals and spaces, and even with 3 or 4 words (`border-top-left-radius`). The challenge only had 2 words per name: here you need a loop over the words.

## Revise first (10 min)

- [S09 §23 Challenge #4](../../../md/JS_S09.md#23-challenge-4--camelcase): split on `\n`, clean, split on `_`, rebuild, `padEnd`, `✅`.
- [S07 §5](../../../md/JS_S07.md#5-manipulating-css-styles): CSS names become camelCase in JS.

## Starting point

- `index.html`: a `textarea.input` (already filled with 5 properties, some with capitals and spaces), a `.btn-convert` button and an empty `pre.output`. It loads `script.js` with `defer`.
- `script.js`: `'use strict';` and one `// TODO Task N` marker per task.
- `style.css`: finished. `<pre>` keeps the spaces and line breaks.

## Tasks

### Task 1 — Convert one name

Write `toCamel(property)`:
1. lower case and trim it
2. split it on `-`, and take the first word apart from the rest (rest pattern)
3. keep the first word as it is; capitalize the first letter of every other word
4. join everything with no separator

`toCamel('background-color')` → `backgroundColor` · `toCamel('  border-top-left-radius ')` → `borderTopLeftRadius` · `toCamel('margin')` → `margin`

### Task 2 — Read the textarea on click

When `.btn-convert` is clicked, read the textarea's `value`. Log it once to see the raw text with its line breaks.

### Task 3 — One line per property

Split the text into lines (the separator is `'\n'`), and log `toCamel` of each line.

### Task 4 — Align and number with ✅

Loop over the lines with `.entries()`. Each output line is the converted name padded to 22 characters, then as many `✅` as the line number:

```
backgroundColor       ✅
fontSize              ✅✅
borderTopLeftRadius   ✅✅✅
zIndex                ✅✅✅✅
margin                ✅✅✅✅✅
```

### Task 5 — Show it on the page too

Collect the output lines in an array, and write them into `.output` joined with `'\n'`. The page shows the same 5 lines as the console.

Add 2 lines of your own in the textarea (for example `list-style-type` and `TEXT-ALIGN`) and click again: the tool follows.

## Rules

- `toCamel` works for any number of words: no `split('-')` destructured into exactly 2 variables.
- `toCamel` returns a string; only the click handler logs and writes the page.
- Every line is cleaned (`trim`, lower case) before it's converted.

## Expected result

**Console and page**, after a click with the given text:

```
backgroundColor       ✅
fontSize              ✅✅
borderTopLeftRadius   ✅✅✅
zIndex                ✅✅✅✅
margin                ✅✅✅✅✅
```

## Done when

- [ ] Task 1: `toCamel` for 1, 2 and 4 words
- [ ] Task 2: the textarea read on click
- [ ] Task 3: split into lines
- [ ] Task 4: aligned with `padEnd`, numbered with `repeat`
- [ ] Task 5: the same output on the page

## Bonus (optional)

Ignore empty lines (a line with only spaces), so they don't print a lonely `✅`, and don't count them in the numbering. Then add the reverse button: camelCase → kebab-case (`borderTopLeftRadius` → `border-top-left-radius`).

## Hints

<details><summary>Task 1</summary>

`const [first, ...rest] = property.toLowerCase().trim().split('-');`. For each word of `rest`: `word[0].toUpperCase() + word.slice(1)`. Push everything into an array, then `join('')`.

</details>

<details><summary>Task 3</summary>

A textarea separates its lines with the newline character `'\n'`.

</details>

<details><summary>Task 4</summary>

`for (const [i, row] of rows.entries())`, then `` `${toCamel(row).padEnd(22)}${'✅'.repeat(i + 1)}` ``.

</details>
