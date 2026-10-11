# 02.21 — Two-Way Binding with `ngModel`: Business Card Maker

> **Main topic:** two-way binding `[(ngModel)]="…"` and `FormsModule` (with properties and with a signal) — [NG_S02_5.md §3](../../../md/NG_S02_5.md#3-directives--two-way-binding-with-ngmodel) · [§4](../../../md/NG_S02_5.md#4-two-way-binding-with-signals)
> **Also uses:** class binding (S02.4 §8), event binding (S02.2 §7), `signal` / `computed` (S02.2 §10), short circuiting with `||` (JS S09)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

On the left, a few fields; on the right, a business card that updates **while you type**. Then two buttons fill and clear the fields from the code, and the inputs follow. That's the "two-way" in two-way binding: the input writes into the property, and the property writes into the input. The tagline field uses a signal, to show that `ngModel` works with both.

## Revise first (10 min)

- [§3 Directives & Two-Way Binding with `ngModel`](../../../md/NG_S02_5.md#3-directives--two-way-binding-with-ngmodel): directives vs components, the `[(…)]` syntax, `FormsModule`, the error without it, and "seeing the two-way part".
- [§4 Two-Way Binding with Signals](../../../md/NG_S02_5.md#4-two-way-binding-with-signals): what changes in the class, what doesn't change in the template, and the error with `()`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/app.html`: the editor (four inputs, a theme `<select>`, two buttons) and the card with words in CAPITALS. The inputs aren't inside a `<form>`, so they don't need a `name`.
- `src/app/app.ts`: `App`, empty.
- `src/app/app.css`: finished. The card has three theme classes: `.ocean`, `.forest`, `.sunset`.

## Tasks

### Task 1 — Type, and see it on the card

1. In `App`, add three properties, each starting as an empty string: `fullName`, `jobTitle`, `email`.
2. Bind the **Full name**, **Job title** and **Email** inputs to them with two-way binding. Save, and copy the error **code** from the terminal into `answers.md`.
3. Fix it: unlock `ngModel` in `App`.
4. On the card, replace `NAME`, `JOB` and `EMAIL` with the three properties. When a value is empty, the card shows a fallback instead: `Your name`, `Your job title`, `your@email.com` (`value || 'fallback'` works inside `{{ }}`).

Type `Omar Idrissi` in **Full name**: the card shows it letter by letter.

### Task 2 — See the "two-way" part

Copy the **Full name** `<input>` right under itself (give the copy the `id` `name2`), with the same `[(ngModel)]="fullName"`. Type in one of them: the other one changes too. Write in `answers.md` why. Then delete the copy.

### Task 3 — The theme

1. Add a property `theme = 'ocean'`, and bind the `<select>` to it with `ngModel`. The select now shows **Ocean** at the start.
2. On the `<article class="card">`, add three class bindings: `ocean`, `forest` and `sunset`, each one when `theme` has that value.

Pick **Forest**: the card turns green.

### Task 4 — From the code to the inputs

Write two methods and bind them to the buttons:

| Button | Method | Sets |
|---|---|---|
| Fill example | `onFillExample()` | `Sara Kim`, `UX Designer`, `sara.kim@mail.com`, theme `'sunset'` |
| Clear | `onClear()` | three empty strings, theme `'ocean'` |

Click **Fill example**: the card **and the inputs** show Sara's data, and the select shows **Sunset**. Click **Clear**: everything is empty again.

### Task 5 — A signal with `ngModel`

1. Add `tagline`, a **signal** that starts as `''`, and bind the **Tagline** input to it with `ngModel`. Show it on the card in place of `TAGLINE`.
2. Add a computed signal `taglineLength` (the tagline's number of characters), shown in place of `TAGLINE-LENGTH`: `17 / 40`.
3. Make **Fill example** set the tagline to `Designing calm apps`, and **Clear** set it to `''`.
4. Try `[(ngModel)]="tagline()"`: write the error **code** and **message** in `answers.md`, then undo.

## Rules

- No `(input)` or `(change)` event bindings: every field uses `[(ngModel)]`.
- No `document.querySelector` and no `.value` in the class: the methods only change properties (and the signal).
- The card reads the properties; it never reads the inputs.

## Expected result

| You do | The card shows | The inputs show |
|---|---|---|
| (start) | `Your name` · `Your job title` · `✉️ your@email.com` · blue (ocean) · counter `0 / 40` | empty, theme **Ocean** |
| type `Omar Idrissi` and `Chef` | `Omar Idrissi` · `Chef` | what you typed |
| type the tagline `Cooking with love` | the tagline in italics · counter `17 / 40` | what you typed |
| pick **Forest** | green card | **Forest** |
| Fill example | `Sara Kim` · `UX Designer` · `Designing calm apps` · `✉️ sara.kim@mail.com` · orange-red (sunset) · `19 / 40` | Sara's data, **Sunset** |
| Clear | back to the start | empty, **Ocean** |

## Done when

- [ ] Task 1: the card follows what you type, and the error without `FormsModule` is written down
- [ ] Task 2: you saw two inputs share one property, and explained it
- [ ] Task 3: the select switches the card's theme class
- [ ] Task 4: the buttons change the inputs through the properties
- [ ] Task 5: the tagline is a signal, its length is computed, and the `()` error is written down
- [ ] Rules: only `[(ngModel)]`, no DOM code

## Bonus (optional)

Add a fourth theme, `night`: an `<option>`, a class binding, and a `.card.night` rule in `app.css` (for example a dark gradient with white text). Does **Clear** need a change?

## Hints

<details><summary>Task 1</summary>

`[(ngModel)]="fullName"`: parentheses inside square brackets ("banana in a box"). The error says that `input` has no `ngModel` property: [Unlocking it](../../../md/NG_S02_5.md#unlocking-it-formsmodule) says what to import, and from where.

</details>

<details><summary>Task 2</summary>

Each input both **writes** to `fullName` (when you type) and **reads** from it (when it changes). See [Seeing the "two-way" part](../../../md/NG_S02_5.md#seeing-the-two-way-part).

</details>

<details><summary>Task 3</summary>

`[class.ocean]="theme === 'ocean'"`, and the same for the two others. The `<option>` values are strings, so `theme` is a string too.

</details>

<details><summary>Task 5</summary>

`tagline = signal('')` and `[(ngModel)]="tagline"`, **without** `()`: Angular sees it's a signal. Everywhere else (the card, `computed`), you read it with `tagline()`. In the methods, use `this.tagline.set(…)`.

</details>
