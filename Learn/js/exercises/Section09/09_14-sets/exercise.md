# 09.14 — Sets: Unique visitors

> **Main topic:** `Set`: a collection of **unique** values with no index: `new Set(iterable)`, `size`, `has`, `add`, `delete`, looping with `for-of`, and removing duplicates from an array with `[...new Set(arr)]` — [JS_S09.md §14](../../../md/JS_S09.md#14-sets)
> **Also uses:** spread (S09 §3), `for-of` (S09 §9), `join` (S11 §1)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A blog logs one entry per page visit, so the same user appears many times. The owner wants the **unique** visitors, the unique hashtags, and a few quick checks. A `Set` does all of it in one line each. You also find out what a Set can't do (indexes), and how it decides that 2 values are "the same".

## Revise first (10 min)

- [S09 §14 Sets](../../../md/JS_S09.md#14-sets): all the methods, "no indexes", and the main use case.

## Starting point

- `script.js`: `visits` (one name per visit), `hashtags`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Create a Set

Create `visitors` from `visits`. Log the number of visits and of unique visitors, then check 2 names with `has`:

```
Visits: 7 · unique visitors: 4
Lina visited: true · Sara visited: false
```

Why is it `size` and not `length`?

### Task 2 — Add and delete

Sara visits the blog: `add` her **twice** (to see what happens). Omar deletes his account: `delete` him. Log the size:

```
After changes: 4
```

### Task 3 — Loop over a Set

```
Visitor: nadia
Visitor: lina
Visitor: karim
Visitor: sara
```

Then log `visitors[0]`, and write in a comment why a Set has no indexes, and why you rarely need one.

```
visitors[0]: undefined
```

### Task 4 — Remove duplicates

1. The unique hashtags as an **array**, in one expression, joined:

```
Tags: #js, #css, #dom
```

2. How many **different** letters are in `'mississippi'`? One expression:

```
Different letters in "mississippi": 4
```

### Task 5 — How a Set compares values

1. `new Set([{ id: 1 }, { id: 1 }]).size`
2. `const a = { id: 1 };` then `new Set([a, a]).size`

```
Two equal objects: 2 · same object twice: 1
```

Explain in a comment, with the word **reference**.

## Rules

- No loops to remove duplicates or count unique values: Sets do it.
- Tasks 1, 4 and 5: one expression per result.

## Expected result

```
Visits: 7 · unique visitors: 4
Lina visited: true · Sara visited: false
After changes: 4
Visitor: nadia
Visitor: lina
Visitor: karim
Visitor: sara
visitors[0]: undefined
Tags: #js, #css, #dom
Different letters in "mississippi": 4
Two equal objects: 2 · same object twice: 1
```

## Done when

- [ ] Task 1: `size` and `has`
- [ ] Task 2: `add` twice, `delete`
- [ ] Task 3: `for-of` over a Set, and why there are no indexes
- [ ] Task 4: 2 one-line dedupes
- [ ] Task 5: equal objects vs the same object

## Bonus (optional)

Count how many times each **unique** visitor came, using the Set for the names and a loop over `visits` for the counts: `nadia: 3, omar: 2, lina: 1, karim: 1`. Which structure from the next lessons would store `name → count` best?

## Hints

<details><summary>Task 1</summary>

`size` is a property of Sets (and Maps). Arrays have `length`.

</details>

<details><summary>Task 3</summary>

A Set answers "is this value in it?" (`has`), not "what's at position 2?". The order you see is the order values were first added.

</details>

<details><summary>Task 4</summary>

`[...new Set(hashtags)]`: the Set removes duplicates, the spread turns it back into an array. `new Set('mississippi')` works because a string is iterable.

</details>

<details><summary>Task 5</summary>

For objects, a Set compares **references**, like `===`: 2 object literals are 2 different objects.

</details>
