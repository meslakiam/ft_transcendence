# 14.23 — Challenge #4 (ES6 class, private field, chaining): the smart kettle class

> **Main topic:** the idea of Challenge #4: the child class of Challenge #3 rebuilt with `extends`, a **private** field for its special data, an overridden method, and chainable methods (including one inherited from the parent, which must return `this` too) — [JS_S14.md §23](../../../md/JS_S14.md#23-challenge-4--ev-es6-class-private-field-chaining)
> **Also uses:** `extends` / `super` (S14 §16), private fields (S14 §20), chaining (S14 §21), getters (S14 §10)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The smart kettle of 14.15, as a class. The battery is private, and a whole routine fits in one chain: heat, heat, heat, cool, recharge, heat.

## Revise first (5 min)

- [S14 §23 Challenge #4](../../../md/JS_S14.md#23-challenge-4--ev-es6-class-private-field-chaining): the `EVCl` code and the `brake` note.

## Starting point

- `script.js`: `KettleCl` from 14.13 (finished, but its methods don't return anything yet), and `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `SmartKettleCl`

`SmartKettleCl extends KettleCl` with a private `#battery`, set in the constructor (`brand`, `temp`, `battery`).

### Task 2 — Its own methods

- `chargeBattery(chargeTo)` sets the battery.
- `heat()` overrides the parent: +25°C (max 100), battery −1, and logs `Xiaomi kettle at 45°C, battery 22%`.

### Task 3 — Make it chainable

`chargeBattery` and `heat` return `this`. The chain also uses `cool()`, which is in the **parent**: what must you change in `KettleCl`?

### Task 4 — Test drive

Create `xiaomi` (20°C, battery 23 %). In **one** chain: heat, heat, heat, cool, charge to 50, heat. Then read `tempF` (inherited getter):

```
Xiaomi kettle at 45°C, battery 22%
Xiaomi kettle at 70°C, battery 21%
Xiaomi kettle at 95°C, battery 20%
Xiaomi kettle at 90°C
Xiaomi kettle at 100°C, battery 49%
In °F: 212
```

Then try `xiaomi.#battery` in the console. What happens?

## Rules

- The battery is only reachable inside `SmartKettleCl`.
- One chain for the whole routine.

## Expected result

```
Xiaomi kettle at 45°C, battery 22%
Xiaomi kettle at 70°C, battery 21%
Xiaomi kettle at 95°C, battery 20%
Xiaomi kettle at 90°C
Xiaomi kettle at 100°C, battery 49%
In °F: 212
```

## Done when

- [ ] Task 1: a child class with a private field
- [ ] Task 2: a new method and an override
- [ ] Task 3: every method in the chain returns `this` (parent's `cool` too)
- [ ] Task 4: 6 lines match, the private field is unreachable

## Bonus (optional)

Add a getter `battery` so outside code can **read** the level (`xiaomi.battery`) but not change it. What happens when you try `xiaomi.battery = 100`?

## Hints

<details><summary>Task 3</summary>

The 4th call is `cool()`: it's found on `KettleCl.prototype`, and whatever it returns is what the 5th call runs on.

</details>
