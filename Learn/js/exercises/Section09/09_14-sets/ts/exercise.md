# 09.14 TS — `Set<T>`: Unique visitors, typed

> **TS part of:** [09.14 — Sets](../exercise.md) (the same visits and hashtags; do the JS part first)
> **Main topic:** `Set` is a generic class, like `LinkedList<T>`: `new Set(visits)` infers `Set<string>` from the array, an empty `new Set()` is a `Set<unknown>` unless you set `T` yourself, `add` only accepts `T`, and the JS part's `visitors[0]` is a compile error — [TS_S08.md §9](../../../../../ts/md/TS_S08.md#9-generic-classes--interfaces), [TS_S09.md §4](../../../../../ts/md/TS_S09.md#creating-a-list)
> **Also uses:** generic inference (TS_S08 §5), template literal types (TS_S10 §11), spread (TS_S05 §5)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You count the blog's unique visitors again, and look at the `Set`s through their types. TypeScript reads the type of the values from what you pass to `new Set(…)`, and refuses a visitor that isn't a string. A `Set` you create empty needs its type at `new`, exactly like the linked list of TS Section 9. The 2 "Set traps" of the JS part behave differently: `visitors[0]` doesn't compile anymore, but 2 equal objects still look the same to the types. You train reading and setting the `<T>` of a built-in generic class.

## Revise first (10 min)

- [TS_S08 §9 Generic Classes](../../../../../ts/md/TS_S08.md#9-generic-classes--interfaces) and [§5 Inference](../../../../../ts/md/TS_S08.md#5-generic-functions--inference).
- [TS_S09 §4 Creating a list](../../../../../ts/md/TS_S09.md#creating-a-list): `new LinkedList()` without `<…>` is a `LinkedList<unknown>`.
- [TS_S10 §11 Template literal types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types).
- [JS S09 §14 Sets](../../../../md/JS_S09.md#14-sets).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `visits` and `hashtags` of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the visitors page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_14-sets/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Create a Set

1. Create `visitors` from `visits`, like the JS part. Hover over it: where did TypeScript get the type of the values from?
2. Write `visitors.length` once: write the error.

```
Visits: 7 · unique visitors: 4
Lina visited: true · Sara visited: false
```

### Task 2 — Add and delete

1. Like the JS part: `add` Sara twice, `delete` Omar.

```
After changes: 4
```

2. Write `visitors.add(42);` once: write the error. Hover over `add` and `delete`: what does each one return? (That's why `visitors.add('sara').add('sara')` works.)
3. The blog also keeps a list of blocked bots, empty at first: `const blocked = new Set();`. Hover over it. Add `'spam-bot'`, then `42`: both compile. Set the type at `new` so only strings are allowed, and remove the `42`.

### Task 3 — Loop over a Set

1. Like the JS part, log every visitor with `for-of`, and hover over the loop variable:

```
Visitor: nadia
Visitor: lina
Visitor: karim
Visitor: sara
```

2. Write `console.log(visitors[0]);` once: write the error. What did the JS part log for this line? Remove it.

### Task 4 — Remove duplicates

1. A hashtag always starts with `#`: create a template literal type `Hashtag` for that, and give `hashtags` the type `Hashtag[]`. Write one tag without `#` once: write the error.
2. The unique tags as an array, in one expression. Hover over it:

```
Tags: #js, #css, #dom
```

3. The different letters of `'mississippi'`, in one expression:

```
Different letters in "mississippi": 4
```

### Task 5 — How a Set compares values

Like the JS part:

```
Two equal objects: 2 · same object twice: 1
```

Hover over `new Set([{ id: 1 }, { id: 1 }])`. Answer in a comment, with the word **reference**: can a type tell 2 equal objects from the same object twice?

## Rules

- No `any`, no `as`.
- Every `Set` has a known value type: inferred from what you pass, or set at `new`.
- No loops to remove duplicates or count unique values: Sets do it.

## Expected result

`tsc` prints nothing. **Console:**

```
Visits: 7 · unique visitors: 4
Lina visited: true · Sara visited: false
After changes: 4
Visitor: nadia
Visitor: lina
Visitor: karim
Visitor: sara
Tags: #js, #css, #dom
Different letters in "mississippi": 4
Two equal objects: 2 · same object twice: 1
```

The JS part's `visitors[0]: undefined` line is gone: that line doesn't compile.

## Done when

- [ ] Task 1: the inferred `Set<string>`, the `length` error
- [ ] Task 2: `add` & `delete`, the `42` error, the return types, a typed empty `Set`
- [ ] Task 3: the loop variable's type, the `[0]` error
- [ ] Task 4: `Hashtag`, its error, 2 one-line dedupes
- [ ] Task 5: equal objects vs the same object, and why the type can't tell
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, count how many times each unique visitor came: `nadia: 3, omar: 2, lina: 1, karim: 1`. Store the counts in a `Record<string, number>` for now, filled in a loop over `visits` (the next exercise does it with a `Map`).

## Hints

<details><summary>Task 1</summary>

For `new Set(visits)`, TypeScript infers `T` from the argument, like a generic function infers its placeholder from what you pass ([TS_S08 §5](../../../../../ts/md/TS_S08.md#5-generic-functions--inference)). `size` is the property that exists on a `Set`.

</details>

<details><summary>Task 2</summary>

`new Set()` gets no values, so there's nothing to infer `T` from: it's `unknown`, and `unknown` accepts anything. `new Set<string>()` sets it, like `new LinkedList<number>()`.

</details>

<details><summary>Task 4</summary>

`` type Hashtag = `#${string}`; ``: a `#`, then any string. The spread of a `Set<Hashtag>` gives a `Hashtag[]`.

</details>

<details><summary>Task 5</summary>

Both objects have the type `{ id: number }`: a type describes a shape, and both have the same shape. Whether 2 values are the same object is only known when the code runs.

</details>
