# 03.12 — Dot vs Bracket Notation: Phone shop product lookup

> **Main topic:** `obj.key` vs `obj['key']`, keys built from expressions or chosen at runtime, keys with special characters, missing keys, and adding properties — [JS_S03.md §12](../../../md/JS_S03.md#12-dot-vs-bracket-notation)
> **Also uses:** truthy/falsy (S02 §14), arrow functions (S03 §4), `<select>` value and events (S07 §2–3)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A phone shop page lets the customer pick what they want to know about a phone. The key is only known **when the user chooses it**, so the dot can't work. You practice when to use the dot and when to use brackets, build keys like `'price' + currency`, handle keys that don't exist, and fix a bug that hides a value of `0`.

## Revise first (10 min)

- [S03 §12 Dot vs Bracket Notation](../../../md/JS_S03.md#12-dot-vs-bracket-notation): building the key, the `prompt` example, adding properties, the mini-challenge, and the **rule** at the end.
- [S02 §14 Truthy & Falsy](../../../md/JS_S02.md#14-truthy--falsy-values): `0` is falsy.

## Starting point

- `script.js`: the `phone` object, and one `// TODO Task N` marker per task.
- `index.html`: a product page with a `<select id="field">` (each `<option>` has a `value` that is a key of `phone`, plus one key that doesn't exist: `battery`) and an empty `.answer` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.answer--error` shows the answer in red.

## Tasks

### Task 1 — The dot, for keys you know

Log with the dot notation:

```
Nova X2 by Atlas
Colors: 3
```

### Task 2 — Brackets, for keys you build

The shop shows the price in the customer's currency: `'MAD'`, `'EUR'` or `'USD'`. The keys are `priceMAD`, `priceEUR` and `priceUSD`.

1. Create `const currency = 'EUR';` and log `phone.price + currency`. Write in a comment what you get and why.
2. Write the arrow `priceIn(currency)`: it builds the key with brackets and returns `'<price> <currency>'`, or `'Price not available in <currency>'` when the key doesn't exist.

```
undefinedEUR
3999 MAD
369 EUR
399 USD
Price not available in GBP
```

### Task 3 — A key with a dash

The key `'screen-size'` has a `-` in it.

1. Log `phone.screen-size`. Write the error in a comment, and explain how JavaScript read that line.
2. Comment it out and read the key the right way:

```
Screen: 6.4 inches
```

### Task 4 — Add properties, both ways

After the object is created, add:
- `warranty` = `2`, with the **dot**
- `'release-year'` = `2026`, with **brackets** (why not the dot?)

```
Warranty: 2 years · released in 2026
```

Then the mini-challenge of the lesson, for this phone (all values from the object):

```
Nova X2 comes in 3 colors, and the most popular is black.
```

### Task 5 — The customer chooses

When the `#field` select changes (`'change'` event):
1. read the chosen key from the select's `value`
2. show `phone[key]` in `.answer`
3. if the key doesn't exist, show `Wrong request!` and add `.answer--error`; else remove `.answer--error`

First write the check exactly like the lesson: `if (phone[key])`. Choose **Discount**: it says `Wrong request!`, but the discount exists, it's `0`. Write the bug in a comment, then fix the check so only a **missing** key is refused.

| Option chosen | `.answer` shows |
|---|---|
| Name | `Nova X2` |
| Price (MAD) | `3999` |
| Colors | `black,sand,mint` |
| Screen size | `6.4` |
| Discount | `0` |
| In stock | `true` |
| Warranty | `2` |
| Release year | `2026` |
| Battery | `Wrong request!` (red) |

## Rules

- Use the dot whenever the key is known and has no special characters. Use brackets only when the key is built, comes from a variable, or has special characters.
- Never write `phone.priceMAD`, `phone.priceEUR`… one by one in `priceIn`: one bracket expression.
- The page never types a value: everything comes from `phone[key]`.
- Change the color only with `classList`.

## Expected result

**Console:**

```
Nova X2 by Atlas
Colors: 3
undefinedEUR
3999 MAD
369 EUR
399 USD
Price not available in GBP
Screen: 6.4 inches
Warranty: 2 years · released in 2026
Nova X2 comes in 3 colors, and the most popular is black.
```

**Page:** the 9 rows of the Task 5 table.

## Done when

- [ ] Task 1: 2 lines with the dot
- [ ] Task 2: the `undefinedEUR` comment, and `priceIn` with one bracket expression
- [ ] Task 3: the `screen-size` error explained, and the right way
- [ ] Task 4: 2 properties added (dot and brackets), and the mini-challenge sentence
- [ ] Task 5: the select works, the `0` bug is explained and fixed
- [ ] Rules: dot by default, brackets only when needed

## Bonus (optional)

Make the **Colors** answer look better: when `phone[key]` is an array, show it joined with `', '`. Search MDN for `Array.isArray`.

## Hints

<details><summary>Task 2</summary>

`phone.price` looks for a key named exactly `price`: there is none, so it's `undefined`. Then `+ currency` joins the text. Inside `[ ]`, the whole expression `'price' + currency` is computed **first**, then used as the key.

</details>

<details><summary>Task 3</summary>

JavaScript reads `phone.screen - size`: a subtraction. `phone.screen` is `undefined`, and `size` is a variable that doesn't exist.

</details>

<details><summary>Task 4</summary>

A key with a `-` can only be written with brackets and quotes, like in Task 3.

</details>

<details><summary>Task 5</summary>

`document.querySelector('#field').addEventListener('change', function () { … })`, and `.value` gives the chosen option's value.
A missing key gives `undefined`. Compare with `undefined` instead of relying on truthy/falsy.

</details>
