# 09.09 TS — What the Loop Variable Is: Weekend groceries, typed

> **TS part of:** [09.09 — for-of Loop](../exercise.md) (the same groceries, cart, review and to-dos; do the JS part first)
> **Main topic:** in a `for-of` loop TypeScript infers the type of the loop variable from what you loop over: an element, an `[index, element]` pair from `.entries()`, a one-character `string`; the loop variable is a `const`; and `for-in` (keys, always `string`) is caught as soon as you use an element's property — [TS_S02.md §3](../../../../../ts/md/TS_S02.md#3-type-inference), [TS_S05.md §7](../../../../../ts/md/TS_S05.md#7-array--object-destructuring)
> **Also uses:** object types (TS_S02 §9), tuples (TS_S02 §6), `const` (TS_S05 §2), a typed empty array & return types (TS_S04 §4–5)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You loop over the weekend groceries again, and hover over every loop variable to see what TypeScript knows about it. A misspelled property in the loop head and a `for-in` that loops over the wrong thing become compile errors. A swapped `[item, i]` still compiles: TypeScript can't read your variable names. Last, the to-do filter becomes a typed function that returns its result instead of logging. You train trusting inference in loops, and checking it with a hover.

## Revise first (10 min)

- [TS_S02 §3 Type Inference](../../../../../ts/md/TS_S02.md#3-type-inference).
- [TS_S05 §7 Array & Object Destructuring](../../../../../ts/md/TS_S05.md#7-array--object-destructuring), and [§2 `const`](../../../../../ts/md/TS_S05.md#const-the-value-cant-be-changed).
- [TS_S04 §5 Step 3: local variables](../../../../../ts/md/TS_S04.md#step-3-set-up-local-variables): a typed empty array.
- [JS S09 §9 for-of Loop](../../../../md/JS_S09.md#9-for-of-loop).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 4 values of the JS part (`cart` **without** a type), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the groceries page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_09-for-of/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The simplest loop

Log every grocery, like the JS part. Hover over `item`. Then write `item = item.toUpperCase();` inside the loop once: write the error. Each round of the loop gets a **new** `item` constant: to log the upper-case name, use a new constant. Remove the line.

```
Milk
Bread
Olive oil
Mint
Eggs
```

### Task 2 — With the index

1. Number the list with `.entries()` and `[i, item]`, like the JS part. Hover over `i` and `item`.

```
1. Milk
2. Bread
3. Olive oil
4. Mint
5. Eggs
```

2. Swap the 2 names once: `[item, i]`. Does it compile? What does the first line print? Hover again, and write why TypeScript can't help here. Put the names back.

### Task 3 — Destructure objects in the loop head

1. Create `type CartItem` and give `cart` the type `CartItem[]`. Loop with `{ name, qty, price }` in the loop head, and total the cart:

```
Milk: 2 × 8 DH
Bread: 3 × 1.5 DH
Mint: 1 × 3 DH
Total: 23.5 DH
```

2. Misspell `price` as `prices` in the loop head once: write the error. What would the JS part have printed for the total?
3. Write `for (const item in cart)` (`in`, not `of`) and log `item.name` once: write the error. Hover over `item`: what does `for-in` give you? Remove the loop.

### Task 4 — Strings are iterable

Like the JS part, count the `!` in `review` and the vowels of `'Olive oil'`. Hover over the loop variable: TypeScript has no "character" type.

```
Exclamation marks: 4
Vowels in "Olive oil": 5
```

### Task 5 — `continue` and `break`, in a typed function

Write `pendingTodos(list: string[]): string[]`: it loops with `for-of`, stops at `'STOP'` (`break`), skips the done tasks (`continue`), and **returns** the others in a typed empty array. Then log each one with a second `for-of`:

```
To do: Call the plumber
To do: Water the plants
```

Write in a comment why `Clean the car` is not in the result.

### Task 6 — When is a classic `for` better?

Like the JS part, answer in a comment: which 2 kinds of loops can't be written simply with `for-of`?

## Rules

- No `any`, no `as`.
- Tasks 1–5: `for-of` only. No `for (let i = 0; …)`, no `forEach`, no `groceries[i]`.
- `pendingTodos` returns its result; it doesn't log.

## Expected result

`tsc` prints nothing. **Console:**

```
Milk
Bread
Olive oil
Mint
Eggs
1. Milk
2. Bread
3. Olive oil
4. Mint
5. Eggs
Milk: 2 × 8 DH
Bread: 3 × 1.5 DH
Mint: 1 × 3 DH
Total: 23.5 DH
Exclamation marks: 4
Vowels in "Olive oil": 5
To do: Call the plumber
To do: Water the plants
```

## Done when

- [ ] Task 1: the hover, and the `const` error
- [ ] Task 2: the types of `i` and `item`, and the swapped names that compile
- [ ] Task 3: `CartItem`, the total, the `prices` error, the `for-in` error
- [ ] Task 4: 2 loops over strings
- [ ] Task 5: `pendingTodos` returns a typed array
- [ ] Task 6: 2 cases for a classic `for`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, destructure both levels in the loop head: `for (const [i, { name, qty }] of cart.entries())`, and hover over `name`. Log `#1 Milk ×2`…

## Hints

<details><summary>Task 2</summary>

`.entries()` gives pairs `[number, string]`: the first element is always the index. With `[item, i]`, `item` gets the number and `i` the string, and `i + 1` is still valid code: `+` with a string joins.

</details>

<details><summary>Task 3</summary>

`for-in` loops over the **keys** of an object, and the keys of an array are its indexes, as strings: `'0'`, `'1'`, `'2'`. A string has no `name` property.

</details>

<details><summary>Task 5</summary>

`const pending: string[] = [];` then `push` in the loop, and `return pending;` after it. `break` ends the loop, so the `return` still runs.

</details>
