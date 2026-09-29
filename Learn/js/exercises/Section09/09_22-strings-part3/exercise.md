# 09.22 — Strings — Part 3: Receipt printer

> **Main topic:** `split` (string → array) and `join` (array → string), capitalizing every word, `padStart` / `padEnd` to align text, masking with `padStart`, and `repeat` — [JS_S09.md §22](../../../md/JS_S09.md#22-strings--part-3)
> **Also uses:** destructuring (S09 §1), `for-of` (S09 §9), `toFixed` (S02 §12), `String()` (S02 §13)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A small shop prints its receipts as plain text in the console: a clean name, lines aligned in 2 columns, a total, a masked phone number and a star rating. Every piece is built with the Part 3 methods, with no manual counting of spaces.

## Revise first (10 min)

- [S09 §22 Strings — Part 3](../../../md/JS_S09.md#22-strings--part-3): `split` / `join`, `capitalizeName`, padding, `maskCreditCard`, `repeat`.

## Starting point

- `script.js`: a shopping `list` saved as one string, a `fullName`, a `cart` of `[name, price]` pairs, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `split` and `join`

1. Split `list` into an array, and log how many items and the items joined with `' | '`:

```
4 items: milk | bread | mint tea | honey
```

2. Split `fullName` into `first` and `last` with destructuring, and build `'Mr. Yassine ALAOUI'` with an array and `join(' ')`:

```
Mr. Yassine ALAOUI
```

### Task 2 — Capitalize every word

Write `capitalizeName(name)`: split into words, capitalize the first letter of each, join again. It returns the string.

```
Fatima Zahra El Amrani
```

(`capitalizeName('fatima zahra el amrani')`.)

### Task 3 — An aligned receipt

Write `receiptLine(name, price)`: the name padded to 12 characters with dots (`padEnd`), then the price with 2 decimals padded to 8 characters with spaces (`padStart`). Print the cart, a line of 20 dashes (`repeat`), and the total:

```
Milk........    8.00
Bread.......    1.50
Mint tea....   12.00
Honey.......   45.00
--------------------
TOTAL.......   66.50
```

Every line is exactly 20 characters. Check one with `.length`.

### Task 4 — Mask a phone number

Write `maskPhone(number)`: it shows only the last 4 digits and replaces the others with `*`, keeping the same length. It must work with a string **and** with a number:

```
******5678
*****5678
```

(`maskPhone('0612345678')` and `maskPhone(612345678)`.) Why is the second one shorter?

### Task 5 — Star ratings

Write the arrow `stars(rating)`: `rating` full stars `★` then empty stars `☆`, 5 in total:

```
5/5 ★★★★★
3/5 ★★★☆☆
0/5 ☆☆☆☆☆
```

## Rules

- No loops over characters: `split`, `join`, `pad…`, `repeat` do the work (a loop over words or cart lines is fine).
- Every function returns a string; only the calls log.

## Expected result

```
4 items: milk | bread | mint tea | honey
Mr. Yassine ALAOUI
Fatima Zahra El Amrani
Milk........    8.00
Bread.......    1.50
Mint tea....   12.00
Honey.......   45.00
--------------------
TOTAL.......   66.50
******5678
*****5678
5/5 ★★★★★
3/5 ★★★☆☆
0/5 ☆☆☆☆☆
```

## Done when

- [ ] Task 1: `split` into an array and into variables, and `join`
- [ ] Task 2: `capitalizeName`
- [ ] Task 3: aligned lines with `padEnd` / `padStart`, and the dashes with `repeat`
- [ ] Task 4: `maskPhone` for a string and a number
- [ ] Task 5: `stars`

## Bonus (optional)

Center a title on the 20-character receipt: `centered('SOUK SHOP', 20)` → `     SOUK SHOP      ` (padStart by half the free space, then padEnd to the full width).

## Hints

<details><summary>Task 3</summary>

`name.padEnd(12, '.')` then `price.toFixed(2).padStart(8)`: `toFixed` already returns a string, so `padStart` works on it. The default padding character is a space.

</details>

<details><summary>Task 4</summary>

`String(number)` first. The last 4: `str.slice(-4)`. Then `padStart(str.length, '*')`. The number `612345678` never had a leading `0`: numbers don't keep it.

</details>

<details><summary>Task 5</summary>

`'★'.repeat(rating) + '☆'.repeat(5 - rating)`.

</details>
