# 08.08 — The `this` Keyword: The `this` detective

> **Main topic:** `this` is set **when a function is called**, and depends on **how** it's called: method, simple call (strict), arrow (lexical), event listener — [JS_S08.md §8](../../../md/JS_S08.md#8-the-this-keyword)
> **Also uses:** object methods (S03 §13), click events (S07 §3), `insertAdjacentHTML` (S13 §2)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console + page

## Goal

You investigate `this` like a detective: for each way to call a function, you **predict** what `this` is, then prove it with a `true` / `false` test. You also see that the same function gives a different `this` depending on who calls it, and you test the 2 kinds of click handlers on the page.

## Revise first (10 min)

- [S08 §8 The this Keyword](../../../md/JS_S08.md#8-the-this-keyword): the table and the 2 ⚠️ sentences.

## Starting point

- `index.html`: 2 buttons (`.btn-regular`, `.btn-arrow`) and an empty list `ul.clues`. It loads `script.js` with `defer`.
- `script.js`: `'use strict';`, a `playlist` object (`name`, `songs`), and one `// TODO Task N` marker per task.
- `style.css`: finished. It styles the `<li>` you'll add to `.clues`.

## Tasks

### Task 1 — Predict

Before writing any code, fill this table in a comment:

| How the function is called | My prediction for `this` |
|---|---|
| top level of the script (no function) | |
| simple call of a regular function, strict mode | |
| arrow function called at the top level | |
| `playlist.method()` | |
| regular function as a click handler | |
| arrow function as a click handler | |

### Task 2 — 3 tests

Log these 3 lines. Each `true` comes from a comparison with `===`, never typed:

```
global: this === window → true
simple call: this === undefined → true
arrow: this === window → true
```

- line 1 tests `this` at the top level
- line 2: a regular function **expression** `showThis` that returns `this`, called as `showThis()`
- line 3: an arrow function `arrowThis` that returns `this`, called as `arrowThis()`

### Task 3 — A method

Add 2 methods to `playlist`:
- `owner()` returns `this`
- `describe()` returns `'<name> (<songs> songs)'`, read with `this`

```
method: this === playlist → true
Road trip (12 songs)
```

### Task 4 — `this` is decided at call time

1. Create `const podcast = { name: 'Tech Talk', songs: 5 };`, give it the **same** function: `podcast.describe = playlist.describe;`, and log `podcast.describe()`:

```
Tech Talk (5 songs)
```

2. Take the method **out** of the object: `const describe = playlist.describe;` then call `describe()`. Write the error in a comment, explain it, then comment the call out (else the file stops here and Task 5 never runs).

### Task 5 — Event listeners

Write a small helper `addClue(text)` that adds `<li>text</li>` at the end of `.clues`.

1. `.btn-regular` gets a **regular** function handler that adds the clue `regular handler: this is the button → <true/false>` (compare `this` with the button element).
2. `.btn-arrow` gets an **arrow** handler that adds `arrow handler: this is window → <true/false>`.

Click both buttons: both clues say `true`.

## Rules

- Every `true` / `false` comes from an `===` comparison.
- `describe` reads the data with `this`, never with `playlist.`.
- Only `'use strict';` mode (it's already there).

## Expected result

**Console:**

```
global: this === window → true
simple call: this === undefined → true
arrow: this === window → true
method: this === playlist → true
Road trip (12 songs)
Tech Talk (5 songs)
```

**Page:** after a click on each button, the list shows:
- `regular handler: this is the button → true`
- `arrow handler: this is window → true`

## Done when

- [ ] Task 1: 6 predictions, written first
- [ ] Task 2: 3 `true` lines
- [ ] Task 3: 2 methods with `this`
- [ ] Task 4: the borrowed method, and the extracted method error explained
- [ ] Task 5: both handlers tested on the page
- [ ] Rules: comparisons, not typed booleans

## Bonus (optional)

In the regular handler, change the text of the **clicked button** to `Clicked ✓` using only `this` (no `querySelector`). Then try the same in the arrow handler: why can't it work there?

## Hints

<details><summary>Task 2</summary>

A regular function called on its own (no object before the dot) gets `this = undefined` in strict mode. An arrow has no `this`: it uses the `this` of the code around it, here the top level, where it's `window`.

</details>

<details><summary>Task 4</summary>

`describe` is one function. When called as `podcast.describe()`, `this` is `podcast`. When called as `describe()`, there is no object before the dot: simple call → `this` is `undefined`, and `undefined.name` throws ([S08 §9](../../../md/JS_S08.md#9-this-in-practice), the last lines).

</details>

<details><summary>Task 5</summary>

`document.querySelector('.clues').insertAdjacentHTML('beforeend', `<li>${text}</li>`)`. In a regular handler, `this` is the element the listener is attached to ([S08 §8](../../../md/JS_S08.md#8-the-this-keyword), the table).

</details>
