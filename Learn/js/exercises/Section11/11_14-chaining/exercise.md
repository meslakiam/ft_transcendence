# 11.14 — Chaining Methods: Orders pipeline

> **Main topic:** chaining array methods: each method that returns an array can be followed by another; `reduce` (and `join`) return one value, so they end the chain; debugging with the `arr` parameter; never mutate the original in a chain — [JS_S11.md §14](../../../md/JS_S11.md#14-chaining-methods)
> **Also uses:** `filter` / `map` / `reduce` (S11 §8–11), `sort` (S11 §22), `slice` (S11 §1)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A shop turns its raw orders into numbers with pipelines: keep the paid orders, take their amounts, add them up, convert to euros. You write each pipeline as one chain, learn to look inside a chain when it gives a strange result, and see what happens when a mutating method like `sort` sneaks into a chain at the wrong place.

## Revise first (10 min)

- [S11 §14 Chaining Methods](../../../md/JS_S11.md#14-chaining-methods): the pipeline and the 3 notes.

## Starting point

- `script.js`: `orders` (6 objects: `id`, `amountMAD`, `status`, `city`), `MAD_TO_EUR`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `filter` → `map` → `reduce`

One chain: the total of the **paid** orders, in DH:

```
Paid total: 4320 DH
```

### Task 2 — Debug a chain

Write the same chain in euros: `filter` (paid) → `map` (to euros) → `reduce`. Inside the `map` callback, use its 3rd parameter to log, **once** (only when `i === 0`), the ids of the array that `filter` produced:

```
map received ids: 101, 103, 104, 106
Paid total: 397.44 €
```

This is the lesson's debugging tip: the `arr` parameter shows the array at that stage of the chain.

### Task 3 — A chain that ends with `join`

The paid orders from Rabat, as `#id`, in one chain:

```
Paid in Rabat: #101, #103
```

### Task 4 — `sort` inside a chain: safe or not?

1. The top 3 paid orders by amount: `filter` → `sort` (biggest first) → `slice(0, 3)` → `map` to ids. Then check the original:

```
Top 3 paid: 104, 106, 101 · orders[0] still: 101
```

2. Now put `sort` **first**: `orders.sort(…).filter(…)`. Then log `orders[0].id` again:

```
orders[0] now: 104
```

Explain in a comment why the first chain was safe and the second one changed `orders`. How would you write the second one safely?

### Task 5 — `reduce` must be last

Try to chain `.map(…)` **after** a `reduce`, inside `try { … } catch (e) { … }`:

```
TypeError: orders.map(...).reduce(...).map is not a function
```

Write in a comment why.

## Rules

- Each pipeline is **one** chain, no intermediate variables.
- Break long chains over several lines, one method per line.

## Expected result

```
Paid total: 4320 DH
map received ids: 101, 103, 104, 106
Paid total: 397.44 €
Paid in Rabat: #101, #103
Top 3 paid: 104, 106, 101 · orders[0] still: 101
orders[0] now: 104
TypeError: orders.map(...).reduce(...).map is not a function
```

## Done when

- [ ] Task 1: a 3-step chain
- [ ] Task 2: the `arr` parameter used to debug
- [ ] Task 3: a chain ending with `join`
- [ ] Task 4: safe vs unsafe `sort`, and the fix
- [ ] Task 5: why `reduce` ends a chain

## Bonus (optional)

The lesson says: don't chain more steps than needed on huge arrays. Rewrite Task 1 as **one** `reduce` that checks the status and adds the amount at the same time. Which version is easier to read?

## Hints

<details><summary>Task 2</summary>

`.map((order, i, arr) => { if (i === 0) console.log(…); return order.amountMAD * MAD_TO_EUR; })`: `arr` is the array `map` is working on, so the result of `filter`.

</details>

<details><summary>Task 4</summary>

`filter` returns a **new** array, so sorting it changes only that new array. `sort` called on `orders` directly changes `orders`. Use `toSorted` (S11 §25) or copy with `slice()` first.

</details>

<details><summary>Task 5</summary>

`reduce` here returns a **number**, and numbers have no `map` method.

</details>
