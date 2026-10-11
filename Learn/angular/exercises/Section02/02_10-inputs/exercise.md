# 02.10 — Component Inputs: Atlas Five Team

> **Main topic:** inputs with `@Input()`: types, `!`, and `{ required: true }` — [NG_S02_3.md §2](../../../md/NG_S02_3.md#2-defining-inputs-with-input) · [§3](../../../md/NG_S02_3.md#3-required-inputs)
> **Also uses:** property binding (S02.2 §4), string interpolation (S02.2 §3), type annotations (S02.3 §2)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The futsal team page needs one card per player. There's one `PlayerCard` component, and it must show a **different** player every time it's used. You give it three inputs, fix the two TypeScript errors that inputs bring, set the inputs from `App` with property binding, and make Angular check that no input is forgotten. You train the way data goes **into** a reusable component.

## Revise first (10 min)

- [§1 Why Inputs?](../../../md/NG_S02_3.md#1-why-inputs-reusable-components): one component, used many times with different data.
- [§2 Defining Inputs with `@Input()`](../../../md/NG_S02_3.md#2-defining-inputs-with-input): the decorator, setting inputs from outside, and the table **The TypeScript errors, and the fixes**.
- [§3 Required Inputs](../../../md/NG_S02_3.md#3-required-inputs).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/players-data.ts`: four players (`name`, `shirtNumber`, `position`). Don't change this file.
- `src/app/app.ts`: `App` already has `players = PLAYERS;` and imports `PlayerCard`.
- `src/app/app.html`: a list with **one** `<app-player-card />` for now, and a `TODO`.
- `src/app/player-card/`: the `PlayerCard` component. Its class is empty, and its template has words in CAPITALS.
- `answers.md`: blanks for the errors you'll meet.

## Tasks

### Task 1 — The inputs, step by step

In `PlayerCard`, add the first input the way the notes do it, one step at a time. Save after each step and read the terminal:

1. `@Input() name;` → write the error **code** in `answers.md`.
2. Add the type: `@Input() name: string;` → write the new error **code**.
3. Add `!` after the name → no error. In `answers.md`, explain in your words what `!` tells TypeScript.

Then add the two other inputs, with their types and `!` right away: `shirtNumber` (a **number**) and `position` (a string).

### Task 2 — Show the inputs

In `player-card.html`, replace `SHIRT-NUMBER`, `NAME` and `POSITION` with the three inputs. The single card on the page is empty for now: nobody sets its inputs yet.

### Task 3 — Four players

In `app.html`, set the inputs of the card with **property binding**, from `players[0]`. Then copy the `<li>` three times, for `players[1]`, `players[2]` and `players[3]`. Remove the `TODO` comment.

The page shows four different cards. (Part 4 will show you how to loop over the array instead of copying.)

### Task 4 — Required inputs

1. Make the three inputs **required**.
2. On the fourth card, delete the `[position]="…"` binding and save. Write the error **code** and **message** in `answers.md`.
3. Put the binding back.

### Task 5 — A substitute that isn't in the array

Add a fifth `<li>` with a card for a player who isn't in `players`: **Omar Idrissi**, shirt number **7**, position **Substitute**.

1. For `name` and `position`, the value is a fixed text, so you can set them like normal attributes, without brackets: `name="Omar Idrissi"`.
2. Try the same for the number: `shirtNumber="7"`. Save, and write the error **code** and **message** in `answers.md`. Without brackets, the value is always a **string**.
3. Fix it with property binding: `[shirtNumber]="7"`. Between the quotes, `7` is now a JavaScript expression: a number.

## Rules

- Every input has a type and is required.
- `App` passes data only through the inputs: `PlayerCard` doesn't import `players-data.ts`.
- Don't change `players-data.ts` or the CSS files.

## Expected result

Five cards, each with its number in a green circle, the name, and the position (the CSS shows it in capital letters):

| Number | Name | Position |
|---|---|---|
| 1 | Karim Alaoui | GOALKEEPER |
| 4 | Leo Martins | DEFENDER |
| 8 | Sami Haddad | MIDFIELDER |
| 10 | Ana Costa | FORWARD |
| 7 | Omar Idrissi | SUBSTITUTE |

The terminal and the console show no errors.

## Done when

- [ ] Task 1: the two error codes and the meaning of `!` are written down
- [ ] Task 2: the template shows the three inputs
- [ ] Task 3: four cards, each from its own `players[…]`
- [ ] Task 4: the inputs are required, and the error for a missing input is written down
- [ ] Task 5: the substitute card shows `7`, and the string/number error is written down
- [ ] Rules: typed, required inputs; `PlayerCard` gets everything from its inputs

## Bonus (optional)

Add a getter `label` to `PlayerCard` that returns `#10 Ana Costa` (the number, a space, the name), and use it as the `title` of the `<article>` (`[title]="label"`): the tooltip shows it when the mouse stays over a card.

## Hints

<details><summary>Task 1</summary>

`Input` comes from `@angular/core`, like `Component`: add it to the same import. The errors and their fixes are in the table in [§2](../../../md/NG_S02_3.md#the-typescript-errors-and-the-fixes).

</details>

<details><summary>Task 3</summary>

It's the `<app-user [avatar]="users[0].avatar" [name]="users[0].name" />` pattern from [§2](../../../md/NG_S02_3.md#setting-inputs-from-outside), with three inputs. The name between `[ ]` is the **input's** name; the value between the quotes comes from `App`.

</details>

<details><summary>Task 4</summary>

`@Input` takes a configuration object: `@Input({ required: true })`. The `!` stays.

</details>

<details><summary>Task 5</summary>

A plain attribute gives the input its text as it is: `"7"` is a string, and `shirtNumber` expects a number.

</details>
