# 02.16 — Legacy `*ngFor` & `*ngIf`: An Old Shopping List

> **Main topic:** the structural directives `*ngFor` and `*ngIf` (with `ng-template` for the else case), and moving them to `@for` / `@if` — [NG_S02_4.md §3](../../../md/NG_S02_4.md#3-legacy-angular-ngfor--ngif)
> **Also uses:** `@for` and `track` (S02.4 §1), `@if` / `@else` (S02.4 §2), `imports` (S02.1 §6)
> **Time:** ~40 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

You get a component written for an old Angular version: its list uses `*ngFor` and `*ngIf`, and on a new Angular project it shows **nothing**. You read the warnings, make it work the old way, add an "empty list" case with an `ng-template`, and then move it to the modern `@for` / `@if` syntax. You'll meet this old syntax in many existing projects and tutorials, so you need to read it, fix it and replace it.

## Revise first (10 min)

- [§3 Legacy Angular: `*ngFor` & `*ngIf`](../../../md/NG_S02_4.md#3-legacy-angular-ngfor--ngif): the syntax, where `NgFor` and `NgIf` come from, the `ng-template` with `#name`, and the **v22** note.
- [§1 `@for`](../../../md/NG_S02_4.md#1-outputting-lists-with-for) and [§2 `@if` / `@else`](../../../md/NG_S02_4.md#2-conditional-content-with-if--else).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/app.ts`: `App` has four `items` (`id`, `name`, `quantity`) and an `onClear()` method that empties the list. Its `imports` array is empty.
- `src/app/app.html`: the old template, with `*ngIf` on the `<ul>`, `*ngFor` on the `<li>`, and a **Clear list** button.
- `app.css`: finished, with a `.empty` class for the "empty list" message.

**The terminal shows two yellow warnings from the start: that's on purpose.** Task 1 is about them.

## Tasks

### Task 1 — Read the warnings

The page shows the title and the button, but no list.

1. Read the two warnings in the terminal: write their **code**, and which directive each one is about, in `answers.md`.
2. Open the browser's **Console**: write the **code** of the red message there, and which property Angular "can't bind to".

### Task 2 — Make the old code work

Fix it the way old projects do: import the two directives from the right package, and register them in `App`. Save: the four items show up, and the warnings are gone.

### Task 3 — An "empty list" message, the old way

When the list is empty, the page should show `<p class="empty">Your list is empty 🛒</p>` instead of the `<ul>`.

1. Replace the `TODO` with an `<ng-template>` that holds this paragraph, and give the template a name with `#` (for example `#emptyList`).
2. Change the `*ngIf` so that it uses this template as its **else** case.

Click **Clear list**: the items disappear and the message shows.

### Task 4 — Move to `@for` and `@if`

Rewrite the template with the built-in control flow:

1. `@if` / `@else` instead of `*ngIf` and the `ng-template`.
2. `@for` instead of `*ngFor`, with `track` on the item's `id` (`*ngFor` never needed it, `@for` does).
3. Remove `NgFor` and `NgIf` from `app.ts` (the import line and the `imports` array).

The page works exactly as in Task 3.

## Rules

- Don't change `onClear()` or the items.
- At the end, the template has no `*ngFor`, `*ngIf` or `ng-template`, and `app.ts` doesn't import anything from `@angular/common`.
- The terminal and the console show no warnings or errors at the end.

## Expected result

| You do | The page shows |
|---|---|
| (start, after Task 2) | `Tomatoes × 6`, `Olive oil × 1`, `Bread × 2`, `Mint × 1` |
| Clear list | no list, and the dashed box `Your list is empty 🛒` |

After Task 4, the result is the same, and when you inspect the page with an empty list, there's no `<ul>` in the DOM.

## Done when

- [ ] Task 1: the warning code, the console code and the property are written down
- [ ] Task 2: the old code works with `NgFor` and `NgIf` registered
- [ ] Task 3: the `ng-template` else case shows after **Clear list**
- [ ] Task 4: `@if` / `@else` + `@for` with `track`, and no more imports from `@angular/common`
- [ ] Rules: no warnings at the end

## Bonus (optional)

The **v22** note says that `NgFor` and `NgIf` are **deprecated**. Before you remove them in Task 4, look at the line `import { NgFor, NgIf } …` in VS Code: how does the editor show a deprecated name? Hover over `NgFor`: the tooltip has a `@deprecated` line. Write what it says in `answers.md`.

## Hints

<details><summary>Task 1</summary>

The console message is about a property: `*ngIf="…"` is a shortcut that binds a property called `ngIf`, and nothing on a `<ul>` has that property until the `NgIf` directive is registered.

</details>

<details><summary>Task 2</summary>

They don't come from `@angular/core`: see [`*ngFor`](../../../md/NG_S02_4.md#ngfor) in §3.

</details>

<details><summary>Task 3</summary>

`*ngIf="condition; else emptyList"`. The name after `else` is the one after `#` on the `<ng-template>`, without the `#`.

</details>

<details><summary>Task 4</summary>

`@if (items.length > 0) { <ul> … </ul> } @else { <p class="empty">…</p> }`, with the `@for` inside the `<ul>`.

</details>
