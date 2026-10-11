# 09.21 TS — Typed String Methods: Shop signup & search, typed

> **TS part of:** [09.21 — Strings — Part 2](../exercise.md) (the same name, emails, price, announcement and products; do the JS part first)
> **Main topic:** every string method returns a **new** `string`, and TypeScript checks the method names, the argument types and the return types, but not the **content**: a normalized email and a raw one are both `string`s, and a forgotten `trim()` result compiles; utility types like `Capitalize<…>` change **literal types**, not values — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#return-value-types), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)
> **Also uses:** parameter types (TS_S02 §4), literal types (TS_S02 §8), arrow functions with types (TS_S05 §3), a typed empty array (TS_S04 §5)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You clean the shop's user input again, in small typed functions: `capitalize`, `normalizeEmail`, `parsePrice`, `search` and `isSpam`. TypeScript catches the misspelled method names (`toLowercase`, `startWith`) and the wrong types (a price that is still text), all bugs that crashed or misbehaved in JavaScript. It can't see whether a string was cleaned: you find the classic bug where `trim()` is called and its result thrown away. You train typing small text helpers, and knowing where the types stop.

## Revise first (10 min)

- [TS_S02 §10 Return value types](../../../../../ts/md/TS_S02.md#return-value-types).
- [TS_S10 §15 Built-in utility types](../../../../../ts/md/TS_S10.md#the-most-common-ones): `Capitalize<S>`, `Lowercase<S>`.
- [JS S09 §21 Strings — Part 2](../../../../md/JS_S09.md#21-strings--part-2).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the values of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the shop page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_21-strings-part2/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Fix the capitals

1. Write the arrow `capitalize(name: string): string` like the JS part:

```
Hello Nadia! · Omar
```

2. Break it on purpose, one at a time, and write each error: use `name.toLowercase()` (lower-case `c`); call `capitalize(42)`. What would the JS part have done with the first one?
3. The shop's categories: `type Category = 'phones' | 'laptops' | 'cases';` and `type CategoryTitle = Capitalize<Category>;`. Hover over `CategoryTitle`. Then write `const title: CategoryTitle = capitalize('phones');` once: write the error. Why doesn't your function give a `CategoryTitle`?

### Task 2 — Normalize an email

1. Write `normalizeEmail(raw: string): string` and compare:

```
Login ok: true · "nadia@example.ma"
```

2. Write `loginEmail.trim();` alone on a line once, then compare `loginEmail === savedEmail`. What does `tsc` say? What does the comparison give? Why?
3. Answer in a comment: can a type tell a normalized email from a raw one?

### Task 3 — Turn a price text into a number

1. Like the JS part, the `replace` line:

```
replace: "1299,90 €"
```

2. Write `parsePrice(text: string): number` with `replaceAll` and `replace`. Return the clean text **without** `Number(…)` once: write the error. Then convert it:

```
Price: 1299.90 → 1299.9 (number)
```

3. What does `parsePrice('12 abc')` return? Is it a `number` for TypeScript? Is it a usable price?

### Task 4 — `replace` vs `replaceAll`

Like the JS part:

```
Mega sale: all phones -20%! Flash sale ends at midnight. flash deals everywhere.
Mega sale: all phones -20%! Mega sale ends at midnight. flash deals everywhere.
```

Write `announcement.replace('Flash sale', 2026)` once: write the error.

### Task 5 — Search products

1. Write `search(query: string): string[]` like the JS part (a typed empty array, `push`, return it):

```
"phone": Phone Case Leather | phone charger USB-C | Smart Phone X2
"  STAND ": Laptop Stand
```

2. Log the `USB-C` and `Smart` products. Write `startWith` (no `s`) once: write the error.

```
USB-C product: phone charger USB-C
Smart product: Smart Phone X2
```

### Task 6 — A spam filter

Write `isSpam(text: string): boolean` like the JS part:

```
Spam? true · false
```

## Rules

- No `any`, no `as`.
- Compare or search only **after** normalizing. Every helper has typed parameters and a return type; none of them logs.

## Expected result

`tsc` prints nothing. **Console:**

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

- [ ] Task 1: `capitalize`, the 2 errors, `CategoryTitle` and why the function doesn't give one
- [ ] Task 2: `normalizeEmail`, the thrown-away `trim()`, and what types can't tell
- [ ] Task 3: `parsePrice` returns a `number`, and the `'12 abc'` test
- [ ] Task 4: first vs all, the `2026` error
- [ ] Task 5: `search` with a typed array, the `startWith` error
- [ ] Task 6: `isSpam`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, replace every `flash`, whatever its capitals, with a regular expression: `announcement.replace(/flash/gi, 'mega')`. Hover over `replace`: which types does its first parameter accept?

## Hints

<details><summary>Task 1</summary>

`Capitalize<Category>` is computed by TypeScript from the literal types: `'Phones' | 'Laptops' | 'Cases'`. It runs no code. Your `capitalize` returns `string` (any text), and a `string` doesn't fit a union of 3 literal types.

</details>

<details><summary>Task 2</summary>

Strings never change: `trim()` returns a **new** string, and the line throws it away. For TypeScript it's a valid statement, so nothing is reported, and `loginEmail` still has its spaces.

</details>

<details><summary>Task 3</summary>

`Number('12abc')` is `NaN`, and `NaN` is a `number`. The type says "a number", not "a valid price": check with `Number.isNaN` when the text comes from a user.

</details>
