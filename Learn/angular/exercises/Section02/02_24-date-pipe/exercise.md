# 02.24 — Pipes: Concert Tickets

> **Main topic:** transforming output with a pipe: the `DatePipe` (`date`, `date:'fullDate'`, `date:'short'`) — [NG_S02_5.md §8](../../../md/NG_S02_5.md#8-transforming-output-with-pipes)
> **Also uses:** `@for` (S02.4 §1), `imports` (S02.1 §6), `Date` objects (JS S12)
> **Time:** ~35 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The ticket shop shows its dates the way they're stored: `2026-11-14`, `2026-11-14T19:30`, and a JavaScript `Date` that prints a long, technical text. You make them human-readable **in the template**, with Angular's `date` pipe and three of its formats, without changing the data. You train the pipe syntax, configuring a pipe, and unlocking it like a component.

## Revise first (10 min)

- [§8 Transforming Output with Pipes](../../../md/NG_S02_5.md#8-transforming-output-with-pipes): the `|` symbol, `DatePipe`, the error without it, the `:` for options, and the table of formats.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/concerts-data.ts`: three concerts. `date` is a day (`'2026-11-14'`), `doorsOpen` is a day and a time (`'2026-11-14T19:30'`), and `NEXT_SALE` is a JavaScript `Date` object (October 20, 2026, 10:00). Don't change this file.
- `src/app/app.ts`: `App` has `concerts` and `nextSale`.
- `src/app/app.html`: the list, showing every value as it's stored, and two `TODO`s.

## Tasks

### Task 1 — A first pipe

1. Send each concert's `date` through the `date` pipe, without any option. Save, and write the error **code** from the terminal in `answers.md`.
2. Fix it the way the error message says. The first date shows as `Nov 14, 2026`.

### Task 2 — The full date

Configure the pipe for the concert's `date` with the `'fullDate'` format: `Saturday, November 14, 2026`.

### Task 3 — Date and time

Send `doorsOpen` through the `date` pipe with the `'short'` format: `Doors open: 11/14/26, 7:30 PM`.

### Task 4 — A `Date` object

1. Look at the line `Next ticket sale: …` at the top: write in `answers.md` what it shows now (a long text: it depends on your time zone).
2. Send `nextSale` through the `date` pipe with the `'short'` format: `Next ticket sale: 10/20/26, 10:00 AM`. The pipe works with date **strings** and with `Date` **objects**.

## Rules

- Change only `app.html` and the `imports` of `app.ts`: no getters, no formatting code in the class.
- Don't change `concerts-data.ts`.

## Expected result

```
🎫 Concert tickets
Next ticket sale: 10/20/26, 10:00 AM

SATURDAY, NOVEMBER 14, 2026      (the CSS shows this line in capitals)
Blue Harbor
📍 Lisbon
Doors open: 11/14/26, 7:30 PM

SATURDAY, DECEMBER 5, 2026
Mira Sol
📍 Casablanca
Doors open: 12/5/26, 8:00 PM

SATURDAY, JANUARY 23, 2027
Nova Choir
📍 Oslo
Doors open: 1/23/27, 6:45 PM
```

These texts are the same in every time zone: the data has no time zone in it, so the pipe shows it as local time.

## Done when

- [ ] Task 1: the error code is written down, and `DatePipe` is unlocked
- [ ] Task 2: the concert dates use `'fullDate'`
- [ ] Task 3: the doors' times use `'short'`
- [ ] Task 4: the raw `Date` text is written down, and the sale date uses `'short'`
- [ ] Rules: only the template and `imports` changed

## Bonus (optional)

§8 says the `DatePipe` page of the official docs (`angular.dev`) lists all the formats. Find the format that shows **only the time** in its short form, and use it for the doors: `Doors open: 7:30 PM`.

## Hints

<details><summary>Task 1</summary>

`{{ concert.date | date }}`. Pipes are unlocked like components: an import line and the `imports` array. `DatePipe` doesn't come from `@angular/core`.

</details>

<details><summary>Task 2</summary>

A colon after the pipe's name, then the option in quotes: `| date:'fullDate'`.

</details>

<details><summary>Task 4</summary>

`nextSale` is a `Date`, not a string, and the same pipe handles it.

</details>
