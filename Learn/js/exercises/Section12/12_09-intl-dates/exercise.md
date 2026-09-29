# 12.09 — Internationalizing dates (Intl): Rabat Jazz Night

> **Main topic:** `new Intl.DateTimeFormat(locale, options).format(date)`; a locale is `language-COUNTRY` (`en-US`, `fr-FR`...); the options object (`day`, `month`, `year`, `hour`, `minute`, `weekday`) and their values (`'numeric'`, `'2-digit'`, `'long'`, `'short'`, `'narrow'`); the user's locale from `navigator.language` — [JS_S12.md §9](../../../md/JS_S12.md#9-internationalizing-dates-intl)
> **Also uses:** `forEach` (S11 §3), `change` event on a `<select>` (S07), `new Date()` (S12 §6)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A concert ticket is read by visitors from many countries. Show the concert date the way **each country** writes it, with no manual formatting, and let the visitor choose the language from a list.

## Revise first (10 min)

- [S12 §9 Internationalizing Dates (Intl)](../../../md/JS_S12.md#9-internationalizing-dates-intl): the locale, the options and their values, `navigator.language`.

## Starting point

- `index.html` / `style.css`: finished. `.ticket__when` (the concert date), `.opened` (when the page was opened), and a `<select class="locale-select">` whose option **values** are locales.
- `script.js`: `concert` (19 June 2026, 20:30), the 3 elements selected, and one `// TODO Task N` marker per task.

> Browsers write some dates with tiny differences (a special space before `PM`, a comma or not). If one of your lines differs only in spacing or a small word, that's fine.

## Tasks

### Task 1 — Default format, 5 countries

Loop over `['en-US', 'en-GB', 'fr-FR', 'de-DE', 'ja-JP']` and log the concert date with no options:

```
en-US: 6/19/2026
en-GB: 19/06/2026
fr-FR: 19/06/2026
de-DE: 19.6.2026
ja-JP: 2026/6/19
```

Which order does the US use? Japan?

### Task 2 — An options object

Options `day: 'numeric'`, `month: 'long'`, `year: 'numeric'`, same 5 locales:

```
en-US: June 19, 2026
en-GB: 19 June 2026
fr-FR: 19 juin 2026
de-DE: 19. Juni 2026
ja-JP: 2026年6月19日
```

Who translated the month names?

### Task 3 — The full options

Add `weekday: 'long'`, `hour: 'numeric'`, `minute: 'numeric'`. Log for `en-US`, `en-GB` and `fr-FR`:

```
en-US: Friday, June 19, 2026 at 8:30 PM
en-GB: Friday, 19 June 2026 at 20:30
fr-FR: vendredi 19 juin 2026 à 20:30
```

Where does the 12-hour / 24-hour clock come from?

### Task 4 — The `month` option

In `en-GB`, format the concert with **only** a `month` option, for each value `'numeric'`, `'2-digit'`, `'long'`, `'short'`, `'narrow'`:

```
month numeric: 6
month 2-digit: 06
month long: June
month short: Jun
month narrow: J
```

### Task 5 — The browser's locale

Log `navigator.language`. Then show **now** in `.opened` with the browser's locale and the options `day`, `month`, `year`, `hour`, `minute` all `'numeric'`. With `en-US` you see something like `9/28/2026, 6:05 PM`.

### Task 6 — The locale picker

1. On load, show the concert in `.ticket__when` with the **full** options of Task 3 and the locale of the `<select>` (its first option, `en-US`).
2. When the visitor picks another option (`change` event), show it again with the new locale.

Pick **Français**: `vendredi 19 juin 2026 à 20:30`. Pick **العربية (المغرب)**: the date in Arabic.

## Rules

- No `getDate` / `getMonth` / `padStart` here: `Intl` does all the formatting.
- One `options` object per format, written once and reused.
- Task 6: one function that shows the concert for a given locale, called on load and on `change`.

## Expected result

Console (Tasks 1–4 as above, then your own `navigator.language`). Page: the ticket shows `Friday, June 19, 2026 at 8:30 PM`, the footer shows the time you opened it, and picking a language changes the date on the ticket.

## Done when

- [ ] Task 1: 5 locales, default format
- [ ] Task 2: an options object with a long month
- [ ] Task 3: weekday and time added, 12h vs 24h explained
- [ ] Task 4: 5 values of `month`
- [ ] Task 5: `navigator.language` used for "now"
- [ ] Task 6: the ticket follows the `<select>`

## Bonus (optional)

1. Format the concert in `ar-EG` with the Task 2 options. The digits are different from `ar-MA`: which ones?
2. Find the locale codes for Spanish (Spain) and Portuguese (Brazil) in an "ISO language code table", and add them to the `<select>`.

## Hints

<details><summary>Task 1</summary>

`new Intl.DateTimeFormat(locale).format(concert)`: the formatter is created with the locale, then `format` gets the date.

</details>

<details><summary>Task 6</summary>

The current choice of a `<select>` is its `value`. Inside the `change` handler, `selectLocale.value` is the new locale.

</details>
