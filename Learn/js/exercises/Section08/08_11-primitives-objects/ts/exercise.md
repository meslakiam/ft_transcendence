# 08.11 TS — References and `readonly`: Price tags & product records, typed

> **TS part of:** [08.11 — Memory: Primitives vs Objects](../exercise.md) (the same prices and products; do the JS part first)
> **Main topic:** types don't change how memory works (a `Product` is still shared through its reference), but `Readonly<Product>` lets a function **promise** not to change the object it receives; and `readonly` protects one **reference**, not the object in the heap — [TS_S06.md §5](../../../../../ts/md/TS_S06.md#5-readonly), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)
> **Also uses:** object type aliases (TS_S02 §9), return types (TS_S02 §10), object spread (TS_S05 §5), `const` (TS_S05 §2), primitives vs objects (JS S08 §11)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You copy prices and products again, now with a `Product` type. First you check that the type changes nothing in memory: 2 variables still share 1 object. Then you use TypeScript where it helps with references: a function that takes a `Readonly<Product>` can't change the caller's object, so it must return a copy. Last, you find the limit of `readonly`: it's a promise about **one** variable, and another reference to the same object can still change it. You train choosing function types that say whether an object will be changed.

## Revise first (10 min)

- [JS S08 §11 Memory: Primitives vs Objects](../../../../md/JS_S08.md#11-memory-primitives-vs-objects).
- [TS_S06 §5 `readonly`](../../../../../ts/md/TS_S06.md#5-readonly): "only checked by TypeScript", and why `push` still works.
- [TS_S10 §15 `Readonly<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S05 §5 Spreading an object](../../../../../ts/md/TS_S05.md#spreading-an-object).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_11-primitives-objects/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Primitives: copy the value

Like the JS part: `let price = 120;`, `let oldPrice = price;`, then `price = 99;`:

```
price: 99, oldPrice: 120
```

### Task 2 — Objects: copy the reference

Create `type Product = { name: string; price: number };`, then `const lamp: Product`, `const featured = lamp;`, and change `featured.price` to `399`, like the JS part. Hover over `featured`:

```
lamp: 399, featured: 399, same object: true
```

Answer: how many lamp objects exist in memory? Did giving them a type change that?

### Task 3 — Draw the memory

The stack and heap drawing of the JS part, in a comment. Add one line under it: where are the **types** in this drawing? (Look at `dist/app.js`.)

### Task 4 — Comparing objects

`lampCopy: Product` (a new literal with the same name and price), and `sameProduct(a: Product, b: Product): boolean`:

```
lamp === lampCopy: false
same content: true
```

### Task 5 — Functions get copies too

1. `discountPrice(p: number): number` and `discountProduct(item: Product): Product`, like the JS part, called **without** storing the result:

```
rugPrice after discountPrice: 1000
rug.price after discountProduct: 900
```

2. Answer in a comment: what in the **type** of `discountProduct` tells the caller that it changes the object? (Hover over it.)
3. Write `discountProductSafe(item: Readonly<Product>): Product`. First try `item.price = item.price * 0.9;` inside it: write the error. Then return a **new** object with the spread operator. Call it on `rug`, store the result in `copy`, and log:

```
rug.price after discountProductSafe: 900 · copy: 810
```

### Task 6 — `const`, `readonly`, and references

1. Write `lamp = { name: 'New lamp', price: 200 };`: write the error. Delete it.
2. Create `const frozen: Readonly<Product> = lamp;`. Write `frozen.price = 350;`: write the error. Delete it.
3. Now write `lamp.price = 350;` (allowed) and log `frozen.price`:

```
frozen.price after lamp.price = 350: 350
```

4. Answer in a comment: `frozen` is readonly, and its price still changed. What does `readonly` protect: the object in the heap, or something else? Which part of your drawing does `const` protect?

## Rules

- Every `true` / `false` comes from a comparison. Every function has typed parameters and a return type.
- Don't store the return values in Task 5.1: the point is what happens to the **original**.
- No `any`. The final file compiles, the error tests are deleted.

## Expected result

`tsc` prints nothing. **Console:**

```
price: 99, oldPrice: 120
lamp: 399, featured: 399, same object: true
lamp === lampCopy: false
same content: true
rugPrice after discountPrice: 1000
rug.price after discountProduct: 900
rug.price after discountProductSafe: 900 · copy: 810
frozen.price after lamp.price = 350: 350
```

## Done when

- [ ] Task 1: the price copy is independent
- [ ] Task 2: `Product`, the shared reference, and "did the type change that?"
- [ ] Task 3: the drawing, and where the types are
- [ ] Task 4: `===` on objects, and `sameProduct`
- [ ] Task 5: value vs reference, what the type of `discountProduct` hides, and the `Readonly` safe version
- [ ] Task 6: `TS2588`, `TS2540`, and what `readonly` really protects
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Try the other direction: `const editable: Product = frozen;`. Does `tsc` accept it? Change `editable.name`, then log `frozen.name`. What does this tell you about trusting `readonly` in a big project?

## Hints

<details><summary>Task 2</summary>

`featured` gets the type `Product`, like `lamp`: types describe the shape, they don't create or copy objects. After `tsc`, the types are gone ([TS_S01 §3](../../../../../ts/md/TS_S01.md#compiling-a-file)).

</details>

<details><summary>Task 5</summary>

`(item: Product) => Product` says nothing about changing `item`: the same type fits a function that changes it and one that doesn't. `Readonly<Product>` makes every property readonly for that parameter ([TS_S10 §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)): `{ ...item, price: item.price * 0.9 }` builds a new object instead ([TS_S05 §5](../../../../../ts/md/TS_S05.md#spreading-an-object)).

</details>

<details><summary>Task 6</summary>

`readonly` is checked for the variable you write through: `frozen.price = …` is refused, `lamp.price = …` is not, and both lead to the same object in the heap. Like `private`, `readonly` is only checked by TypeScript ([TS_S06 §5](../../../../../ts/md/TS_S06.md#5-readonly), the last point).

</details>
