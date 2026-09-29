# 11.01 — Simple Array Methods: Clinic waiting room

> **Main topic:** `slice` (read a part, new array), `splice` (remove from the array, mutates, returns what it removed), `reverse` (mutates), `concat` (new array), `join` (string) — [JS_S11.md §1](../../../md/JS_S11.md#1-simple-array-methods)
> **Also uses:** `const` arrays can change (S03 §8), spread (S09 §3)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A clinic manages its waiting room with an array of names in order. The screen shows parts of the queue, some patients leave, the evening list joins the morning one, and the doctor wants the list backwards. You learn which methods **read** the queue and which **change** it, because changing it by mistake means losing patients.

## Revise first (10 min)

- [S11 §1 Simple Array Methods](../../../md/JS_S11.md#1-simple-array-methods): every example and its comment ("does NOT mutate", "MUTATES").

## Starting point

- `script.js`: `queue` (6 morning patients) and `evening` (3), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

Log every array with `join(', ')`.

## Tasks

### Task 1 — `slice`: read parts, change nothing

```
Next 3: Amina, Omar, Lina
From the 3rd: Lina, Karim, Sara, Yassine
Last 2: Sara, Yassine
Without first and last: Omar, Lina, Karim, Sara
queue still: 6
```

Use a negative index for the last 2, and for "without first and last".

### Task 2 — `splice`: change the queue

1. Omar and Lina (index 1, 2 people) leave. Remove them with `splice`, and **use its return value**:

```
Left the queue: Omar, Lina · queue: Amina, Karim, Sara, Yassine
```

2. The last patient leaves. Remove with a negative index:

```
Removed last: Yassine · queue: Amina, Karim, Sara
```

### Task 3 — `concat`

The evening list joins the rest of the morning queue, in a new array:

```
All day: Amina, Karim, Sara, Nora, Adam, Hind
```

Write the same with spread, in a comment.

### Task 4 — `reverse`, without touching the queue

The doctor wants the queue backwards on her screen, but the real queue must stay in order. Make a copy first (with `slice`), then reverse the copy:

```
Reversed copy: Sara, Karim, Amina · queue: Amina, Karim, Sara
```

### Task 5 — `join`

The hallway screen shows the whole day with arrows:

```
Amina → Karim → Sara → Nora → Adam → Hind
```

### Task 6 — Which ones mutate?

In a comment, list the 5 methods of this exercise in 2 groups: **mutates the array** / **returns something new**. For each, write what it returns.

## Rules

- Don't change the order of the tasks: each one works on the queue as the previous tasks left it.
- Task 1: `slice` only, the queue must still have 6 patients after it.
- Task 4: the original `queue` never gets reversed.

## Expected result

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

- [ ] Task 1: 4 slices, the queue unchanged
- [ ] Task 2: 2 splices with their return values
- [ ] Task 3: `concat`, and the spread version
- [ ] Task 4: a reversed copy
- [ ] Task 5: `join` with arrows
- [ ] Task 6: the 2 groups

## Bonus (optional)

A patient with an emergency arrives: insert `'Rania'` at index 1 with `splice` (start 1, delete 0, then the new item). Look up this third argument of `splice` on MDN.

## Hints

<details><summary>Task 1</summary>

`slice(start, end)`: `end` is not included. `slice(1, -1)` stops one before the last.

</details>

<details><summary>Task 2</summary>

`splice(start, deleteCount)` returns an **array** of the removed elements.

</details>

<details><summary>Task 4</summary>

`queue.slice()` with no arguments is a shallow copy, like `[...queue]`.

</details>
