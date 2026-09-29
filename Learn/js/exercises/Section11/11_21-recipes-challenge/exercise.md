# 11.21 — Challenge #4 (`find`, `flatMap`, `some`, `every`): Moroccan recipes

> **Main topic:** the idea behind Challenge #4: questions on an array of objects that each hold an array: `find` one object, `flatMap` all the inner arrays, a Set for unique values, `filter` + `flatMap` + `filter` chains, and `some` / `every` checks — [JS_S11.md §21](../../../md/JS_S11.md#21-challenge-4--dog-breeds)
> **Also uses:** `includes` (S03 §9), Sets and spread (S09 §3, §14), `Math.max` (S12 §2)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A cooking app stores 6 Moroccan recipes, each with a cook time and a list of ingredients. It answers the same kind of questions as the dog-breeds challenge: one recipe's cook time, the first recipe with 2 given ingredients, all the ingredients, the unique ones, what goes with onion, and 2 yes/no checks.

## Revise first (10 min)

- [S11 §21 Challenge #4](../../../md/JS_S11.md#21-challenge-4--dog-breeds): the 7 steps and the bonus.

## Starting point

- `script.js`: `recipes` (6 objects: `name`, `cookTime` in minutes, `ingredients`) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — One recipe's cook time

```
Harira cooks in 60 min
```

### Task 2 — The first recipe with lamb **and** onion

```
First with lamb and onion: Tajine
```

### Task 3 — All the ingredients

One array with every ingredient of every recipe (duplicates included). Log how many:

```
All ingredients: 22
```

### Task 4 — Unique ingredients

```
Unique (14): lamb, prunes, onion, almonds, semolina, carrot, lentils, tomato, chickpeas, eggplant, garlic, flour, butter, chicken
```

### Task 5 — What goes with onion?

The other ingredients of the recipes that use onion, each once, without onion itself. One expression (a Set around a chain):

```
Goes with onion: lamb, prunes, almonds, semolina, carrot, lentils, tomato, chickpeas, chicken, flour
```

### Task 6 — Every recipe takes more than 20 minutes?

```
All over 20 min: true
```

### Task 7 — Is some recipe "complex" (4 ingredients or more)?

```
Some complex (4+ ingredients): true
```

## Rules

- No loops: array methods, Sets and spread only.
- Each task is one expression (you can break a chain over several lines).

## Expected result

```
Harira cooks in 60 min
First with lamb and onion: Tajine
All ingredients: 22
Unique (14): lamb, prunes, onion, almonds, semolina, carrot, lentils, tomato, chickpeas, eggplant, garlic, flour, butter, chicken
Goes with onion: lamb, prunes, almonds, semolina, carrot, lentils, tomato, chickpeas, chicken, flour
All over 20 min: true
Some complex (4+ ingredients): true
```

## Done when

- [ ] Task 1: `find` + a property
- [ ] Task 2: `find` with 2 `includes`
- [ ] Task 3: `flatMap`
- [ ] Task 4: unique values with a Set
- [ ] Task 5: `filter` → `flatMap` → `filter` inside a Set
- [ ] Task 6: `every`
- [ ] Task 7: `some`

## Bonus (optional)

The longest cook time among the recipes that use almonds: `Longest with almonds: 150 min` (`filter` → `map` → `Math.max` with spread).

## Hints

<details><summary>Task 2</summary>

The test checks the recipe's `ingredients` array twice: `includes('lamb') && includes('onion')`.

</details>

<details><summary>Task 5</summary>

The shape of `swimmingAdjacent` in [§21](../../../md/JS_S11.md#21-challenge-4--dog-breeds): keep the onion recipes, take all their ingredients, remove `'onion'`, then a Set and a spread.

</details>
