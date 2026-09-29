# 09.09 — for-of Loop: Weekend groceries

> **Main topic:** `for (const item of iterable)`: loop over arrays with no counter, get the index with `.entries()` and destructuring, destructure objects in the loop head, loop over strings, `break` and `continue` — [JS_S09.md §9](../../../md/JS_S09.md#9-for-of-loop)
> **Also uses:** destructuring (S09 §1–2), `includes` / `startsWith` (S09 §21)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A weekend groceries helper lists what to buy, totals the cart, reads a customer review and filters a to-do list. Every loop is a `for-of`: no `i = 0`, no `i < length`, no `i++`. You also see the 2 moments when you still want a classic `for`.

## Revise first (10 min)

- [S09 §9 for-of Loop](../../../md/JS_S09.md#9-for-of-loop): the loop, and `.entries()` for the index.
- [S03 §16](../../../md/JS_S03.md#16-looping-arrays-break--continue): `break` and `continue`.

## Starting point

- `script.js`: `groceries`, a `cart` of objects, a `review` string, a `todos` list, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The simplest loop

Log every grocery, one per line:

```
Milk
Bread
Olive oil
Mint
Eggs
```

### Task 2 — With the index

Number the list, starting at 1. Use `groceries.entries()` and destructure `[i, item]` in the loop head:

```
1. Milk
2. Bread
3. Olive oil
4. Mint
5. Eggs
```

### Task 3 — Destructure objects in the loop head

Loop over `cart` with `for (const { name, qty, price } of cart)`. Log each line and the total:

```
Milk: 2 × 8 DH
Bread: 3 × 1.5 DH
Mint: 1 × 3 DH
Total: 23.5 DH
```

### Task 4 — Strings are iterable

1. Count the `!` characters in `review`:

```
Exclamation marks: 4
```

2. Count the vowels of `'Olive oil'` (upper or lower case). Loop over the **lower-case** version, and check each letter with `'aeiou'.includes(letter)`:

```
Vowels in "Olive oil": 5
```

### Task 5 — `continue` and `break`

Loop over `todos`:
- stop the whole loop at `'STOP'`
- skip the tasks that are already done (they start with `'✓'`)
- log the others

```
To do: Call the plumber
To do: Water the plants
```

Write in a comment why `Clean the car` is not logged.

### Task 6 — When is a classic `for` better?

Answer in a comment, with an example from S03 for each: which 2 kinds of loops can't be written simply with `for-of`?

## Rules

- Tasks 1–5: `for-of` only. No `for (let i = 0; …)`, no `forEach`.
- No `groceries[i]`: the loop gives you the item.

## Expected result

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

- [ ] Task 1: a plain `for-of`
- [ ] Task 2: index with `.entries()`
- [ ] Task 3: object destructuring in the loop head
- [ ] Task 4: 2 loops over strings
- [ ] Task 5: `break` and `continue`
- [ ] Task 6: 2 cases for a classic `for`

## Bonus (optional)

Loop over `cart.entries()` and destructure **both** levels in the head: `for (const [i, { name, qty }] of cart.entries())`. Log `#1 Milk ×2`…

## Hints

<details><summary>Task 2</summary>

`groceries.entries()` gives `[index, element]` pairs: `for (const [i, item] of groceries.entries())`. The index starts at 0.

</details>

<details><summary>Task 4</summary>

A string is iterable: `for (const ch of review)` gives one character at a time.

</details>

<details><summary>Task 6</summary>

Think of [S03 §17](../../../md/JS_S03.md#17-looping-backwards--nested-loops): going backwards, and loops that count by steps (like `minute += 15` in the Pomodoro exercise).

</details>
