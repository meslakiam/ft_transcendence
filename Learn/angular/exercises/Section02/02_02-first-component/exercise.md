# 02.02 — A Component by Hand: Green Corner

> **Main topic:** creating a component by hand and using it in another component's template — [NG_S02_1.md §5](../../../md/NG_S02_1.md#5-creating-a-component-the-headercomponent) · [§6](../../../md/NG_S02_1.md#6-using-a-component-the-component-tree)
> **Also uses:** `template` vs `templateUrl` (S02.1 §5), self-closing tags (S02.1 §9), global styles (S02.1 §7)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The Green Corner plant shop has a plant list, but no header and no footer. You write both components **by hand**, without the CLI: the files, the class, the `@Component` decorator. Then you use them in the `App` component, and you meet the error you get when you forget to register a component. You train the full recipe for a component, which `ng g c` will later write for you.

## Revise first (10 min)

- [§5 Creating a Component](../../../md/NG_S02_1.md#5-creating-a-component-the-headercomponent): the file name, the class, `@Component`, the selector rule, `template` vs `templateUrl`.
- [§6 Using a Component](../../../md/NG_S02_1.md#6-using-a-component-the-component-tree): why `index.html` doesn't work, one component tree, `imports`.
- [Self-closing component tags](../../../md/NG_S02_1.md#self-closing-component-tags).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/app.html`: the plant list, with two `TODO` comments where the header and the footer go.
- `src/styles.css`: the **global** styles. They already style every `<header>` and `<footer>` element, so your components look right without any CSS of their own.
- `answers.md`: a few blanks for what you see.

You create two new folders, `src/app/header/` and `src/app/footer/`. Use the Angular 22 naming, like `ng g c` does: `header.ts` with the class `Header`, `footer.ts` with the class `Footer`.

## Tasks

### Task 1 — The `Header` component

Create these two files by hand:

| File | Content |
|---|---|
| `src/app/header/header.ts` | the class `Header`, exported, with the `@Component` decorator: selector `app-header`, template file `./header.html` |
| `src/app/header/header.html` | the markup below |

```html
<header>
  <h1>🌿 Green Corner</h1>
  <p>Plants that make you happy</p>
</header>
```

You don't need `standalone: true`: since Angular 19 it's the default. No `styleUrl` either: the global styles do the job.

Nothing changes on the page yet: nobody uses the component.

### Task 2 — Use it, and fix the error

1. In `src/app/app.html`, replace the Task 2 `TODO` comment with `<app-header></app-header>`. Save.
2. The terminal shows an error. Copy its **code** and its **first line** into `answers.md`.
3. Fix it in `src/app/app.ts`: import the `Header` class and register it. Save: the green header shows up.
4. Write the tag in its shorter, self-closing form. The page doesn't change.

### Task 3 — The `Footer` component, with an inline template

The footer is one line of markup, so it gets an **inline** template: create **only** `src/app/footer/footer.ts` (no `.html` file). Class `Footer`, selector `app-footer`, and this template:

```html
<footer>© 2026 Green Corner · Open every day 9:00–18:00</footer>
```

Replace the Task 3 `TODO` comment in `app.html` with the footer (self-closing), and register it in `App`.

### Task 4 — Try `index.html`

1. In `src/index.html`, add `<app-footer></app-footer>` on a new line **below** `<app-root></app-root>`. Save.
2. Does a second footer show up? Inspect the page and find the new `<app-footer>` element at the end of the `<body>`: what's inside it? Write both answers and the reason in `answers.md`.
3. Remove the line from `index.html` again.

## Rules

- Write all the files by hand: no `ng generate` in this exercise.
- Each component goes in its own folder (`header/`, `footer/`).
- Both selectors have two words with a dash.
- `index.html` keeps only `<app-root></app-root>` in its `<body>` at the end.

## Expected result

The page shows, from top to bottom:

```
🌿 Green Corner
Plants that make you happy
Our plants
Monstera · Snake plant · Pothos   (the list, as before)
© 2026 Green Corner · Open every day 9:00–18:00
```

When you inspect `<app-root>`, its children are `<app-header>`, `<main>` and `<app-footer>`. The terminal and the console show no errors.

The component tree:

```
App
├── Header
└── Footer
```

## Done when

- [ ] Task 1: `header/header.ts` + `header/header.html` exist, and `Header` is exported
- [ ] Task 2: the error is written down, the header shows, and the tag is self-closing
- [ ] Task 3: `footer/footer.ts` has an inline `template`, and the footer shows
- [ ] Task 4: the `index.html` test is written down and removed
- [ ] Rules: no `ng generate`, one folder per component

## Bonus (optional)

Remove `export` in front of `class Header` and save. Read the terminal: which error code says that `app.ts` can't import it anymore? Put `export` back.

## Hints

<details><summary>Task 1</summary>

Copy the shape of `src/app/app.ts`: an `import` of `Component` from `@angular/core`, the decorator with its configuration object, then `export class …`. The `imports` array and `styleUrl` are optional: leave them out.

</details>

<details><summary>Task 2</summary>

Read point 1 of the error: it tells you where Angular looks for the components a template uses. The import path goes from `app.ts` into the `header` folder, without `.ts` at the end. In VS Code, the light bulb (**Ctrl+.**) on the error can write both lines for you, but write them yourself once.

</details>

<details><summary>Task 3</summary>

`template` takes the markup as a string, in quotes, in place of `templateUrl`. Both components go in the same `imports` array, separated with a comma.

</details>

<details><summary>Task 4</summary>

Which component does `main.ts` start? Does Angular look at the rest of `index.html`? See [§6, `index.html` doesn't work](../../../md/NG_S02_1.md#indexhtml-doesnt-work).

</details>
