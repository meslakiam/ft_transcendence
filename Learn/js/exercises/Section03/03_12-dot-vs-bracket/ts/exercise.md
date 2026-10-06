# 03.12 TS — Keys TypeScript Knows: Phone shop product lookup, typed

> **TS part of:** [03.12 — Dot vs Bracket Notation](../exercise.md) (the same phone and product page; do the JS part first)
> **Main topic:** with brackets, the key must be a key TypeScript **knows**: a template literal type builds `priceMAD | priceEUR | priceUSD`, an object type declares the keys you add later, and a **type predicate** checks a key that comes from the page — [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types), [TS_S10.md §5](../../../../../ts/md/TS_S10.md#5-extracting-keys-with-keyof), [TS_S07.md §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)
> **Also uses:** literal types (TS_S02 §8), object type aliases & optional properties (TS_S02 §9, §14), the `in` operator (TS_S07 §3), `TS7053` (TS_S10 §6), events (JS S07 §3)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

The JS part read the phone's keys with the dot and with brackets, built keys like `'price' + currency`, and took a key from a `<select>`. In TypeScript, a key built from any string is an error: TypeScript can't know that it exists. You give it the information it needs: a `Currency` type and a template literal type for the price keys, a `Phone` type for the keys you add later, and a function that **proves** a string from the page is a real key. You train making dynamic keys type-safe instead of falling back to `any`.

## Revise first (10 min)

- [TS_S10 §11 Template Literal Types](../../../../../ts/md/TS_S10.md#all-combinations-of-string-literal-types): all the combinations of string literal types.
- [TS_S10 §5 `keyof`](../../../../../ts/md/TS_S10.md#5-extracting-keys-with-keyof) and [§6](../../../../../ts/md/TS_S10.md#6-keyof--a-more-useful-example), the note about `TS7053`.
- [TS_S07 §6 Type Predicates](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates): writing `x is Type` yourself, and the warning.
- [JS S03 §12 Dot vs Bracket Notation](../../../../md/JS_S03.md#12-dot-vs-bracket-notation): the rule at the end.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `phone` object of the JS part (no type yet), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the product page of the JS part (`../style.css`): a `<select id="field">` whose options have keys of `phone` as `value` (plus `battery`, which doesn't exist), and an empty `<p class="answer">`. It loads `dist/app.js`.
- `../style.css` has `.answer--error`: the answer in red.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_12-dot-vs-bracket/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The dot, for keys you know

Log with the dot, like the JS part:

```
Nova X2 by Atlas
Colors: 3
```

Then write `phone.colours` once (British spelling): write the error, then undo.

### Task 2 — Brackets, for keys you build

1. Create `const currency = 'EUR';` and log `phone.price + currency`, like the JS part. Write the error: in the JS part, this printed `undefinedEUR`. Delete it.
2. Try `phone['price' + currency]`: write the error. What type does TypeScript give `'price' + currency`?
3. Create `type Currency = 'MAD' | 'EUR' | 'USD';`. Write the arrow `priceIn(currency: Currency)`: it returns `'<price> <currency>'`, with **one** bracket expression that builds the key with a template literal: `` phone[`price${currency}`] ``. Log 3 calls:

```
3999 MAD
369 EUR
399 USD
```

4. Change the parameter to `currency: string` for a moment: write the error (look at the type of the key in the message). Put `Currency` back.
5. Add `priceIn('GBP')`: write the error. In the JS part, you needed an extra branch for a currency that doesn't exist. Do you need it here? Delete the call.

### Task 3 — A key with a dash

1. Log `phone.screen-size` like the JS part. Write the 2 errors, and how TypeScript read that line (the same as JavaScript).
2. Read it the right way, then misspell it once as `phone['screen-sise']`: write the error. With brackets **and** a string literal, does TypeScript still check the key?

```
Screen: 6.4 inches
```

### Task 4 — Add properties: declare them first

1. Like the JS part, add `phone.warranty = 2;` and `phone['release-year'] = 2026;`. Run `tsc` and write both errors. In JavaScript, adding a property is always allowed: why does TypeScript refuse it?
2. Above `phone`, write `type Phone` by hand: all the keys of the object (a key with a dash goes in quotes: `'screen-size': number;`), plus `warranty` and `'release-year'` as **optional** numbers. Give `phone` the type `Phone`. Run `tsc`: the 2 lines compile now.
3. Log, all values from the object:

```
Warranty: 2 years · released in 2026
Nova X2 comes in 3 colors, and the most popular is black.
```

### Task 5 — The customer chooses

1. Select `#field` (`HTMLSelectElement`) and `.answer` (`HTMLParagraphElement`). On `'change'`, read `const key = fieldEl.value;` and try `answerEl.textContent = String(phone[key]);`. Run `tsc` and write the error: what type is `key`?
2. Write `isPhoneKey(key: string): key is keyof Phone`. It returns `key in phone`. Remove the return type once and run `tsc`: does TypeScript infer the predicate this time? Put it back.
3. In the handler: if `isPhoneKey(key)`, show `String(phone[key])` and remove `.answer--error`; else show `Wrong request!` and add `.answer--error`.
4. Choose **Discount**: it shows `0`. Answer in a comment: in the JS part, `if (phone[key])` hid the `0`. Why doesn't your check have that bug? Would TypeScript have stopped `if (phone[key])` inside the `isPhoneKey` branch?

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

- The dot whenever the key is known and has no special characters. Brackets only for a built key, a key from a variable, or a key with special characters.
- `priceIn` reads the price with **one** bracket expression.
- No `any`, no `as` to force a key: TypeScript must **know** every key you use.
- The page never types a value: everything comes from `phone[key]`.
- Change the color only with `classList`.

## Expected result

`tsc` prints nothing. **Console:**

```
Nova X2 by Atlas
Colors: 3
3999 MAD
369 EUR
399 USD
Screen: 6.4 inches
Warranty: 2 years · released in 2026
Nova X2 comes in 3 colors, and the most popular is black.
```

(The `undefinedEUR` and `GBP` lines of the JS part can't compile here.)

**Page:** the 9 rows of the Task 5 table.

## Done when

- [ ] Task 1: 2 lines with the dot, and the `colours` error
- [ ] Task 2: the `price` error, the `string` key error, `Currency`, and `priceIn` with one template-literal key
- [ ] Task 3: the `screen-size` errors explained, and the checked string key
- [ ] Task 4: the 2 "add a property" errors, `Phone` with 2 optional keys, and the 2 lines
- [ ] Task 5: the `string` key error, `isPhoneKey`, the select works, and the `0` answer
- [ ] Rules: no `any`, no `as`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, show the colors joined with `', '`. Inside the `isPhoneKey` branch, store `const value = phone[key];` and hover over it: it's a union. Check `Array.isArray(value)` and hover over `value` inside that `if`: TypeScript narrowed it. Which kind of type guard is this ([TS_S07 §12](../../../../../ts/md/TS_S07.md#12-cheat-sheet), the table)?

## Hints

<details><summary>Task 2</summary>

`+` between 2 strings gives a `string` for TypeScript, and a plain `string` can be **any** key, so TypeScript refuses it (`TS7053`, [TS_S10 §6](../../../../../ts/md/TS_S10.md#6-keyof--a-more-useful-example), the note). With `currency: Currency`, the template literal can only be `'priceMAD'`, `'priceEUR'` or `'priceUSD'`: the same idea as `FilePermissions` ([TS_S10 §11](../../../../../ts/md/TS_S10.md#all-combinations-of-string-literal-types)).

</details>

<details><summary>Task 4</summary>

An object type lists **all** the keys an object may have: TypeScript doesn't let you add a key that isn't in the type ([TS_S07 §8](../../../../../ts/md/TS_S07.md#8-index-types), the `data.id = 5` example). An optional key may be missing at first and set later ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-properties)).

</details>

<details><summary>Task 5</summary>

A `<select>`'s `value` is a `string`: TypeScript doesn't read your `<option>` tags. `key in phone` is the JavaScript `in` operator ([TS_S07 §3](../../../../../ts/md/TS_S07.md#3-more-on-type-guards-the-in-operator)). It checks the object, so TypeScript doesn't infer what it proves about the **key**: you write `key is keyof Phone` yourself, and TypeScript trusts it, like `as` ([TS_S07 §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates), the warning). Your check asks "is it a key?", not "is the value truthy?".

</details>
