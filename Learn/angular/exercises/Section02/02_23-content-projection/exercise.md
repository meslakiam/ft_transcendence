# 02.23 — Content Projection: Gym Dashboard

> **Main topic:** wrapper components with `<ng-content />` — [NG_S02_5.md §7](../../../md/NG_S02_5.md#7-content-projection-with-ng-content)
> **Also uses:** `ng g c` in a `shared/` folder (S02.5 §7), inputs set with a fixed text (02.10), component styles (S02.1 §7)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The dashboard has three panels, and each one repeats the same wrapper markup: a `<section>`, a title bar, and a body. You turn that wrapper into one reusable `Panel` component, and pass each panel's own content **between its tags**. The page must look exactly the same afterwards. Then you build a tiny `Badge` component that wraps a word. You train building UI components that hold **other** markup, like `<button>` or `<p>` do.

## Revise first (10 min)

- [§7 Content Projection with `<ng-content>`](../../../md/NG_S02_5.md#7-content-projection-with-ng-content): the `shared` folder, using a component as a wrapper, the **Warning!**, and `<ng-content />`.
- [Part 1, §7 Global styles vs component styles](../../../md/NG_S02_1.md#global-styles-vs-component-styles).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)). Look at the page well: it must look the same after Task 3.

- `src/app/app.html`: three panels (`PANEL 1` to `PANEL 3` comments), each with `<section class="panel">`, `<h2 class="panel-title">`, and `<div class="panel-body">` around its own content.
- `src/app/app.css`: three parts, marked with comments: the page layout, **the panel wrapper** (`.panel`, `.panel-title`, `.panel-body`), and **the content of the panels** (the list, the water amount, the class).

Run the `ng` commands in a second terminal in this folder.

## Tasks

### Task 1 — The `Panel` component

1. `ng g c shared/panel --skip-tests`
2. Give `Panel` a required input `heading` (a string).
3. Its template is the wrapper: `<section class="panel">`, then `<h2 class="panel-title">` with the heading, then an **empty** `<div class="panel-body"></div>`.
4. **Move** the three rules under `THE PANEL WRAPPER` from `app.css` to `panel.css`.

### Task 2 — Use it… and lose the content

1. In `app.html`, replace the **first** panel's wrapper with `<app-panel>`: keep only the `<ul>` between its opening and closing tags. A fixed text can set an input like a normal attribute: `heading="🏋️ Today's workout"`. Register `Panel` in `App`.
2. Save and look: the title bar is there, but the list is **gone**. Inspect the page: is the `<ul>` anywhere in the DOM? Write the answer, and why, in `answers.md`.
3. Fix `panel.html` so that the wrapped content shows inside `<div class="panel-body">`.

### Task 3 — All three panels

Replace the two other wrappers the same way (remove the `PANEL` comments too). `app.html` now has three `<app-panel>` elements and no `class="panel"` anywhere.

Compare with the start: the page looks exactly the same. `app.css` keeps only the page layout and the content rules.

### Task 4 — A `Badge` that wraps a word

1. `ng g c shared/badge --skip-tests`. Its whole template is `<span class="badge">`, with the wrapped content inside it.
2. In `badge.css`, write this rule:

   ```css
   .badge {
     display: inline-block;
     margin-left: 0.4rem;
     padding: 0.1rem 0.5rem;
     border-radius: 999px;
     font-size: 0.75rem;
     font-weight: 700;
     vertical-align: middle;
     background: #facc15;
     color: #422006;
   }
   ```

3. Use it twice in `app.html`: `<app-badge>New</app-badge>` right after `Yoga flow` (inside its `<p>`), and `<app-badge>60%</app-badge>` at the end of the water amount's `<p>`. Register `Badge` in `App`.

## Rules

- No wrapper markup (`class="panel"`, `panel-title`, `panel-body`) left in `app.html`, and no wrapper CSS left in `app.css`.
- The content of each panel stays in `app.html`, between the `<app-panel>` tags.
- Don't change the content's CSS rules: keep them in `app.css`.

## Expected result

Three dark panels side by side, exactly like at the start, plus two yellow badges:

| Panel title | Body |
|---|---|
| `🏋️ Today's workout` | Squats `4 × 10` · Push-ups `3 × 15` · Plank `3 × 45 s` |
| `💧 Water` | `1.5 L of 2.5 L` **60%** · a blue bar at 60% |
| `🧘 Next class` | `Yoga flow` **New** · `Thursday 18:30 · Room 2` |

`app.html` has three `<app-panel heading="…">…</app-panel>` blocks, and `src/app/shared/` has `panel/` and `badge/`.

## Done when

- [ ] Task 1: `Panel` has the wrapper markup, its input and its CSS
- [ ] Task 2: you saw the content disappear, explained it, and brought it back with `<ng-content />`
- [ ] Task 3: three `<app-panel>`, and the page looks like the start
- [ ] Task 4: the two badges show the projected words
- [ ] Rules: the wrapper exists only in `Panel`

## Bonus (optional)

Move the content rules of the first panel (`.exercises …`) from `app.css` to `panel.css`, and look at the list: it gets bullets again. Why? (Think about **whose** template the `<ul>` is in.) Move the rules back to `app.css`.

## Hints

<details><summary>Task 1</summary>

The template is the first panel's wrapper from `app.html`, with `{{ heading }}` in the `<h2>`, and nothing in the body yet.

</details>

<details><summary>Task 2</summary>

Read the **Warning!** in [§7](../../../md/NG_S02_5.md#using-it-as-a-wrapper). The fix is one element from [§7](../../../md/NG_S02_5.md#ng-content--a-placeholder-for-the-wrapped-content), placed inside `<div class="panel-body">`.

</details>

<details><summary>Task 3</summary>

If something looks different, check that each panel's title is in `heading="…"` (not between the tags), and that the three wrapper rules are in `panel.css`.

</details>

<details><summary>Task 4</summary>

`<span class="badge"><ng-content /></span>`. The badge's CSS goes in `badge.css`, because the `<span>` is in the badge's own template.

</details>
