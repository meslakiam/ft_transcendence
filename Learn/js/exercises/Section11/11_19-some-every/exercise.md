# 11.19 — `some` and `every`: Exam results

> **Main topic:** `some` (is there **at least one** element that passes the test?) and `every` (do **all** elements pass?), both return a boolean; `includes` checks a value, `some` checks a condition; reusable test callbacks — [JS_S11.md §19](../../../md/JS_S11.md#19-some-and-every)
> **Also uses:** `filter` (S11 §10), `forEach` (S11 §3), ternary (S02 §21)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A teacher asks yes/no questions about the exam results: did anyone get 17? Did anyone fail? Did everybody pass? Did each student pass every subject? Each question is one `some` or `every`. You also find a surprise: what these 2 methods answer for an **empty** array.

## Revise first (10 min)

- [S11 §19 some and every](../../../md/JS_S11.md#19-some-and-every): `includes` vs `some`, `every`, and the reusable `deposit` callback.

## Starting point

- `script.js`: `scores` (one exam), `students` (3 students, 3 scores each), `PASS` (10), `EXCELLENT` (18), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `includes` vs `some`

```
includes 17: true · some === 17: true
Someone failed: true
```

The 2nd line needs a **condition** (under `PASS`): why can't `includes` do it?

### Task 2 — `every`

```
Everyone passed: false
```

### Task 3 — One callback, 3 methods

Write `const passed = score => score >= PASS;` and use it by name with `some`, `every` and `filter`:

```
some: true · every: false · Passed: 4 of 6
```

### Task 4 — Per student

Loop over `students` (`forEach`). For each one: did they pass **all** their scores (`every`)? Do they have **at least one** excellent score (`some`)?

```
Sara: all passed ✅ · excellent: no
Omar: all passed ❌ · excellent: no
Lina: all passed ✅ · excellent: yes
```

### Task 5 — The whole class

Combine the 2 methods on the array of students (a callback that itself uses `every` / `some` on each student's scores):

```
Whole class passed everything: false · someone excellent: true
```

### Task 6 — Empty arrays

A new student has no scores yet: `[]`. Log `some(passed)` and `every(passed)` on it:

```
Empty: some → false · every → true
```

`every` says `true` for an empty list! Write in a comment why that's logical ("no element fails the test"), and why it can be a trap: which student would be marked "all passed" by mistake?

## Rules

- Every yes/no answer comes from `some`, `every` or `includes`: no loops with flags.
- Task 3: the same `passed` callback in the 3 methods.

## Expected result

```
includes 17: true · some === 17: true
Someone failed: true
Everyone passed: false
some: true · every: false · Passed: 4 of 6
Sara: all passed ✅ · excellent: no
Omar: all passed ❌ · excellent: no
Lina: all passed ✅ · excellent: yes
Whole class passed everything: false · someone excellent: true
Empty: some → false · every → true
```

## Done when

- [ ] Task 1: `includes` vs `some`
- [ ] Task 2: `every`
- [ ] Task 3: one reusable callback
- [ ] Task 4: `every` and `some` per student
- [ ] Task 5: nested `every` / `some`
- [ ] Task 6: empty arrays, and the trap

## Bonus (optional)

Fix the Task 6 trap: write `allPassedSafe(scores)` that returns `false` for an empty list, and `every` otherwise, in one expression with `&&`.

## Hints

<details><summary>Task 1</summary>

`includes` compares with one exact value (`===`). "Under 10" is a condition, so it needs a callback: `some`.

</details>

<details><summary>Task 5</summary>

`students.every(s => s.scores.every(passed))`: the outer `every` asks about students, the inner one about scores.

</details>

<details><summary>Task 6</summary>

`every` looks for one element that fails. In an empty list there is none, so the answer is `true`. A student with no scores would look "all passed".

</details>
