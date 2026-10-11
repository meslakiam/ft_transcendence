# 11.01 TS — Let the Compiler Sort the Methods: Clinic waiting room, typed

> **TS part of:** [11.01 — Simple Array Methods](../exercise.md) (the same queue and evening list; do the JS part first)
> **Main topic:** a `Readonly<string[]>` only has the methods that **don't** change the array: `slice`, `concat` and `join` work, `splice`, `reverse` and `push` are compile errors, so the type answers "which ones mutate?" for you; and a return type can't say whether you get a new array or the same one — [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones), [TS_S06.md §5](../../../../../ts/md/TS_S06.md#5-readonly)
> **Also uses:** array types (TS_S02 §6), inference (TS_S02 §3), spread (TS_S05 §5)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You manage the clinic's waiting room again, and this time a type protects the list that must never change. The evening list becomes a `Readonly<string[]>`: reading it, copying it and joining it are fine, but every method that would change it disappears from its type. You use that to answer the JS part's last question with the compiler instead of your memory. You also find what types don't say: `reverse` returns a `string[]`, exactly like `slice`, even though one is the same array and the other a new one. You train using readonly arrays to stop accidental changes.

## Revise first (10 min)

- [TS_S10 §15 `Readonly<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S06 §5 `readonly`](../../../../../ts/md/TS_S06.md#5-readonly): what it blocks.
- [JS S11 §1 Simple Array Methods](../../../../md/JS_S11.md#1-simple-array-methods).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `queue` and `evening` of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the clinic page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_01-simple-array-methods/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `slice`: read parts, change nothing

Like the JS part (every array joined with `', '`). Hover over `queue.slice(0, 3)`:

```
Next 3: Amina, Omar, Lina
From the 3rd: Lina, Karim, Sara, Yassine
Last 2: Sara, Yassine
Without first and last: Omar, Lina, Karim, Sara
queue still: 6
```

### Task 2 — `splice`: change the queue

Like the JS part, and hover over the value `splice` returns:

```
Left the queue: Omar, Lina · queue: Amina, Karim, Sara, Yassine
Removed last: Yassine · queue: Amina, Karim, Sara
```

### Task 3 — `concat`, with a protected list

1. The evening list is fixed for the day: give `evening` the type `Readonly<string[]>`. Write `evening.push('Ilyas');` once: write the error.
2. Like the JS part, join the 2 lists with `concat` (it accepts the readonly list), and write the spread version in a comment:

```
All day: Amina, Karim, Sara, Nora, Adam, Hind
```

### Task 4 — `reverse`, without touching the queue

1. Write `evening.reverse();` once: write the error.
2. Like the JS part, reverse a `slice` copy of the queue:

```
Reversed copy: Sara, Karim, Amina · queue: Amina, Karim, Sara
```

3. In your line `queue.slice().reverse()`, hover over `slice`, then over `reverse`: both return a `string[]`. Can a return type tell you that `reverse` gives back the **same** array?

### Task 5 — `join`

```
Amina → Karim → Sara → Nora → Adam → Hind
```

### Task 6 — Which ones mutate? Ask TypeScript

Create `const frozen: Readonly<string[]> = [...queue];` and call each of the 5 methods of this exercise on it once. Write which ones compile, and the error of the others. Then fill the 2 groups of the JS part (**mutates** / **returns something new**) from what you saw. Remove the test calls.

## Rules

- No `any`, no `as`.
- The tasks run in order, each on the queue as the previous ones left it. Task 1: `slice` only.
- `evening` is `Readonly<string[]>`; the original `queue` never gets reversed.

## Expected result

`tsc` prints nothing. **Console:**

```
Next 3: Amina, Omar, Lina
From the 3rd: Lina, Karim, Sara, Yassine
Last 2: Sara, Yassine
Without first and last: Omar, Lina, Karim, Sara
queue still: 6
Left the queue: Omar, Lina · queue: Amina, Karim, Sara, Yassine
Removed last: Yassine · queue: Amina, Karim, Sara
All day: Amina, Karim, Sara, Nora, Adam, Hind
Reversed copy: Sara, Karim, Amina · queue: Amina, Karim, Sara
Amina → Karim → Sara → Nora → Adam → Hind
```

## Done when

- [ ] Task 1: 4 slices, and their type
- [ ] Task 2: 2 splices, and what `splice` returns
- [ ] Task 3: a readonly evening list, the `push` error, `concat`
- [ ] Task 4: the `reverse` error, a reversed copy, and what return types don't say
- [ ] Task 5: `join` with arrows
- [ ] Task 6: the 2 groups, found by the compiler
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, insert `'Rania'` at index 1 with `splice(1, 0, 'Rania')`. Then try `splice(1, 0, 42)`: write the error. Which type decides what you may insert?

## Hints

<details><summary>Task 3</summary>

`Readonly<string[]>` is a `readonly string[]`: the same array, but its type has no method that changes it. `concat` doesn't change the arrays it gets, so a readonly list is a fine argument.

</details>

<details><summary>Task 4</summary>

`reverse` reverses the array **in place** and returns that same array; `slice` returns a new one. Both are `string[]`: a type describes what a value looks like, not whether it's a new object (like the copies of 08.12).

</details>

<details><summary>Task 6</summary>

The methods that are missing from `readonly string[]` are exactly the ones that change the array. The error for `splice` even suggests the method you probably meant.

</details>
