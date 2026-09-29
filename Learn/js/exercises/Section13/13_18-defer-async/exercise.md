# 13.18 — Efficient script loading: `defer` & `async`

> **Main topic:** where a `<script>` goes and which attribute it has changes **when** it is downloaded and **when** it runs: in the `<head>` with no attribute (blocks parsing, the DOM isn't there yet), at the end of `<body>` (runs after parsing), `async` (downloaded in parallel, runs as soon as it arrives, **order not guaranteed**, `DOMContentLoaded` doesn't wait), `defer` (downloaded in parallel, runs after parsing, **in order**, before `DOMContentLoaded`) — [JS_S13.md §18](../../../md/JS_S13.md#18-efficient-script-loading-defer--async)
> **Also uses:** `DOMContentLoaded` / `load` (S13 §17), `insertAdjacentHTML` (S13 §2), `forEach` (S11 §3)
> **Time:** ~35 min · **Run:** open `index.html` with Live Server (or in Chrome) → console, reload after every change

## Goal

A page loads 3 scripts: a small library (`menu.js`), your own code (`script.js`, which needs the library **and** the DOM), and an independent analytics script. Move the script tags around, change their attributes, and write down what happens each time.

## Revise first (10 min)

- [S13 §18 Efficient Script Loading](../../../md/JS_S13.md#18-efficient-script-loading-defer--async): the table, and when to use each one.

## Starting point

- `index.html`: 3 `<script>` tags in the `<head>` with **no** attribute. The body has an empty `.menu` list.
- `menu.js` (don't change it): defines `const menu = [...]` (4 items) and logs whether `.menu` exists yet.
- `analytics.js` (don't change it): logs whether `.menu` exists yet.
- `script.js`: 2 `// TODO` markers.
- `style.css`: finished (`.menu__item` is for the items you create).

## Tasks

### Task 1 — Your script

In `script.js`:

1. log `script.js ran · .menu exists: true/false` (like the 2 other files);
2. add one `<li class="menu__item">` per item of `menu` into `.menu`;
3. log `DOMContentLoaded` on `document`'s `DOMContentLoaded`, and `load` on `window`'s `load`.

### Task 2 — Scripts in the head, no attribute

Reload the page as it is. Read the console: the list is empty and there's an error. What does the error say, and why? (Look at the `.menu exists` values.)

### Task 3 — At the end of the body

Move the 3 script tags to the end of `<body>`. Reload: the menu shows. Write down the order of the console lines.

### Task 4 — `defer` in the head

Move them back into the `<head>`, each with `defer`. Reload. Same order as Task 3? Where does `DOMContentLoaded` come?

### Task 5 — `async` for the analytics

Keep `defer` on `menu.js` and `script.js`, make `analytics.js` `async`. Reload several times (and once with the 3G throttling of the Network tab). Does `analytics.js` always run in the same place? Does `DOMContentLoaded` wait for it?

### Task 6 — `async` for the library (the mistake)

Now make `menu.js` `async` too (keep `script.js` with `defer`). Reload many times with throttling: sometimes `script.js` runs **before** `menu.js`. What error do you get then? Put `defer` back on `menu.js`.

### Task 7 — The table

In a comment at the bottom of `script.js`, fill in:

| Setup | Menu shown? | Order of the 3 scripts | `DOMContentLoaded` comes... |
|---|---|---|---|
| head, no attribute | | | |
| end of body | | | |
| head, all `defer` | | | |
| `defer` + `async` analytics | | | |

## Rules

- Don't change `menu.js` or `analytics.js`.
- The final `index.html` uses `defer` for `menu.js` and `script.js`, and `async` for `analytics.js`.

## Expected result

Task 2 (head, no attribute):

```
menu.js ran · .menu exists: false
script.js ran · .menu exists: false
Uncaught TypeError: Cannot read properties of null ...
analytics.js ran · .menu exists: false
```

Task 3 (end of body) and Task 4 (`defer`):

```
menu.js ran · .menu exists: true
script.js ran · .menu exists: true
analytics.js ran · .menu exists: true
DOMContentLoaded
load
```

Task 5: `analytics.js ran` can show up before or after the others (and even after `DOMContentLoaded`); the menu always shows.

## Done when

- [ ] Task 1: `script.js` logs, renders and listens to the 2 events
- [ ] Task 2: the error explained
- [ ] Task 3: end of body works, order written down
- [ ] Task 4: `defer` gives the same order, and `DOMContentLoaded` after the scripts
- [ ] Task 5: `async` order changes, `DOMContentLoaded` doesn't wait
- [ ] Task 6: why a library must never be `async`
- [ ] Task 7: the table filled in

## Bonus (optional)

`defer` and `async` in a script at the **end** of the body: do they change anything? The lesson says it makes no sense. Why?

## Hints

<details><summary>Task 2</summary>

A script with no attribute in the `<head>` runs **as soon as it is reached**: the browser hasn't read the `<body>` yet, so `.menu` doesn't exist and `querySelector` returns `null`.

</details>

<details><summary>Task 6</summary>

`async` scripts run in the order they **arrive**, not the order they're written. If `script.js` runs first, `menu` hasn't been declared yet.

</details>
