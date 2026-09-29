# 03.04 — Arrow Functions: Recipe scaler

> **Main topic:** arrow functions in all their forms: 0, 1 or 2+ parameters, implicit return, and `{ }` with an explicit `return` — [JS_S03.md §4](../../../md/JS_S03.md#4-arrow-functions)
> **Also uses:** function expressions (S03 §3), functions calling functions (S03 §5), template literals (S02 §10)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

A recipe app turns a pancake recipe for 2 people into a recipe for 6. You write one arrow function for each form in the lesson's table, convert old function expressions into arrows, and fix the 2 classic arrow bugs: `{ }` with no `return`, and 2 parameters with no `( )`. At the end, all the small arrows work together to print the scaled recipe.

## Revise first (10 min)

- [S03 §4 Arrow Functions](../../../md/JS_S03.md#4-arrow-functions): the 2 examples and the table of forms.
- [S03 §3](../../../md/JS_S03.md#3-function-declarations-vs-expressions): an arrow function is a short function **expression**.

## Starting point

- `script.js`: the recipe data (`const`), 3 old function expressions to convert (Task 2), 1 broken arrow (Task 3), 1 commented-out broken line (Task 3), and one `// TODO Task N` marker per task.
- `index.html`: a recipe card (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — One arrow per form

Write these 4 arrow functions, in the **shortest** form each one allows:

| Form | Function | Returns |
|---|---|---|
| 0 params | `welcome()` | `'Welcome to RecipeLab 🍳'` |
| 1 param | `cupsToMl(cups)` | cups × 240 |
| 2 params | `scale(qty, factor)` | qty × factor |
| multi-line | `ingredientLine(name, qty, unit, factor)` | `'<name>: <scaled qty> <unit>'`. Inside: first store the scaled quantity in a `const` (using `scale`), then return the text |

Test them:

`welcome()` → `Welcome to RecipeLab 🍳` · `cupsToMl(2)` → `480` · `scale(250, 3)` → `750` · `ingredientLine('Flour', 250, 'g', 2)` → `Flour: 500 g`

### Task 2 — Convert to arrows

Rewrite the 3 function expressions under `// TODO Task 2` as arrow functions, in the shortest form. Keep the same names. Before you change them, log these 3 calls, and check they give the same results after:

`gramsToOz(280)` → `10` · `totalTime(10, 15)` → `25` · `perPerson(12, 4)` → `3`

### Task 3 — 2 broken arrows

1. `servingsLeft(8, 3)` should return `5`. Log it: it gives `undefined`. Write why in a comment. Fix it **in 2 ways** (keep one, comment out the other).
2. Remove the `//` in front of the `splitQty` line and reload. **Nothing** runs anymore, not even Task 1. Write the error in a comment, and why the whole file stops. Fix the line. Then log `splitQty(300, 3)` → `100`.

### Task 4 — The scaled recipe

The recipe is written for `BASE_PEOPLE` (2). You cook for `PEOPLE` (6). Compute `const factor` from these 2 constants, then log the recipe using your arrows:

```
Welcome to RecipeLab 🍳
Pancakes for 6 people (×3)
Flour: 750 g
Milk: 3 cups (720 ml)
Eggs: 6 pcs
Total time: 25 min
```

- the 3 ingredient lines come from `ingredientLine`
- the milk line adds ` (<ml> ml)` from `cupsToMl` of the **scaled** cups
- the time comes from `totalTime`

Change `PEOPLE` to `4` and reload: every number must change by itself (`×2`, `500 g`, `2 cups (480 ml)`, `4 pcs`). Then set it back to `6`.

## Rules

- Only arrow functions in your code.
- Shortest form: no `{ }` and no `return` when the body is one expression; no `( )` around one single parameter.
- Only `ingredientLine` uses `{ }`.
- Never type a scaled amount (`750`, `720`…). Compute it.

## Expected result

```
Welcome to RecipeLab 🍳
480
750
Flour: 500 g
10
25
3
5
100
Welcome to RecipeLab 🍳
Pancakes for 6 people (×3)
Flour: 750 g
Milk: 3 cups (720 ml)
Eggs: 6 pcs
Total time: 25 min
```

## Done when

- [ ] Task 1: 4 arrows, one per form, in the shortest form
- [ ] Task 2: 3 expressions converted, same results
- [ ] Task 3: `servingsLeft` fixed 2 ways, `splitQty` fixed, and both "why" comments
- [ ] Task 4: the recipe, and it follows `PEOPLE`
- [ ] Rules: arrows only, `{ }` only where needed

## Bonus (optional)

Write `makeIngredient(name, qty, unit)` that **returns an object** `{ name, qty, unit }` in one line, with no `{ }` body. Try `(name, qty, unit) => { name: name, qty: qty, unit: unit }` first: you get a `SyntaxError` or `undefined`. Why? Find how to return an object from an arrow in one line (search "arrow function return object literal" on MDN).

## Hints

<details><summary>Task 1</summary>

`const cupsToMl = cups => cups * 240;` is already the shortest form for 1 parameter. With 0 parameters, you need empty `( )`.

</details>

<details><summary>Task 3</summary>

1. With `{ }`, an arrow is a normal function body: nothing is returned unless you write `return`. The other fix: remove the `{ }` to get an implicit return.
2. Without `( )`, JavaScript reads `const splitQty = qty, parts => …` as **two** `const` declarations, split by the comma. The second one, `parts`, has no `=`. A `SyntaxError` is found before any line runs.

</details>

<details><summary>Task 4</summary>

`const factor = PEOPLE / BASE_PEOPLE;`. The milk: `cupsToMl(scale(MILK_CUPS, factor))`.

</details>
