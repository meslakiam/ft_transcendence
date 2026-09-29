# 07.08 — Working with Classes: Task board

> **Main topic:** `classList.add`, `remove`, `toggle` and `contains`, and why `className =` is a trap — [JS_S07.md §8](../../../md/JS_S07.md#8-working-with-classes)
> **Also uses:** click events (S07 §3), `for` loops over a NodeList (S03 §15), `||` / `&&` (S02 §17)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → page

## Goal

A to-do board for today. Click a task to mark it done or not done, filter the list (all / to do / done), count what's finished, and switch to dark mode. Every change on the page is a class: JavaScript never touches `.style`. The "done" state is **read** from the page with `contains`, so the classes are also your data here.

## Revise first (10 min)

- [S07 §8 Working with Classes](../../../md/JS_S07.md#8-working-with-classes): the 4 methods and the ⚠️ note about `className`.
- [S07 §7](../../../md/JS_S07.md#7-project-2--modal-window): `.hidden` and the loop over a NodeList.

## Starting point

- `index.html`: a `.btn-theme` button, 3 filter buttons (`.filter-all` with `.filter--active`, `.filter-todo`, `.filter-done`), 6 `li.task` (2 of them also have `urgent`, 2 have `done`), and `p.count`. It loads `script.js` with `defer`.
- `script.js`: `'use strict';` and one `// TODO Task N` marker per task.
- `style.css`: finished. The classes: `.task` (the look of a task), `.urgent` (red border), `.done` (crossed out, green tick), `.hidden`, `.filter--active` (the chosen filter), and `body.dark` (dark theme).

## Tasks

### Task 1 — Count with `contains`

Select all the tasks once. Write `updateCount()`: it loops over the tasks, counts the ones that **contain** `done`, and writes `<n> of <total> done` into `.count`. Call it when the page loads:

`2 of 6 done`

### Task 2 — Toggle a task

With one `for` loop, give every task a click handler that **toggles** `done` on that task, then updates the count.

Click **Buy bread and milk**: it's crossed out, and the count says `3 of 6 done`. Click it again: back to normal, `2 of 6 done`.

Click **Pay the internet bill**: it's crossed out **and** keeps its red border. Log its `className` in the console: `task urgent done`.

### Task 3 — The `className` trap

Add one test line **after** your loop: `tasks[0].className = 'done';` and reload.

Write in a comment what happened to the first task (look at its look and at its `class` in the Elements tab), and why. Then remove the line.

### Task 4 — Filters

Write `applyFilter(filter)`, where `filter` is `'all'`, `'todo'` or `'done'`:
- every task that doesn't match gets `.hidden`; every task that matches loses it
- the matching filter button gets `.filter--active`, the other 2 lose it

Attach it to the 3 filter buttons. Then fix this bug: with **To do** selected, click a task to mark it done: it must disappear from the list at once. Keep the current filter in a `let currentFilter` and apply it again after each toggle.

### Task 5 — Dark mode

`.btn-theme` toggles `dark` on `<body>`. Then the button's text depends on the class: `☀️ Light mode` when the body **contains** `dark`, else `🌙 Dark mode`.

## Rules

- Only `classList`: no `.style`, no `className`.
- Select every element once.
- One `for` loop attaches the 6 task listeners.
- `updateCount` and `applyFilter` read the state with `contains`: no separate array of done tasks.

## Expected result

**Page**, clicks in this order:

| Action | `.count` | Visible tasks (✓ = done) |
|---|---|---|
| Page load | `2 of 6 done` | all 6; ✓ on dentist and train |
| **Buy bread and milk** | `3 of 6 done` | bread ✓ |
| **Pay the internet bill** | `4 of 6 done` | bill ✓, red border kept |
| **To do** | `4 of 6 done` | only `Send the CV to Atlas Corp`, `Water the plants` |
| **Send the CV…** | `5 of 6 done` | only `Water the plants` |
| **Done** | `5 of 6 done` | the 5 done tasks |
| **Call the dentist** | `4 of 6 done` | the dentist disappears |
| **All** | `4 of 6 done` | all 6; dentist and plants not done |
| **🌙 Dark mode** | — | dark page, the button says `☀️ Light mode` |
| **☀️ Light mode** | — | light page, the button says `🌙 Dark mode` |

Only one filter button is highlighted at a time.

## Done when

- [ ] Task 1: `updateCount` with `contains`
- [ ] Task 2: toggle on each task, `urgent` kept
- [ ] Task 3: the `className` trap explained
- [ ] Task 4: 3 filters, one active button, the list updates after a toggle
- [ ] Task 5: dark mode and the button text
- [ ] Rules: only `classList`, one loop for the tasks

## Bonus (optional)

Add a **Clear done** button that hides the done tasks **for good**: give them a new class `.cleared` (add `.cleared { display: none; }` to the CSS yourself). Then `updateCount` must ignore cleared tasks: right after the page loads, **Clear done** gives `0 of 4 done`. Which method tells you if a task is cleared?

## Hints

<details><summary>Task 1</summary>

`tasks[i].classList.contains('done')` gives `true` or `false`. `tasks.length` is the total.

</details>

<details><summary>Task 2</summary>

Inside the loop: `tasks[i].addEventListener('click', function () { tasks[i].classList.toggle('done'); … });`. `let i` gives each handler its own index.

</details>

<details><summary>Task 3</summary>

`className` is the **whole** `class` attribute as one string. Setting it replaces everything: `task` and `urgent` are gone, and the CSS for `.task` doesn't apply anymore.

</details>

<details><summary>Task 4</summary>

A task matches when: the filter is `'all'`, **or** the filter is `'done'` and it contains `done`, **or** the filter is `'todo'` and it doesn't. For the buttons: remove `.filter--active` from all 3, then add it to one.

</details>

<details><summary>Task 5</summary>

Toggle first, then ask `contains('dark')` to choose the text with a ternary.

</details>
