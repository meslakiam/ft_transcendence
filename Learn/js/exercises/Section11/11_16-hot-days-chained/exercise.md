# 11.16 — Challenge #3 (chaining): Heat report, chained

> **Main topic:** the idea behind Challenge #3: rewrite a step-by-step function as **one** arrow function whose body is **one** chain (`map` → `filter` → `reduce`) — [JS_S11.md §16](../../../md/JS_S11.md#16-challenge-3--chained)
> **Also uses:** chaining (S11 §14), spread with `Math.max` (S09 §3), destructuring in `for-of` (S09 §9)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

In 11.13 you wrote the heat report in 3 steps with a variable for each step. Now you write it the way the challenge does: one arrow function, one chain, no intermediate variables. Then 2 more one-liners on the same data, and a version with named callbacks you can reuse.

## Revise first (10 min)

- [S11 §16 Challenge #3](../../../md/JS_S11.md#16-challenge-3--chained).
- [11.13](../11_13-hot-days/exercise.md): your step-by-step version.

## Starting point

- `script.js`: `HOT` (86 °F) and `weeks` (pairs of `[name, temperatures in °C]`), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `calcAverageHot` as one arrow + one chain

`celsius => …`: convert to °F, keep the hot days, average them. No `{ }`, no `return`, no variables.

### Task 2 — 2 more one-liners

- `countHot(celsius)`: how many hot days (a chain that ends with `.length`)
- `hottest(celsius)`: the highest temperature in °F (`Math.max` + spread of a `map`)

### Task 3 — The report

Loop over `weeks` with `for (const [name, temps] of weeks)`:

```
Week 1: 4 hot days · average 90.05°F · hottest 95°F
Week 2: 3 hot days · average 92.00°F · hottest 96.8°F
Cold week: 0 hot days · average 0.00°F · hottest 68°F
```

### Task 4 — Named callbacks

The conversion and the "is it hot?" test appear in more than one chain. Write them once, as `toF(c)` and `isHot(f)`, and use them by **name** in the 3 functions (`map(toF)`, `filter(isHot)`). The report doesn't change.

Write in a comment: which version would you rather read in 6 months, the 11.13 one or this one? Why?

## Rules

- Each function is one arrow with one expression.
- No loops except the report loop.

## Expected result

```
Week 1: 4 hot days · average 90.05°F · hottest 95°F
Week 2: 3 hot days · average 92.00°F · hottest 96.8°F
Cold week: 0 hot days · average 0.00°F · hottest 68°F
```

## Done when

- [ ] Task 1: one arrow, one chain
- [ ] Task 2: `countHot` and `hottest`
- [ ] Task 3: the report loop
- [ ] Task 4: named callbacks, and your opinion

## Bonus (optional)

Write `report(name, celsius)` that returns the whole report line as one template literal using the 3 functions, then build all the lines with `weeks.map(([name, temps]) => report(name, temps))` and log them joined with `'\n'`.

## Hints

<details><summary>Task 1</summary>

The chain of [§16](../../../md/JS_S11.md#16-challenge-3--chained), with the °F formula in `map` and `HOT` in `filter`.

</details>

<details><summary>Task 2</summary>

`Math.max(...array)`: the spread gives the numbers as separate arguments.

</details>
