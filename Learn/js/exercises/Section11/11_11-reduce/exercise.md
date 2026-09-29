# 11.11 — `reduce`: Monthly expenses

> **Main topic:** `reduce((acc, cur, i, arr) => …, initial)`: the callback returns the **next accumulator**, and at the end `reduce` returns one value: a sum, a max, a count, an average, even an object — [JS_S11.md §11](../../../md/JS_S11.md#11-reduce)
> **Also uses:** `??` (S09 §6), `Object.entries` (S09 §12), `toFixed` (S02 §12), `try...catch` (S16 §18)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A budgeting app reduces a month of expenses to the numbers that matter: the total, the biggest and smallest expense, how many were over 50 DH, the average, and the total per category. Every one is a `reduce`, and each one needs a different accumulator and starting value. You also see the snowball roll, step by step.

## Revise first (10 min)

- [S11 §11 reduce](../../../md/JS_S11.md#11-reduce): the step-by-step log, the loop version, the maximum, and the last sentence.
- [S11 §27](../../../md/JS_S11.md#27-array-methods-practice): reduce as a counter and to an object.

## Starting point

- `script.js`: `expenses` (DH) and `categories` (same order), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — A sum, step by step

With a function expression callback that logs each step before returning:

```
Step 0: 0 + 120
Step 1: 120 + 45
Step 2: 165 + 300
Step 3: 465 + 15
Step 4: 480 + 80
Step 5: 560 + 60
Total: 620 DH
```

### Task 2 — The same with a loop

```
Loop total: 620 DH
```

Which line of the loop plays the role of the accumulator, and which one the starting value?

### Task 3 — The biggest and the smallest

The accumulator is "the biggest so far". Start with the **first** expense, not `0`:

```
Biggest: 300 DH · smallest: 15 DH
```

Why would a start of `0` break the smallest?

### Task 4 — A counter

Count the expenses over 50 DH with `reduce` (the accumulator is a count):

```
Over 50 DH: 4
```

### Task 5 — The average

Use the 4th parameter (the array) to divide each expense by the length **inside** the callback, like the challenge trick. Log the raw value, then with 2 decimals:

```
103.33333333333333
Average: 103.33 DH
```

### Task 6 — Reduce to an object

Build the total per category: the accumulator is an object that starts as `{}`. Use the index to read the category, and `??` for the first time a category shows up. Then loop over the result:

```
food: 135 DH
transport: 105 DH
rent: 300 DH
fun: 80 DH
```

What must the callback **return** here, and what happens if you forget it?

### Task 7 — Why always give a starting value

1. Call `[].reduce((a, b) => a + b)` (no starting value) inside `try { … } catch (e) { … }` and log the error.
2. Then with `0` as the starting value:

```
TypeError: Reduce of empty array with no initial value
With 0: 0
```

## Rules

- Every task (except Task 2) is a `reduce`, and every `reduce` has a starting value.
- No outer variables changed inside the callbacks: everything goes through the accumulator.

## Expected result

```
Step 0: 0 + 120
Step 1: 120 + 45
Step 2: 165 + 300
Step 3: 465 + 15
Step 4: 480 + 80
Step 5: 560 + 60
Total: 620 DH
Loop total: 620 DH
Biggest: 300 DH · smallest: 15 DH
Over 50 DH: 4
103.33333333333333
Average: 103.33 DH
food: 135 DH
transport: 105 DH
rent: 300 DH
fun: 80 DH
TypeError: Reduce of empty array with no initial value
With 0: 0
```

## Done when

- [ ] Task 1: a sum with its steps
- [ ] Task 2: the loop, and the 2 matching parts
- [ ] Task 3: max and min starting from the first element
- [ ] Task 4: a counter
- [ ] Task 5: the average trick
- [ ] Task 6: an object accumulator, and why it must be returned
- [ ] Task 7: the empty-array error

## Bonus (optional)

With one `reduce`, build the sentence `120 + 45 + 300 + 15 + 80 + 60 = 620 DH` (the accumulator is a string; the first element must not get a `+` before it).

## Hints

<details><summary>Task 3</summary>

`(acc, e) => (e > acc ? e : acc)`. With `0` as a start, the smallest would stay `0`, because no expense is below `0`.

</details>

<details><summary>Task 6</summary>

`acc[categories[i]] = (acc[categories[i]] ?? 0) + e;` then `return acc;`. Whatever the callback returns becomes `acc` at the next step: without `return`, the next `acc` is `undefined`.

</details>
