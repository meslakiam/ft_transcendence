# 12.04 — Numeric separators: Morocco in numbers

> **Main topic:** `_` inside a number literal (`37_000_000`) makes it readable, and the engine ignores it; the rules (only between 2 digits); it does **not** work inside strings (`Number('230_000')` is `NaN`) — [JS_S12.md §4](../../../md/JS_S12.md#4-numeric-separators)
> **Also uses:** `Number.parseInt` (S12 §1), `replaceAll` (S09 §21)
> **Time:** ~20 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A fact sheet about Morocco has numbers nobody can read at a glance. Rewrite them with separators, find out which ways of writing `_` are allowed, and handle a user who types `230_000` in a form.

## Revise first (5 min)

- [S12 §4 Numeric Separators](../../../md/JS_S12.md#4-numeric-separators): the rules and the string trap.

## Starting point

- `script.js`: 3 big numbers written without separators, a `typed` string, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Make the numbers readable

Rewrite the 3 constants with `_` every 3 digits (edit the lines at the top). Log them:

```
Population: 37000000 · area: 446550 km² · Earth–Moon: 384400 km
```

The log shows no `_`: why?

### Task 2 — Same number, different grouping

A transfer fee written 2 ways: `15_00` and `1_500`. Are they equal?

```
15_00 === 1_500: true
```

### Task 3 — A price in centimes

The lesson says the meaning of `_` is up to you. A shop stores prices in centimes and writes `345_99` to mean "345 DH and 99 centimes". Log the price in DH:

```
Price: 345.99 DH
```

### Task 4 — Where can `_` go?

Type each one in the **console** (not in `script.js`: a syntax error stops the whole file). In a comment, write which ones work and why the others fail:

- `3._14`
- `_1000`
- `1__000`
- `1000_`
- `1_000.5`

One of them gives a **ReferenceError**, not a SyntaxError. Which one, and why? (Think: can a variable name start with `_`?)

### Task 5 — Separators in strings

The user typed `'230_000'` (`typed`). Log what `Number` and `Number.parseInt` give, then fix it: remove the `_` first, then convert:

```
Number('230_000'): NaN · parseInt: 230 · fixed: 230000
```

Which result is the most **dangerous** for a bank: `NaN` or `230`? Why?

## Rules

- Task 1: the logs come from the constants, not typed again.
- Task 4 is done in the console only: `script.js` must still run.

## Expected result

```
Population: 37000000 · area: 446550 km² · Earth–Moon: 384400 km
15_00 === 1_500: true
Price: 345.99 DH
Number('230_000'): NaN · parseInt: 230 · fixed: 230000
```

## Done when

- [ ] Task 1: 3 constants with separators
- [ ] Task 2: 2 groupings compared
- [ ] Task 3: centimes to DH
- [ ] Task 4: 5 literals tested, 4 errors explained (and the ReferenceError)
- [ ] Task 5: the string trap and its fix, and the danger question answered

## Bonus (optional)

The 2026 budget of a city: `2_500_000` DH for roads and `750_000` DH for parks. Log the total: `Budget: 3250000 DH`. Later (S12 §10) you will print it as `3,250,000.00 MAD` with `Intl.NumberFormat`.

## Hints

<details><summary>Task 4</summary>

The rule: `_` only **between 2 digits**. Next to the dot is not between 2 digits, and neither is the start or the end. `_1000` is not a number at all for JS: it is a name.

</details>

<details><summary>Task 5</summary>

`parseInt` reads digits from the start and stops at the first character that is not a digit. `replaceAll('_', '')` cleans the string.

</details>
