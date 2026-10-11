# 02.12 — Component Outputs: Rate the Lemon Pasta

> **Main topic:** outputs: `@Output()` + `EventEmitter<T>`, `emit()`, `$event`, and `output<T>()` — [NG_S02_3.md §5](../../../md/NG_S02_3.md#5-outputs-custom-events-with-output) · [§6](../../../md/NG_S02_3.md#6-the-output-function) · [§7](../../../md/NG_S02_3.md#7-typing-the-eventemitter)
> **Also uses:** event binding (S02.2 §7), getters (S02.2 §6), inputs (S02.3 §3)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The recipe page has a `RatingStars` component with five star buttons. A click on a star must reach the **parent** (`App`), which stores the rating and shows `Your rating: 4 / 5`. You create a custom event in the child, emit the number of stars with it, and handle it in the parent with `$event`. Then you see how the types protect both sides, and you rewrite the output with the newer `output()` function.

## Revise first (10 min)

- [§5 Outputs: Custom Events](../../../md/NG_S02_3.md#5-outputs-custom-events-with-output): `@Output()`, `new EventEmitter()`, `emit()`, listening in the parent, `$event`.
- [§6 The `output()` Function](../../../md/NG_S02_3.md#6-the-output-function).
- [§7 Typing the EventEmitter](../../../md/NG_S02_3.md#7-typing-the-eventemitter).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/rating-stars/`: the `RatingStars` component. It already has a required `label` input (`App` sets it to `Rate this recipe`), and five buttons `★ 1` … `★ 5` that don't do anything yet.
- `src/app/app.ts` + `app.html`: the recipe, the stars, and a `RATING-TEXT` placeholder under them.
- `answers.md`: blanks for the errors you'll meet.

Open the browser's **Console** too.

## Tasks

### Task 1 — The child emits

In `RatingStars`:

1. Create an output called `rate`, with `@Output()` and an `EventEmitter` that emits **numbers**.
2. Write a method `onRate(stars: number)` that emits `stars` through `rate`.
3. Bind each button's `click` to `onRate(…)` with its number: `★ 1` → `onRate(1)`, …, `★ 5` → `onRate(5)`.

Nothing visible happens yet: nobody listens to `rate`.

### Task 2 — The parent listens

In `App`:

1. Add a property `rating`, starting at `0`.
2. Write `onRate(stars: number)`: it logs `Rated 4 stars` (with the real number) and stores the number in `rating`.
3. In `app.html`, listen to the `rate` event on `<app-rating-stars>` and pass the emitted value to `onRate`.

Click `★ 4`: the console shows `Rated 4 stars`.

Then try two mistakes, one at a time, and write each error **code** in `answers.md` (undo each one):

- in `App`, remove the type: `onRate(stars)`;
- in `app.html`, call it without the emitted value: `onRate()`.

### Task 3 — Show the rating

Write a getter `ratingText` in `App`: `Not rated yet` when `rating` is `0`, otherwise `Your rating: 4 / 5`. Show it in place of `RATING-TEXT`.

### Task 4 — The type protects the child too

In `RatingStars`, change the emit line to `this.rate.emit('5');` (a **string**). Write the error **code** and **message** in `answers.md`. Undo it.

### Task 5 — The `output()` function

Rewrite the output in `RatingStars` with the `output` function instead of `@Output()` and `EventEmitter`. Remove the imports you don't need anymore. `App` doesn't change at all, and the page works the same.

Then remove the generic type (`output()` without `<number>`): write the error **message** in `answers.md`, and put the type back.

## Rules

- `RatingStars` only emits: it doesn't store the rating and doesn't show it.
- `App` gets the number only through the `rate` event and `$event`.
- Every output and every handler parameter has a type.
- At the end, `RatingStars` uses `output<number>()`.

## Expected result

| You do | The page shows | The console shows |
|---|---|---|
| (start) | `Not rated yet` | |
| click `★ 4` | `Your rating: 4 / 5` | `Rated 4 stars` |
| click `★ 2` | `Your rating: 2 / 5` | `Rated 2 stars` |

## Done when

- [ ] Task 1: `rate` emits the number of the clicked star
- [ ] Task 2: `App` stores the rating from `$event`, and the two error codes are written down
- [ ] Task 3: `ratingText` switches from `Not rated yet` to `Your rating: … / 5`
- [ ] Task 4: the string/number error is written down
- [ ] Task 5: `output<number>()` works, and the `void` error is written down
- [ ] Rules: typed outputs and handlers, the rating lives in `App`

## Bonus (optional)

Show the rating as stars too: a getter `starsText` in `App` that returns `★★★★☆` for a rating of 4 (filled stars, then empty ones, always 5 in total), shown under `ratingText`. The string method `repeat(n)` from JS S09 makes it a one-liner.

## Hints

<details><summary>Task 1</summary>

`Output` and `EventEmitter` come from `@angular/core`. The type goes after `EventEmitter`: `new EventEmitter<number>()`.

</details>

<details><summary>Task 2</summary>

Listening to a custom event looks exactly like listening to `click`: `(rate)="…"`. The special variable that holds the emitted value is `$event` ([§5](../../../md/NG_S02_3.md#event)).

</details>

<details><summary>Task 3</summary>

An `if` with two `return`s, and a template literal for the second text.

</details>

<details><summary>Task 5</summary>

`rate = output<number>();` and still `this.rate.emit(…)`. The table of errors at the end of [the cheat sheet](../../../md/NG_S02_3.md#12-cheat-sheet) lists the `void` one.

</details>
