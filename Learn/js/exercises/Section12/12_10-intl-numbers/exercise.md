# 12.10 — Internationalizing numbers (Intl): Riad for sale

> **Main topic:** `new Intl.NumberFormat(locale, options).format(number)`; the `style` option (`'decimal'` by default, `'currency'`, `'unit'`, `'percent'`); `currency` is **required** with `'currency'` and never comes from the locale; `unit` (`'celsius'`, `'kilometer-per-hour'`...); `useGrouping: false`; the Bankist `formatCur(value, locale, currency)` helper — [JS_S12.md §10](../../../md/JS_S12.md#10-internationalizing-numbers-intl)
> **Also uses:** destructuring in parameters (S09 §2), `forEach` (S11 §3)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A riad in Marrakech is for sale, and the website is read in many countries. Show the price the way each country writes numbers, in the right currency, then use the same tool for speeds, temperatures and percents, and write the `formatCur` helper for the guests' deposits.

## Revise first (10 min)

- [S12 §10 Internationalizing Numbers (Intl)](../../../md/JS_S12.md#10-internationalizing-numbers-intl): the options and the `formatCur` helper.

## Starting point

- `script.js`: `price`, `guests` (5 objects: `name`, `locale`, `currency`, `paid`), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

> Some locales use a special narrow space between groups (`1 284 950,5`). It looks like a normal space. Small differences between browser versions are fine.

## Tasks

### Task 1 — Plain numbers, 4 countries

No options. Log `price` for `en-US`, `de-DE`, `fr-FR`, `en-IN`:

```
en-US: 1,284,950.5
de-DE: 1.284.950,5
fr-FR: 1 284 950,5
en-IN: 12,84,950.5
```

What is special about the Indian grouping?

### Task 2 — Currencies

For each pair `[locale, currency]` in `[['en-US', 'USD'], ['de-DE', 'EUR'], ['fr-MA', 'MAD'], ['ja-JP', 'JPY'], ['en-GB', 'GBP']]` (destructure the pair in the callback):

```
en-US USD: $1,284,950.50
de-DE EUR: 1.284.950,50 €
fr-MA MAD: 1.284.950,50 MAD
ja-JP JPY: ￥1,284,951
en-GB GBP: £1,284,950.50
```

Why does the yen have no decimals (and what happened to `.5`)?

### Task 3 — The currency is not the locale

```
en-US in EUR: €1,284,950.50 · de-DE in USD: 1.284.950,50 $
```

In a comment: the locale decides **what**, and the currency decides **what**?

### Task 4 — Units and percents

```
120 km/h · 23.5°C · 75 mph · 16%
```

(`style: 'unit'` with `unit: 'kilometer-per-hour'`, `'celsius'`, `'mile-per-hour'`, all in `en-US`; then `style: 'percent'` on `0.157`.) What number does `'percent'` expect: `0.157` or `15.7`?

### Task 5 — No grouping

```
No grouping: 1284950.5
```

### Task 6 — `formatCur`

Write `formatCur(value, locale, currency)` like the Bankist helper. Use it for each guest:

```
Emma (en-GB): £350.00
Lukas (de-DE): 1.240,50 €
Yuki (ja-JP): ￥52,000
Karim (fr-MA): 4.800,00 MAD
Olivia (en-US): -$120.00
```

## Rules

- No `toFixed`, no `replace`, no manual `,` or `.`: `Intl` does all the formatting.
- Task 6: one helper, used for every guest.

## Expected result

```
en-US: 1,284,950.5
de-DE: 1.284.950,5
fr-FR: 1 284 950,5
en-IN: 12,84,950.5
en-US USD: $1,284,950.50
de-DE EUR: 1.284.950,50 €
fr-MA MAD: 1.284.950,50 MAD
ja-JP JPY: ￥1,284,951
en-GB GBP: £1,284,950.50
en-US in EUR: €1,284,950.50 · de-DE in USD: 1.284.950,50 $
120 km/h · 23.5°C · 75 mph · 16%
No grouping: 1284950.5
Emma (en-GB): £350.00
Lukas (de-DE): 1.240,50 €
Yuki (ja-JP): ￥52,000
Karim (fr-MA): 4.800,00 MAD
Olivia (en-US): -$120.00
```

## Done when

- [ ] Task 1: 4 locales, 4 ways to group
- [ ] Task 2: 5 currencies, pairs destructured
- [ ] Task 3: locale vs currency explained
- [ ] Task 4: 3 units and a percent
- [ ] Task 5: `useGrouping: false`
- [ ] Task 6: `formatCur` for every guest

## Bonus (optional)

1. `ar-SY` with `EUR` (the example from the lesson): what digits do you see?
2. Show the price in the visitor's own format: `navigator.language` + `MAD`.

## Hints

<details><summary>Task 2</summary>

The callback can take `([locale, currency]) => ...`: the pair is destructured right in the parameter. The options are `{ style: 'currency', currency }`.

</details>

<details><summary>Task 4</summary>

One formatter per value, each with its own options object. Join the 4 results with `' · '`.

</details>
