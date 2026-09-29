# 11.27 — Array methods practice: Wallet app report

> **Main topic:** real chains across many objects: `flatMap` → `filter` → `reduce`; `reduce` as a counter (`++count`, not `count++`); `reduce` to an **object** with a computed key, then destructuring; a string helper with `split` → `map` → `join` and an exceptions list — [JS_S11.md §27](../../../md/JS_S11.md#27-array-methods-practice)
> **Also uses:** destructuring (S09 §2), bracket notation (S03 §12), string methods (S09 §20–22), `includes` (S03 §9)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A mobile wallet app has 3 users. Build the monthly report: the total of all money in, the number of big moves, in and out in one pass, each user's balance and the richest user. Then write a helper that formats article titles for the app's blog.

## Revise first (10 min)

- [S11 §27 Array Methods Practice](../../../md/JS_S11.md#27-array-methods-practice): the 4 exercises, the `count++` trap, and why the reduce callback must `return sums`.
- [S11 §11 reduce](../../../md/JS_S11.md#11-reduce): the "maximum value" example.

## Starting point

- `script.js`: `wallets` (3 objects: `owner`, `moves`) and `exceptions` (11 small words), plus one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — All the money in

All the moves of all the wallets, only the positive ones, added up. One chain:

```
Money in: 7875 DH
```

### Task 2 — Count with `reduce`

How many moves are **1000 or more**? Use `reduce` as a counter (no `filter`, no `length`):

```
Big moves (1000+): 3
```

Then write the same code with `count++` instead and log it:

```
With count++: 0
```

In a comment: why `0`? (What does `count++` **return**?)

### Task 3 — Reduce to an object

In **one** `reduce`, compute both totals: `moneyIn` and `moneyOut`. The accumulator is an object `{ moneyIn: 0, moneyOut: 0 }`; pick the key with bracket notation and a ternary. Destructure the result straight into 2 variables:

```
In: 7875 DH · out: -2095 DH
```

### Task 4 — Balance per wallet, and the richest

1. `map` the wallets to new objects `{ owner, balance }` (the balance is a `reduce` on `moves`) and log them:

   ```
   Sara: 1415 DH
   Omar: 3730 DH
   Lina: 635 DH
   ```

2. Find the richest with a `reduce` whose accumulator is the best object so far:

   ```
   Richest: Omar (3730 DH)
   ```

### Task 5 — Title case

Write `convertTitleCase(title)`: every word gets a capital first letter, except the words in `exceptions`, but the **first** word of the title is always capitalized. Test it with:

```
A Guide to the Souks of Fes and Marrakech
The Alchemist
Sunset in the Sahara with Friends
And Then There Were None
```

The inputs: `'a guide to the souks of fes and marrakech'`, `'THE ALCHEMIST'`, `'sunset in the sahara with friends'`, `'and then there were none'`.

## Rules

- No loops: array methods only.
- `wallets` never changes.
- Task 3: exactly one `reduce`.

## Expected result

```
Money in: 7875 DH
Big moves (1000+): 3
With count++: 0
In: 7875 DH · out: -2095 DH
Sara: 1415 DH
Omar: 3730 DH
Lina: 635 DH
Richest: Omar (3730 DH)
A Guide to the Souks of Fes and Marrakech
The Alchemist
Sunset in the Sahara with Friends
And Then There Were None
```

## Done when

- [ ] Task 1: `flatMap` → `filter` → `reduce`
- [ ] Task 2: a `reduce` counter, and the `count++` trap explained
- [ ] Task 3: one `reduce` to an object, destructured
- [ ] Task 4: `map` to objects, then the richest with `reduce`
- [ ] Task 5: `convertTitleCase` passes the 4 tests

## Bonus (optional)

1. Task 3 again, but with the totals of **each** owner in one `reduce` on `wallets`: `{ Sara: 1415, Omar: 3730, Lina: 635 }` (the key is the owner's name).
2. `-2095` is ugly in a report. Log `out: 2095 DH` with `Math.abs`.

## Hints

<details><summary>Task 2</summary>

`count++` gives back the value **before** adding 1. The reduce callback returns that old value, so the accumulator never grows. `++count` or `count + 1` return the new value.

</details>

<details><summary>Task 3</summary>

Inside the callback: add the move to `sums[...]` where the key is `'moneyIn'` or `'moneyOut'` from a ternary, then **return** `sums`. Without the `return`, the next step gets `undefined`.

</details>

<details><summary>Task 4</summary>

Like the maximum example in §11: start with the first balance object, and keep whichever of `best` and the current one has the bigger `balance`.

</details>

<details><summary>Task 5</summary>

A small `capitalize` helper (first letter uppercase + the rest with `slice(1)`) used twice: once per word in `map`, and once on the whole joined string for the first word. Lowercase the title first, or `THE ALCHEMIST` stays in capitals.

</details>
