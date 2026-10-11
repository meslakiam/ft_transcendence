# 02.18 — Class Binding: Cinema Seat Picker

> **Main topic:** adding and removing CSS classes with `[class.name]="condition"` — [NG_S02_4.md §8](../../../md/NG_S02_4.md#8-dynamic-css-classes-with-class-bindings)
> **Also uses:** `@for` (S02.4 §1), event binding (S02.2 §7), `[disabled]` (S02.2 §4), getters with `filter` (S02.4 §5)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

A cinema hall with twelve seats. Some are already taken, and you can pick up to four. Every look on the page comes from a CSS class that's **already written**: blue for free, green for your seats, grey and crossed out for taken ones, faded when you've reached the maximum. Your job is to switch those classes on and off from the data, with class bindings. You train styling an element from its state, without touching `classList` yourself.

## Revise first (10 min)

- [§8 Dynamic CSS Classes with Class Bindings](../../../md/NG_S02_4.md#8-dynamic-css-classes-with-class-bindings): `[class.active]="selected"`, and what happens when the value is `true` or `false`.
- [§5 Outputting User-specific Tasks](../../../md/NG_S02_4.md#5-outputting-user-specific-tasks): a getter with `filter`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/seats-data.ts`: the `Seat` interface (`id`, `taken`, `selected`), 12 seats (A3, A4 and B1 are taken), `TICKET_PRICE` (9 €) and `MAX_SEATS` (4). Don't change this file.
- `src/app/app.html`: the hall, already looping over the seats with `@for`, a `SUMMARY` placeholder, and a legend. Every seat is a `<button class="seat">`.
- `src/app/app.css`: **finished**. Read it first: `.seat.taken`, `.seat.selected`, `.hall.full` and `.summary.empty` are the classes you'll switch on and off.

## Tasks

### Task 1 — Taken seats

On each seat button, add the class `taken` when the seat is taken, with a class binding. Also bind `disabled`, so a taken seat can't be clicked.

A3, A4 and B1 turn grey and crossed out. Inspect A3: its `class` attribute is `seat taken`. The `seat` class is still there: a class binding only adds or removes **its own** class.

### Task 2 — Pick a seat

1. Write `onToggleSeat(seat: Seat)`: it flips the seat's `selected` value (`true` ↔ `false`). Call it when a seat is clicked, with the loop's `seat`.
2. Add the class `selected` when the seat is selected.

Click B3: it turns green. Click it again: it turns blue.

### Task 3 — The summary

1. Write a getter `selectedSeats` that returns only the selected seats (`filter`).
2. Write a getter `summary`:
   - `No seat selected` when there are none;
   - otherwise the seat ids, separated with `, `, then the price: `Selected: B3, B4 · 2 × 9 € = 18 €`.
3. Show it in place of `SUMMARY`, and add the class `empty` to the `<p class="summary">` when no seat is selected (it turns dark grey).

### Task 4 — Four seats at most

1. Write a getter `isFull`: `true` when the number of selected seats equals `MAX_SEATS`.
2. Add the class `full` to the `<div class="hall">` when `isFull` is `true`: the free seats you didn't pick fade out.
3. Change `onToggleSeat`: when the hall is full, clicking a seat that isn't selected does **nothing**. You can still unselect one of yours.

## Rules

- Every class change comes from a `[class.…]` binding: no `classList`, no `document.querySelector`, no `[class]="…"` with a whole string.
- Don't change `app.css` (except in the Bonus) or `seats-data.ts`.
- `9` and `4` are never typed in `app.ts`: use `TICKET_PRICE` and `MAX_SEATS`.

## Expected result

| You do | Summary | Classes you can see |
|---|---|---|
| (start) | `No seat selected` | A3, A4, B1 grey and crossed out · summary dark grey (`empty`) |
| click B3, then B4 | `Selected: B3, B4 · 2 × 9 € = 18 €` | B3 and B4 green · summary green |
| click B3 again | `Selected: B4 · 1 × 9 € = 9 €` | B3 blue again |
| click A3 | nothing changes | (A3 is disabled) |
| click A1, A2, A5 | `Selected: A1, A2, A5, B4 · 4 × 9 € = 36 €` | the hall gets `full`: A6, B2, B3, B5, B6 fade |
| click A6 | nothing changes | still 4 seats |

## Done when

- [ ] Task 1: taken seats are grey, crossed out and disabled
- [ ] Task 2: a click switches a seat between blue and green
- [ ] Task 3: the summary text and its `empty` class follow the selection
- [ ] Task 4: the hall fades at 4 seats, and a 5th seat can't be picked
- [ ] Rules: only `[class.…]` bindings, no hard-coded price or maximum

## Bonus (optional)

Add a **Clear** button under the summary that unselects all your seats (a method that sets `selected` to `false` on every seat, with `forEach`). Give the button the class `hidden` when no seat is selected, and write that rule yourself at the end of `app.css`: `.hidden { visibility: hidden; }`.

## Hints

<details><summary>Task 1</summary>

`[class.taken]="seat.taken"` on the `<button>`, and `[disabled]="seat.taken"` next to it. Both read the same value.

</details>

<details><summary>Task 2</summary>

`seat.selected = !seat.selected;` The seat object in the array **is** the one you get in `onToggleSeat`, so changing it changes the data the template reads. Import `Seat` (the interface) from `seats-data.ts` for the parameter's type.

</details>

<details><summary>Task 3</summary>

`map((seat) => seat.id)` gives the ids, and `join(', ')` glues them into one string. The `empty` condition is `selectedSeats.length === 0`.

</details>

<details><summary>Task 4</summary>

Put the check at the start of `onToggleSeat`: `if (!seat.selected && this.isFull) { return; }`.

</details>
