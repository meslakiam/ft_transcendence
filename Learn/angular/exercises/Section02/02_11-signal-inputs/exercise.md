# 02.11 — Signal Inputs: Weather Today

> **Main topic:** signal inputs: `input.required<T>()`, `input(default)`, `input<T>()` — [NG_S02_3.md §4](../../../md/NG_S02_3.md#4-signal-inputs-input)
> **Also uses:** `computed()` (S02.2 §10), property binding (S02.2 §4), fixed-text inputs without brackets (02.10)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

Three weather cards, one `WeatherCard` component. This time the inputs are **signals**: two required ones, one with a default value, and one that may stay empty. The card computes what it shows from its inputs: the temperature in °C or °F, and a "feeling" (cold, mild, hot). You train all three forms of `input()` and the fact that input signals are read-only.

## Revise first (10 min)

- [§4 Signal Inputs](../../../md/NG_S02_3.md#4-signal-inputs-input): the table **The different forms**, **What changes, what doesn't**, and **Input signals are read-only**.
- [§10 `computed()`](../../../md/NG_S02_2.md#computed-computed-values-with-signals) in Part 2.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/weather-data.ts`: three cities with their temperature **in °C**. Don't change this file.
- `src/app/app.ts`: `App` has `cities = CITIES;` and imports `WeatherCard`.
- `src/app/app.html`: one `<app-weather-card />` and a `TODO`.
- `src/app/weather-card/`: the class is empty, and the template has words in CAPITALS.
- `answers.md`: blanks for Task 6.

## Tasks

### Task 1 — Two required signal inputs

In `WeatherCard`, create two **required** signal inputs: `city` (a string) and `temperature` (a number). Show them in place of `CITY` and `TEMPERATURE` (for now, write `°C` after the temperature in the template).

### Task 2 — Three cards

In `app.html`, show three cards: one for each city of `cities`, with property binding. Remove the `TODO`.

The page shows `Rabat 22 °C`, `Oslo 4 °C` and `New York 29 °C`.

### Task 3 — An input with a default value: the unit

Americans read temperatures in °F. Add a signal input `unit` with the **default value** `'C'`.

1. Create a computed signal `displayTemperature`:
   - when `unit` is `'C'`: the temperature and ` °C` → `22 °C`;
   - when `unit` is `'F'`: the temperature converted to °F (°C × 9 / 5 + 32, rounded) and ` °F` → `84 °F` for 29 °C.
2. Show it in place of the temperature (remove the `°C` you wrote in the template in Task 1).
3. Only the New York card sets the unit: `unit="F"` (a fixed text, so no brackets needed). The two other cards don't set it: they use the default.

### Task 4 — An input that may stay empty: the note

Add a signal input `note` that is a string, with **no** initial value (so it's `undefined` until a parent sets it). Show it in place of `NOTE`. Only the Oslo card sets it: `Snow tonight ❄️`.

Rabat and New York show no note: outputting `undefined` shows nothing.

### Task 5 — How does it feel?

Create a computed signal `feeling`, from the temperature in °C, and show it in place of `FEELING`:

| Temperature (°C) | `feeling` |
|---|---|
| below 10 | `Cold 🥶` |
| from 10 to below 25 | `Mild 🙂` |
| 25 or more | `Hot 🥵` |

### Task 6 — Inputs are read-only

Add this method to `WeatherCard`, and save:

```ts
onWarmUp() {
  this.temperature.set(30);
}
```

Write the error **code** and **message** in `answers.md`, and why Angular doesn't allow it. Then delete the method.

## Rules

- Use `input()` / `input.required()` for every input: no `@Input` in this exercise.
- Every input signal is read with `()`, in the template and in `computed`.
- No getters: computed values are `computed()` signals.
- Don't change `weather-data.ts`.

## Expected result

| City | Temperature | Feeling | Note |
|---|---|---|---|
| Rabat | `22 °C` | `Mild 🙂` | (none) |
| Oslo | `4 °C` | `Cold 🥶` | `Snow tonight ❄️` |
| New York | `84 °F` | `Hot 🥵` | (none) |

The terminal and the console show no errors.

## Done when

- [ ] Task 1: `city` and `temperature` are required signal inputs
- [ ] Task 2: three cards, set from `cities`
- [ ] Task 3: `unit` has a default, and only New York shows °F
- [ ] Task 4: only Oslo shows a note
- [ ] Task 5: each card shows the right feeling
- [ ] Task 6: the read-only error is written down, and the method is gone
- [ ] Rules: no `@Input`, no getters

## Bonus (optional)

Hover over `note` in `weather-card.ts`: which type does VS Code show? Then hover over `unit`. Why is one of them `… | undefined` and the other one not? Write the answer in `answers.md`.

## Hints

<details><summary>Task 1</summary>

`import { Component, input } from '@angular/core';`. The type goes between `<` and `>`, before the `()`: `input.required<string>()`. In the template: `{{ city() }}`.

</details>

<details><summary>Task 2</summary>

From the outside, nothing changes compared with `@Input`: `[city]="cities[0].name"`. The value doesn't have to be a signal.

</details>

<details><summary>Task 3</summary>

`input('C')`: the argument is the default value, and TypeScript infers `string` from it. In `computed`, an `if` on `this.unit()` with two `return`s works. `Math.round(…)` rounds.

</details>

<details><summary>Task 4</summary>

Look at the second row of the table **The different forms** in [§4](../../../md/NG_S02_3.md#the-different-forms).

</details>

<details><summary>Task 6</summary>

Who gives an input its value: the component itself, or its parent?

</details>
