# 03.14 — Challenge #3 (objects + `this`): Which car uses less fuel?

> **Main topic:** the idea behind Challenge #3: one function that uses `this`, shared by several objects as a method; each call stores **and** returns a value on its own object; then the objects are compared — [JS_S03.md §14](../../../md/JS_S03.md#14-challenge-3--bmi-with-objects)
> **Also uses:** strict mode (S03 §1), object methods (S03 §13), `toFixed` (S02 §12), `else if` (S02 §15)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

A car magazine compares fuel use in liters per 100 km. Like `calcBMI` in the challenge, you write the formula **once**, as a function with `this`, and give it to several car objects. You see that `this` is decided by **who calls** the function, not by where it was written. Then you compare the cars in a clear message.

## Revise first (10 min)

- [S03 §14 Challenge #3](../../../md/JS_S03.md#14-challenge-3--bmi-with-objects): `function calcBMI()` outside the objects, `calcBMI,` in `mark`, and `john.calcBMI = mark.calcBMI`.
- [S03 §13](../../../md/JS_S03.md#13-object-methods--this): `this` = the object that calls the method.

## Starting point

- `script.js`: `'use strict';`, the data of the cars in a comment, and one `// TODO Task N` marker per task.
- `index.html`: a magazine page (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**Formula:** consumption = liters ÷ km × 100 (in L/100 km, **smaller** = more efficient).

| Car (`model`) | `km` | `liters` |
|---|---|---|
| Clio | 640 | 32 |
| Tucson | 500 | 38 |
| Prius | 800 | 32 |
| Logan | 400 | 20 |

## Tasks

### Task 1 — One function, no object yet

Write `calcConsumption()` as a function **declaration**, outside any object. It uses `this.liters` and `this.km`, stores the result in `this.consumption`, and returns it.

Call it alone: `calcConsumption();`. Write the error in a comment, and explain what `this` is in that call. Then comment the call out.

### Task 2 — Share it

1. Create `clio` with its 3 data properties **and** the function as a method, with the shorthand property: `calcConsumption,` (no `: function`).
2. Create `tucson` and `prius` with only their data. Then give them the same method **by assignment**, from `clio`.
3. Call the method on the 3 cars, and log the 3 returned values on one line:

```
5 7.6 4
```

4. Log whether `clio.calcConsumption` and `tucson.calcConsumption` are the same function:

```
true
```

Write in a comment: it's one single function. How can it give 3 different results?

### Task 3 — Compare 2 cars

Write `compareCars(car1, car2)`. It reads the **stored** `consumption` of each car (it doesn't call the method), and logs one line, the more efficient car first, with 1 decimal:

- one uses less: `Prius (4.0 L/100 km) is more efficient than Clio (5.0 L/100 km)!`
- same value: `Clio and Logan use the same: 5.0 L/100 km.`

Create `logan` with the shorthand property too, call its method, then:

```
Clio (5.0 L/100 km) is more efficient than Tucson (7.6 L/100 km)!
Prius (4.0 L/100 km) is more efficient than Clio (5.0 L/100 km)!
Clio and Logan use the same: 5.0 L/100 km.
```

The calls are `compareCars(clio, tucson)`, `compareCars(clio, prius)` and `compareCars(clio, logan)`.

### Task 4 — A second shared method

Write `tripFuel(km)` the same way as `calcConsumption`: a function declaration that uses `this.consumption` and returns the liters needed for `km` kilometers, computed in this order: consumption × km ÷ 100 (another order can give `22.799999999999997`). Give it to `clio`, `tucson` and `prius` (add it to `clio`'s literal, assign it to the others). Log:

```
Clio: 15 L for 300 km
Tucson: 22.8 L for 300 km
Prius: 12 L for 300 km
```

Answer in a comment: what would `tripFuel` return if you called it on a car **before** `calcConsumption`? Why?

## Rules

- `calcConsumption` and `tripFuel` are written **once**, outside the objects.
- Inside them, only `this`: never `clio.` or `tucson.`.
- `tucson` and `prius` get the methods by assignment, not by writing them again.
- `compareCars` reads `consumption`. It never computes the formula.
- Round only in the messages (`toFixed`).

## Expected result

```
5 7.6 4
true
Clio (5.0 L/100 km) is more efficient than Tucson (7.6 L/100 km)!
Prius (4.0 L/100 km) is more efficient than Clio (5.0 L/100 km)!
Clio and Logan use the same: 5.0 L/100 km.
Clio: 15 L for 300 km
Tucson: 22.8 L for 300 km
Prius: 12 L for 300 km
```

## Done when

- [ ] Task 1: the standalone function, its error, and what `this` is there
- [ ] Task 2: the method shared by shorthand and by assignment, and "one function, 3 results"
- [ ] Task 3: `compareCars` with the 3 cases
- [ ] Task 4: `tripFuel` shared the same way, and the "before `calcConsumption`" answer
- [ ] Rules: each formula written once, only `this` inside

## Bonus (optional)

Write `findMostEfficient(car1, car2, car3)` that **returns** the model with the smallest consumption. Then think: what would you need for 50 cars? (An array of car objects and a loop, §16.)

## Hints

<details><summary>Task 1</summary>

In strict mode, a function called on its own (not as `something.fn()`) gets `this = undefined`. Reading `undefined.liters` is a `TypeError`.

</details>

<details><summary>Task 2</summary>

`const clio = { model: 'Clio', km: 640, liters: 32, calcConsumption };` is short for `calcConsumption: calcConsumption`.
`tucson.calcConsumption = clio.calcConsumption;` copies a **reference**: the same function now lives in 2 objects. When you call `tucson.calcConsumption()`, `this` is `tucson`.

</details>

<details><summary>Task 3</summary>

The same shape as the `if / else if` of the challenge in [§14](../../../md/JS_S03.md#14-challenge-3--bmi-with-objects), plus an `else` for the tie.

</details>

<details><summary>Task 4</summary>

Liters for a trip = consumption × km ÷ 100. If `this.consumption` was never stored, it's `undefined`, and a number times `undefined` is…?

</details>
