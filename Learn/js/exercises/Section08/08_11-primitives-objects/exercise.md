# 08.11 — Memory: Primitives vs Objects: Price tags & product records

> **Main topic:** the memory lifecycle, primitives stored as values in the call stack, objects stored in the heap and reached through a **reference**, and what that means for copies, comparisons, function arguments and `const` — [JS_S08.md §11](../../../md/JS_S08.md#11-memory-primitives-vs-objects)
> **Also uses:** passing arguments (S10 §2), functions (S03 §3), `&&` (S02 §17)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A shop changes prices all day. When it copies a **price** (a number), the copy is independent. When it copies a **product** (an object), both variables point to the same product, and one change shows up in both. You prove it, draw the memory like the lecture does, compare objects correctly, and see how functions receive their arguments.

## Revise first (10 min)

- [S08 §11 Memory: Primitives vs Objects](../../../md/JS_S08.md#11-memory-primitives-vs-objects): the lifecycle, the table, the 2 examples, and "why `const` objects can be mutated".
- [S10 §2 Passing Arguments](../../../md/JS_S10.md#2-passing-arguments-value-vs-reference).

## Starting point

- `script.js`: `'use strict';` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Primitives: copy the value

`let price = 120;`, then `let oldPrice = price;`, then change `price` to `99`. Log both:

```
price: 99, oldPrice: 120
```

### Task 2 — Objects: copy the reference

`const lamp = { name: 'Copper lamp', price: 450 };`, then `const featured = lamp;`, then change `featured.price` to `399`. Log both prices and whether they are the same object (`===`):

```
lamp: 399, featured: 399, same object: true
```

Write in a comment: how many lamp objects exist in memory?

### Task 3 — Draw the memory

In a comment, draw the call stack and the heap after Tasks 1 and 2, like the lecture: each identifier points to an address in the stack, and the stack holds either a **value** or the **address** of an object in the heap. Invent the addresses (`0001`, `D30F`…).

```
IDENTIFIER   CALL STACK (address: value)      HEAP (address: value)
price    →   0001: 99
oldPrice →   0002: 120
lamp     →   0003: D30F                    →   D30F: { name: 'Copper lamp', price: 399 }
featured →   …
```

### Task 4 — Comparing objects

1. Create `lampCopy`, a **new** object literal with the same name and price as `lamp` now (`'Copper lamp'`, `399`). Log `lamp === lampCopy`.
2. Write `sameProduct(a, b)`: it returns `true` when both have the same `name` **and** the same `price`.

```
lamp === lampCopy: false
same content: true
```

Write in a comment what `===` really compares for objects.

### Task 5 — Functions get copies too

1. `discountPrice(p)` sets `p` to 90% of itself and returns it. Call it with `let rugPrice = 1000;` **without** storing the result, and log `rugPrice`.
2. `discountProduct(item)` sets `item.price` to 90% of itself and returns the item. Call it with `const rug = { name: 'Berber rug', price: 1000 };` without storing the result, and log `rug.price`.

```
rugPrice after discountPrice: 1000
rug.price after discountProduct: 900
```

Explain the difference in a comment: what was copied into the parameter each time?

### Task 6 — `const` and objects

1. Change `lamp.price` to `350` (it works). Then write `lamp = { name: 'New lamp', price: 200 };`, run, and write the error in a comment. Comment the line out.
2. In your drawing from Task 3: which part does `const` freeze, the stack cell or the heap object?
3. Write in a comment what happens to the memory of `discountPrice`'s `p` after the function returns, and to the object `rug` points to.

## Rules

- Every `true` / `false` comes from a comparison.
- Don't store the return values in Task 5: the point is what happens to the **original**.
- The final file runs with no red error.

## Expected result

```
price: 99, oldPrice: 120
lamp: 399, featured: 399, same object: true
lamp === lampCopy: false
same content: true
rugPrice after discountPrice: 1000
rug.price after discountProduct: 900
```

The Task 6 error: `TypeError: Assignment to constant variable.`

## Done when

- [ ] Task 1: the price copy is independent
- [ ] Task 2: the reference copy, and how many objects exist
- [ ] Task 3: the stack / heap drawing
- [ ] Task 4: `===` on objects, and `sameProduct`
- [ ] Task 5: value vs reference in parameters
- [ ] Task 6: `const` freezes the reference, and what memory is released

## Bonus (optional)

Write `discountProductSafe(item)` that returns a **discounted copy** and leaves the original untouched, using the spread operator `{ ...item }` (S09 §3). Then read the next exercise: what if the product had a nested `tags` array?

## Hints

<details><summary>Task 2</summary>

`const featured = lamp;` copies the **address** stored in the stack. Both names now lead to the same object in the heap.

</details>

<details><summary>Task 4</summary>

For objects, `===` compares the references (the addresses), not the content. 2 object literals are always 2 different objects.

</details>

<details><summary>Task 5</summary>

A parameter is a new local variable that gets a **copy** of the argument. For a number, that's a copy of the value. For an object, that's a copy of the reference: same object in the heap ([S10 §2](../../../md/JS_S10.md#2-passing-arguments-value-vs-reference)).

</details>

<details><summary>Task 6</summary>

`const` protects the stack cell (the reference can't change), not the object in the heap. When a function returns, its execution context is removed from the stack with its primitives; an object stays in the heap while something still references it ([S08 §11](../../../md/JS_S08.md#11-memory-primitives-vs-objects), the last line).

</details>
