# 02.07 — Basic Operators: Rabat → Marrakech road trip

> **Main topic:** math, assignment and comparison operators, `+` on strings — [JS_S02.md §7](../../../md/JS_S02.md#7-basic-operators)
> **Also uses:** `const` / `let` (S02 §6), template literals (S02 §10)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

Four friends plan a road trip by car. You compute the fuel, the cost per person and the braking distance, follow the fuel tank leg by leg, and compare the car with the train. You use every operator from §7: `+ - * / **`, `= += -= *= /= ++ --` and `> < >= <=`.

## Revise first (10 min)

- [S02 §7 Basic Operators](../../../md/JS_S02.md#7-basic-operators): the 3 groups (math, assignment, comparison) and `+` on strings.
- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): why `( )` is sometimes needed.

## Starting point

- `script.js`: the trip data (8 `const`), and one `// TODO Task N` marker per task.
- `index.html`: a trip card (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — The trip cost

Compute these 4 values with `const`, from the data:

| Name | Formula |
|---|---|
| `fuelLiters` | distance × consumption ÷ 100 (the consumption is in liters per 100 km) |
| `fuelCost` | liters × fuel price |
| `totalCost` | fuel cost + tolls |
| `costPerPerson` | total cost ÷ travelers |

```
Fuel needed: 16 L
Fuel cost: 224 DH
Total with tolls: 314 DH
Per person: 78.5 DH
```

### Task 2 — Braking distance

Driving schools use this rule to guess the braking distance, in meters: **(speed ÷ 10)²**.

Compute it with `**` for `120` km/h and `80` km/h, in two `const`:

```
Braking distance at 120 km/h: 144 m
Braking distance at 80 km/h: 64 m
```

### Task 3 — `+` with strings

In this task, **don't use template literals**: only `+`.

1. Build `routeLabel` from `from` and `to`, with `' → '` between them, and log it.
2. The friends add a `30` km detour. Log this line exactly as written: `'Distance: ' + distanceKm + 30 + ' km'`. Write in a comment what you get and why.
3. Fix it with `( )` so it prints the right distance.

```
Rabat → Marrakech
Distance: 350 km
```

### Task 4 — Leg by leg

Create 3 variables with `let`: `kmDriven` = `0`, `fuelInTank` = `45` (liters), `stops` = `0`.

- **Leg 1** is `120` km. Add it to `kmDriven` with `+=`, remove the fuel it used from `fuelInTank` with `-=` (same formula as `fuelLiters`), and add 1 stop with `++`. Log.
- **Leg 2** is `200` km. Same updates. Log.

```
After leg 1: 120 km driven · 39 L in the tank · stops: 1
After leg 2: 320 km driven · 29 L in the tank · stops: 2
```

Then:
- Create `let tripCost = totalCost;`. They also drive back: double it with `*=`. Then split it between the travelers with `/=`. Log.
- One stop is cancelled: remove it with `--`. Log.

```
Round trip per person: 157 DH
Stops after the change: 1
```

### Task 5 — Compare

Create 3 `const` booleans with comparison operators, and log them:

| Name | Question |
|---|---|
| `canDriveBack` | is the fuel left in the tank **at least** the fuel for one trip (`fuelLiters`)? |
| `isLongTrip` | is the distance **more than** 300 km? |
| `isCheaperThanTrain` | is the cost per person (one way) **less than** the train ticket? |

```
Can drive back without refueling: true
Long trip: true
Cheaper than the train: false
```

## Rules

- Never type a result (`16`, `224`, `78.5`, `144`…). Compute everything from the data.
- Task 3: only `+`, no template literals.
- Task 4: use each of `+=`, `-=`, `*=`, `/=`, `++`, `--` at least once. No `x = x + …`.
- Task 5: the 3 booleans come from `>`, `<`, `>=` or `<=`, never from typing `true` or `false`.
- `const` by default, `let` only for the values that change in Task 4.

## Expected result

```
Fuel needed: 16 L
Fuel cost: 224 DH
Total with tolls: 314 DH
Per person: 78.5 DH
Braking distance at 120 km/h: 144 m
Braking distance at 80 km/h: 64 m
Rabat → Marrakech
Distance: 350 km
After leg 1: 120 km driven · 39 L in the tank · stops: 1
After leg 2: 320 km driven · 29 L in the tank · stops: 2
Round trip per person: 157 DH
Stops after the change: 1
Can drive back without refueling: true
Long trip: true
Cheaper than the train: false
```

(The wrong line from Task 3 step 2 is not in the final output: comment it out once you've written down what it printed.)

## Done when

- [ ] Task 1: the 4 cost lines
- [ ] Task 2: the 2 braking lines with `**`
- [ ] Task 3: the route with `+`, the "why" comment about `32030`, and the fixed distance
- [ ] Task 4: the 2 leg lines, the round trip and the stops, with all 6 assignment operators
- [ ] Task 5: 3 booleans from comparisons
- [ ] Rules: no typed results

## Bonus (optional)

The tank holds `45` L. How many **full** trips of `320` km can the car do with one full tank? Use the remainder operator `%` (S12 §3) to find how many liters are left after those trips. Log: `2 full trips, 13 L left`. Compute everything, then check the numbers by hand.

## Hints

<details><summary>Task 1</summary>

`distanceKm * consumption / 100`: `*` and `/` have the same precedence, so they run left to right.

</details>

<details><summary>Task 2</summary>

`**` runs **before** `/`. So `120 / 10 ** 2` is not what you want: you need `( )` ([§8](../../../md/JS_S02.md#8-operator-precedence)).

</details>

<details><summary>Task 3</summary>

`+` runs left to right. `'Distance: ' + 320` is already a **string**. What happens when you `+ 30` to a string?

</details>

<details><summary>Task 4</summary>

`fuelInTank -= 120 * consumption / 100;` means `fuelInTank = fuelInTank - (120 * consumption / 100)`: the right side is computed first.

</details>

<details><summary>Task 5</summary>

`const isFullAge = ageSarah >= 18;` in [§7](../../../md/JS_S02.md#7-basic-operators) is the same idea: store the result of a comparison.

</details>
