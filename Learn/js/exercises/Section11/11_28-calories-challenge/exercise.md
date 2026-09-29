# 11.28 — Challenge #5 (all the array methods): Rest-day calories

> **Main topic:** the idea behind Challenge #5: add a computed property with `forEach`, `find` with `includes` on an inner array, `filter` + `flatMap`, `join`, `some` / `every` with a reusable callback, `filter` with the same callback, 2 `Object.groupBy`, and `toSorted` — [JS_S11.md §28](../../../md/JS_S11.md#28-challenge-5--dog-food)
> **Also uses:** the `**` operator (S02 §7), ternaries (S02 §21), `Math.floor` (S12 §2)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A sports club checks what its athletes eat on rest days. Each athlete has a weight, the calories they eat now, and one or more coaches. Compute the recommended amount for each athlete, then answer the coaches' questions: who eats too much, too little, or just right.

**Formula:** recommended calories = `weight ** 0.75 * 70`, rounded **down**. An athlete eats "okay" when the current calories are **more than 90%** and **less than 110%** of the recommended amount.

## Revise first (10 min)

- [S11 §28 Challenge #5](../../../md/JS_S11.md#28-challenge-5--dog-food): the 10 steps and which method each one uses.

## Starting point

- `script.js`: `athletes` (5 objects: `weight` in kg, `curCalories`, `coaches`), the formula in a comment, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Add `recCalories` to each athlete

Change the objects themselves (no new array). Log them all:

```
Recommended: 60 kg → 1509, 85 kg → 1959, 72 kg → 1730, 50 kg → 1316, 95 kg → 2130
```

### Task 2 — Samira's athlete

Samira is one of the coaches of one athlete. Find that athlete, and log if they eat too much or too little:

```
Samira's athlete eats too much
```

### Task 3 — 2 arrays of coaches

`coachesTooMuch`: the coaches of all athletes who eat **more** than recommended. `coachesTooLittle`: the coaches of those who eat **less**. Each one is a flat array of names.

### Task 4 — Log the 2 arrays as sentences

```
Hamid and Nora and Samira and Karim and Leila's athletes eat too much!
Yassine and Imane's athletes eat too little!
```

### Task 5 — Anyone eating the exact amount?

```
Someone exact: true
```

### Task 6 — Is everyone eating okay?

Write the "okay" test **once**, as a named arrow function `checkEatingOkay`, and pass it to `every`:

```
Everyone okay: false
```

### Task 7 — Who is eating okay?

Reuse `checkEatingOkay`, now with `filter`:

```
Eating okay: 60 kg, 50 kg, 95 kg
```

### Task 8 — Group by portion

Groups `too-much`, `too-little` and `exact`. Log the size of each group:

```
too-much: 2 · too-little: 2 · exact: 1
```

### Task 9 — Group by number of coaches

The group names are `'1-coaches'`, `'2-coaches'`, `'3-coaches'` (built from the length of `coaches`):

```
2-coaches: 1 · 1-coaches: 3 · 3-coaches: 1
```

### Task 10 — Sorted by recommended calories, without mutating

```
Sorted: 50 kg (1316), 60 kg (1509), 72 kg (1730), 85 kg (1959), 95 kg (2130)
Original order: 60, 85, 72, 50, 95
```

## Rules

- No loops: array methods and `Object.groupBy` only.
- Only Task 1 changes the athlete objects. The **order** of `athletes` never changes.
- The okay test is written once (Task 6) and reused (Task 7).

## Expected result

```
Recommended: 60 kg → 1509, 85 kg → 1959, 72 kg → 1730, 50 kg → 1316, 95 kg → 2130
Samira's athlete eats too much
Hamid and Nora and Samira and Karim and Leila's athletes eat too much!
Yassine and Imane's athletes eat too little!
Someone exact: true
Everyone okay: false
Eating okay: 60 kg, 50 kg, 95 kg
too-much: 2 · too-little: 2 · exact: 1
2-coaches: 1 · 1-coaches: 3 · 3-coaches: 1
Sorted: 50 kg (1316), 60 kg (1509), 72 kg (1730), 85 kg (1959), 95 kg (2130)
Original order: 60, 85, 72, 50, 95
```

## Done when

- [ ] Task 1: `forEach` adds `recCalories`
- [ ] Task 2: `find` with `includes` on `coaches`
- [ ] Tasks 3–4: `filter` + `flatMap`, then `join(' and ')`
- [ ] Task 5: `some`
- [ ] Tasks 6–7: one named callback used by `every` and `filter`
- [ ] Tasks 8–9: 2 `Object.groupBy`
- [ ] Task 10: `toSorted`, original order kept

## Bonus (optional)

1. The average recommended calories of the club: `Average recommended: 1728.8` (one `reduce`, then divide).
2. `'1-coaches'` reads badly. Change the Task 9 callback so a single coach gives `'1-coach'`.

## Hints

<details><summary>Task 1</summary>

Why `forEach` and not `map`? `map` would build a new array; here we only add a property to objects that already exist.

</details>

<details><summary>Task 3</summary>

`filter` keeps the right athletes, then `flatMap` turns their `coaches` arrays into one flat list of names.

</details>

<details><summary>Task 8</summary>

The callback returns one of 3 strings: 2 comparisons (more than, less than), and the last case is "equal". To log the sizes, `Object.entries` on the result gives `[name, group]` pairs.

</details>
