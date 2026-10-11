# 02.04 — Generating Components: City Music Festival

> **Main topic:** `ng generate component` and the component tree — [NG_S02_1.md §8](../../../md/NG_S02_1.md#8-generating-components-with-the-angular-cli) · [§9](../../../md/NG_S02_1.md#9-using-the-usercomponent)
> **Also uses:** `imports` (S02.1 §6), component styles (S02.1 §7), self-closing tags (S02.1 §9)
> **Time:** ~60 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The whole festival page is written in one template: `app.html` (and all its CSS in `app.css`). You split it into five components with the Angular CLI: four next to each other, and one **inside** another. The page must look **exactly** the same at the end: only the code is organized differently. You train `ng g c`, moving markup and styles into a component, and registering each component in the right `imports` array.

## Revise first (10 min)

- [§8 Generating Components with the Angular CLI](../../../md/NG_S02_1.md#8-generating-components-with-the-angular-cli): one folder per component, `ng g c`, `--skip-tests`, the **v22** note (file and class names).
- [§9 Self-closing component tags](../../../md/NG_S02_1.md#self-closing-component-tags).
- [§6 One component tree](../../../md/NG_S02_1.md#one-component-tree) and [`imports`](../../../md/NG_S02_1.md#add-it-to-the-template-and-to-imports).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)). Look at the page well, or take a screenshot: it must look the same at the end.

- `src/app/app.html`: the whole page. Comments mark each part: `<!-- ===== HEADER ===== -->` … `<!-- ===== END HEADER ===== -->`, and the same for `LINEUP`, `TICKETS`, `PRICE LIST` (inside `TICKETS`) and `FOOTER`.
- `src/app/app.css`: all the styles, with the same kind of comments: `/* ===== HEADER ===== */` and so on. The first rule (`main`) stays in `app.css`.
- `src/styles.css`: global styles (the background, the font, every `h2`). You don't need to change it.

Run every `ng` command in a **second** terminal in this folder, and keep `npm start` running in the first one.

## Tasks

### Task 1 — The header

1. Generate the component:

   ```bash
   ng g c header --skip-tests
   ```

   Write in `answers.md` the files it created, the class name, and the selector.
2. **Move** (cut, then paste) the markup between the `HEADER` comments from `app.html` into `header/header.html`, replacing `<p>header works!</p>`. Delete the two comments.
3. **Move** the rules under `/* ===== HEADER ===== */` from `app.css` into `header/header.css`. Delete the comment.
4. In `app.html`, put `<app-header />` where the header was, and register the component in `App`.

The page looks the same as before.

### Task 2 — Lineup and footer

Do the same for the next two parts:

| Command | Markup from `app.html` | CSS from `app.css` | Tag |
|---|---|---|---|
| `ng g c lineup --skip-tests` | between the `LINEUP` comments | under `LINEUP` | `<app-lineup />` |
| `ng g c footer --skip-tests` | between the `FOOTER` comments | under `FOOTER` | `<app-footer />` |

### Task 3 — Tickets, with a component inside it

1. `ng g c tickets --skip-tests`. Move the whole `TICKETS` part (with the price list inside it) into `tickets/tickets.html`, and the `TICKETS` CSS into `tickets/tickets.css`. Use `<app-tickets />` in `app.html` and register it in `App`.
2. Now generate a component **inside** the `tickets` folder:

   ```bash
   ng g c tickets/price-list --skip-tests
   ```

3. Move the `<table>` between the `PRICE LIST` comments from `tickets/tickets.html` into `price-list.html`, and the `PRICE LIST` CSS from `app.css` into `price-list.css`.
4. Use `<app-price-list />` in `tickets.html`, where the table was. Register it in the component whose template uses it: **not** in `App` this time.

### Task 4 — Check the result

1. `app.html` now has only four component tags and the `<main>` element. `app.css` has only the `main` rule.
2. Compare the page with the start: it looks exactly the same.
3. In `answers.md`, draw the component tree (like the one in [§1 of Part 1](../../../md/NG_S02_1.md#1-the-demo-app-easytask)), and write which component's `imports` array lists `PriceList`, and why.

## Rules

- Create every component with `ng g c … --skip-tests`: no files made by hand.
- **Move** the markup and the CSS. Don't change it, and don't add new CSS.
- Every component tag is self-closing.
- Each component is registered **only** in the component whose template uses it.

## Expected result

`app.html`:

```html
<app-header />

<main>
  <app-lineup />

  <app-tickets />
</main>

<app-footer />
```

The files in `src/app/`:

```
src/app/
├── app.config.ts · app.css · app.html · app.ts
├── header/       header.css · header.html · header.ts
├── lineup/       lineup.css · lineup.html · lineup.ts
├── footer/       footer.css · footer.html · footer.ts
└── tickets/      tickets.css · tickets.html · tickets.ts
    └── price-list/   price-list.css · price-list.html · price-list.ts
```

The page looks exactly like at the start: the purple header, the `LINEUP` and `TICKETS` cards side by side (the price table with `35 €`, `89 €`, `149 €`, and the pink **Buy tickets** button), and the footer line. The terminal and the console show no errors.

## Done when

- [ ] Task 1: `Header` is generated, filled and used, and `answers.md` lists what `ng g c` created
- [ ] Task 2: `Lineup` and `Footer` work the same way
- [ ] Task 3: `PriceList` lives in `tickets/price-list/` and is used inside `Tickets`
- [ ] Task 4: `app.html` and `app.css` match the expected result, and the tree is drawn
- [ ] Rules: no hand-made component files, no changed CSS, each component registered once

## Bonus (optional)

Run `ng g c banner --type=component --skip-tests`. Which file names and which class name do you get, compared to Task 1? Which naming does the course's code use? Then delete the `banner` folder.

## Hints

<details><summary>Task 1</summary>

The **v22** note in §8 says what `ng g c user` creates, and the class name it uses. The quick fix (light bulb, **Ctrl+.**) on the `app-header` error can add the import for you.

</details>

<details><summary>Task 3</summary>

`ng g c tickets/price-list` puts the component inside the folder you name. In `tickets.ts`, the import path starts with `./price-list/`. If the table loses its style, check that its CSS went to `price-list.css`: the `Tickets` styles can't reach the elements of another component's template.

</details>

<details><summary>Task 4</summary>

If the page looks different, compare each component's `.html` file with the part it came from: a missing `class="…"` on the outer element, or a CSS rule left in the wrong file, is the usual cause.

</details>
