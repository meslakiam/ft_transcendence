# 09.21 — Strings — Part 2: Shop signup & search

> **Main topic:** `toLowerCase` / `toUpperCase`, `trim`, `replace` (first match) vs `replaceAll`, and the boolean methods `includes`, `startsWith`, `endsWith`; always normalize user input before comparing — [JS_S09.md §21](../../../md/JS_S09.md#21-strings--part-2)
> **Also uses:** `slice` (S09 §20), `Number()` (S02 §13), `for-of` (S09 §9)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

An online shop cleans what users type: a name with random capitals, an email with spaces and a line break, a price copied from another website. Then it searches the catalog without caring about capitals, and flags spam reviews. Every step is a small string method, and every comparison happens **after** the text is normalized.

## Revise first (10 min)

- [S09 §21 Strings — Part 2](../../../md/JS_S09.md#21-strings--part-2): capitalization, the email example, `replace` / `replaceAll`, the 3 booleans, `checkBaggage`.

## Starting point

- `script.js`: a typed name, a saved and a typed email, a price text, an announcement, a `products` array, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Fix the capitals

Write `capitalize(name)`: all lower case, then the first letter upper case:

```
Hello Nadia! · Omar
```

(`capitalize(typedName)` and `capitalize('oMAR')`.)

### Task 2 — Normalize an email

Clean `loginEmail` (lower case + remove spaces and the line break), then compare with `savedEmail`:

```
Login ok: true · "nadia@example.ma"
```

### Task 3 — Turn a price text into a number

1. `priceFR.replace(' ', '')` removes only **one** space:

```
replace: "1299,90 €"
```

2. Build the clean text with `replaceAll` (all the spaces), then `replace` the comma with a dot and remove `€`. Then convert it:

```
Price: 1299.90 → 1299.9 (number)
```

### Task 4 — `replace` vs `replaceAll`

The shop renames "Flash sale" to "Mega sale". Log the announcement with `replace`, then with `replaceAll`:

```
Mega sale: all phones -20%! Flash sale ends at midnight. flash deals everywhere.
Mega sale: all phones -20%! Mega sale ends at midnight. flash deals everywhere.
```

Why is `flash deals` never changed?

### Task 5 — Search products

1. Write `search(query)`: it returns an array of the products whose name **includes** the query, whatever the capitals and the spaces around the query:

```
"phone": Phone Case Leather | phone charger USB-C | Smart Phone X2
"  STAND ": Laptop Stand
```

2. Loop over `products`: log the ones that **start** with `'Smart'` and the ones that **end** with `'USB-C'`:

```
USB-C product: phone charger USB-C
Smart product: Smart Phone X2
```

### Task 6 — A spam filter

Write `isSpam(text)`: `true` if the text contains `scam` or `fake`, in any capitals:

```
Spam? true · false
```

(`isSpam('This is a SCAM, do not buy!')` and `isSpam('Great phone, fast delivery')`.)

## Rules

- Compare or search only **after** normalizing (lower case + `trim` where users type).
- No loops over characters: string methods only (a loop over `products` is fine).
- `capitalize`, `search` and `isSpam` return values; they don't log.

## Expected result

```
Hello Nadia! · Omar
Login ok: true · "nadia@example.ma"
replace: "1299,90 €"
Price: 1299.90 → 1299.9 (number)
Mega sale: all phones -20%! Flash sale ends at midnight. flash deals everywhere.
Mega sale: all phones -20%! Mega sale ends at midnight. flash deals everywhere.
"phone": Phone Case Leather | phone charger USB-C | Smart Phone X2
"  STAND ": Laptop Stand
USB-C product: phone charger USB-C
Smart product: Smart Phone X2
Spam? true · false
```

## Done when

- [ ] Task 1: `capitalize`
- [ ] Task 2: the normalized email matches
- [ ] Task 3: `replace` vs `replaceAll`, then a real number
- [ ] Task 4: first vs all, and case sensitivity
- [ ] Task 5: a case-insensitive search, `startsWith`, `endsWith`
- [ ] Task 6: `isSpam`

## Bonus (optional)

Make the announcement replacement case-insensitive too, so `flash deals` becomes `mega deals`: use a regular expression with the `g` and `i` flags, like `/flash/gi` (§21 shows `/door/g`).

## Hints

<details><summary>Task 2</summary>

`loginEmail.toLowerCase().trim()`: methods can be chained because each one returns a new string. `trim` removes spaces **and** line breaks at both ends.

</details>

<details><summary>Task 3</summary>

`priceFR.replaceAll(' ', '').replace(',', '.').replace('€', '')` → `'1299.90'`. `Number('1299.90')` is `1299.9`: the trailing 0 isn't part of the number.

</details>

<details><summary>Task 5</summary>

Normalize **both** sides: `product.toLowerCase().includes(query.toLowerCase().trim())`.

</details>
