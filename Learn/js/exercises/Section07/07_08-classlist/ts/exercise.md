# 07.08 TS — Class Names TypeScript Can Check: Task board, typed

> **TS part of:** [07.08 — Working with Classes](../exercise.md) (the same task board; do the JS part first)
> **Main topic:** for TypeScript a class name is just a `string`, so a typo in `classList.add('hiden')` compiles; you fix that by writing the names **once** in an `as const` object, a `Filter` literal union, and a `Record<Filter, …>` that must have all 3 buttons — [TS_S07.md §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const), [TS_S07.md §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type)
> **Also uses:** literal types (TS_S02 §8), typed `querySelectorAll<…>` (TS_S15 §5), return types (TS_S02 §10), `classList` (JS S07 §8)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page

## Goal

You build the task board again. First you see the hole: TypeScript checks that `classList.contains` gets a string, but not **which** string, so a misspelled class silently breaks the count. Then you close it with the tools of TS Section 7: the class names live in one `as const` object, the 3 filters are a literal union, and the filter buttons sit in a `Record` that TypeScript checks for completeness. The `className` trap stays invisible: you find out why. You train turning "magic strings" into names the compiler knows.

## Revise first (10 min)

- [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const): `const config = { mode: 'dark' } as const;` (the note).
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type): literal keys must **all** be there.
- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [JS S07 §8 Working with Classes](../../../../md/JS_S07.md#8-working-with-classes): the 4 methods and the `className` note.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the board of the JS part (`../style.css`): `.btn-theme`, 3 filter buttons (`.filter-all` with `.filter--active`, `.filter-todo`, `.filter-done`), 6 `li.task` (2 also `urgent`, 2 also `done`), and `p.count`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_08-classlist/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Count with `contains`, and a typo TypeScript can't see

1. Select all the tasks once, as `HTMLLIElement`s. Write `updateCount(): void` like the JS part, and call it on load: `2 of 6 done`.
2. Misspell the class as `'dnoe'` in `contains` once. Run `tsc`: what does it say? Reload: what does the page say? Write why.
3. Create `const CLASSES = { done: 'done', urgent: 'urgent', hidden: 'hidden', active: 'filter--active', dark: 'dark' } as const;` and hover over it. Use `CLASSES.done` in `updateCount`. Misspell it as `CLASSES.dnoe`: write the error. From now on, every class name comes from `CLASSES`.

### Task 2 — Toggle a task

1. With one `for` loop, give every task a click handler that toggles `CLASSES.done` on it, then updates the count. Hover over `classList.toggle`: what does it return?
2. Click **Pay the internet bill**, and log its `className`: `task urgent done`.

### Task 3 — The `className` trap

Add `tasks[0].className = 'done';` after your loop, like the JS part. Run `tsc`: what does it say? Reload and look at the first task. Write why TypeScript accepts a line that breaks the page. Remove it.

### Task 4 — Filters, typed

1. Create `type Filter = 'all' | 'todo' | 'done';` and `let currentFilter: Filter = 'all';`.
2. Store the 3 filter buttons in `const filterButtons: Record<Filter, HTMLButtonElement> = { … };`. Leave out `done` once: write the error.
3. Write `applyFilter(filter: Filter): void` like the JS part: `CLASSES.hidden` on the tasks that don't match, `CLASSES.active` only on `filterButtons[filter]`. Attach it to the 3 buttons, and apply `currentFilter` again after each toggle.
4. Call `applyFilter('finished')` once: write the error.

### Task 5 — Dark mode

`.btn-theme` toggles `CLASSES.dark` on `<body>`, and its text depends on `contains`: `☀️ Light mode` or `🌙 Dark mode`.

## Rules

- Only `classList`: no `.style`, no `className` (except the Task 3 test).
- Every class name comes from `CLASSES`: no class string in `classList` calls.
- `applyFilter` takes a `Filter`. One `for` loop attaches the 6 task listeners.
- The state is read with `contains`. No `any`.

## Expected result

`tsc` prints nothing. **Page**, clicks in this order (the same as the JS part):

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

**Console:** `task urgent done` (Task 2).

## Done when

- [ ] Task 1: `updateCount`, the `'dnoe'` typo TypeScript can't see, `CLASSES` and the `dnoe` error
- [ ] Task 2: toggle on each task, its return type, `urgent` kept
- [ ] Task 3: the `className` trap, and why TypeScript accepts it
- [ ] Task 4: `Filter`, the `Record` with its error, `applyFilter`, and the `'finished'` error
- [ ] Task 5: dark mode and the button text
- [ ] Rules: class names only from `CLASSES`, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add a **Clear done** button that hides the done tasks for good with a new class `cleared` (add `.cleared { display: none; }` to `../style.css` yourself), and make `updateCount` ignore them. Add `cleared` to `CLASSES` first: how many places in your code had to know the new name?

## Hints

<details><summary>Task 1</summary>

`contains` takes a `string`: `'dnoe'` is a perfectly good string. `as const` gives each property its literal type and makes the object readonly, and a property that doesn't exist on the object is an error, like on any object type.

</details>

<details><summary>Task 3</summary>

`className` is typed `string`, and `'done'` is a string. TypeScript can't know which classes the page needs: the type is right, the **value** breaks your CSS.

</details>

<details><summary>Task 4</summary>

`Record<Filter, HTMLButtonElement>` needs exactly the 3 keys of `Filter` ([TS_S07 §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type), the note). Inside `applyFilter`, loop over the 3 filters with `const filters: Filter[] = ['all', 'todo', 'done'];` to remove `active` from each button, then add it to `filterButtons[filter]`.

</details>
