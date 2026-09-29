# 14.15 — Challenge #3 (polymorphism): the smart kettle

> **Main topic:** the idea of Challenge #3: a child "class" built with a constructor function (`Parent.call` + `Object.create`), a new property, a new method, and its **own** version of a parent method (polymorphism: the child's method is found first in the chain) — [JS_S14.md §15](../../../md/JS_S14.md#15-challenge-3--ev-polymorphism)
> **Also uses:** inheritance with constructor functions (S14 §14), `hasOwnProperty` (S14 §5)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The café buys a **cordless smart kettle**. It's a kettle (brand, temperature, `cool`), but it has a battery, can be recharged, and heats faster: +25°C per `heat()`, using 2 % of the battery each time.

## Revise first (5 min)

- [S14 §15 Challenge #3](../../../md/JS_S14.md#15-challenge-3--ev-polymorphism): the EV code and the last paragraph.

## Starting point

- `script.js`: the `Kettle` constructor and its 3 prototype methods from 14.08 (finished), and `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The child constructor

`SmartKettle(brand, temp, battery)` reuses `Kettle` for `brand` and `temp`, then sets `battery` (%).

### Task 2 — The link

Link `SmartKettle.prototype` to `Kettle.prototype` (and repair `constructor`).

### Task 3 — `chargeBattery`

`chargeBattery(chargeTo)` sets the battery to `chargeTo`.

### Task 4 — Its own `heat`

`SmartKettle.prototype.heat`: +25°C (max 100), battery −2, and it logs:

```
Xiaomi kettle at 40°C, battery 88%
```

### Task 5 — Test drive

Create `xiaomi` (20°C, battery 30 %), charge it to 90, cool it once, heat it 4 times, cool it once. Then create a normal `tefal` (20°C) and heat it once:

```
Xiaomi kettle at 15°C
Xiaomi kettle at 40°C, battery 88%
Xiaomi kettle at 65°C, battery 86%
Xiaomi kettle at 90°C, battery 84%
Xiaomi kettle at 100°C, battery 82%
Xiaomi kettle at 95°C
Tefal kettle at 35°C
```

Then check where each `heat` lives:

```
xiaomi owns heat: false · SmartKettle.prototype owns heat: true · Kettle.prototype still owns its heat: true
```

In a comment: which `heat` does `xiaomi.heat()` find, and why does the search stop there? Which `cool` does it use?

## Rules

- `Kettle`'s code is not changed.
- The child's `heat` doesn't delete or change `Kettle.prototype.heat`.

## Expected result

```
Xiaomi kettle at 15°C
Xiaomi kettle at 40°C, battery 88%
Xiaomi kettle at 65°C, battery 86%
Xiaomi kettle at 90°C, battery 84%
Xiaomi kettle at 100°C, battery 82%
Xiaomi kettle at 95°C
Tefal kettle at 35°C
xiaomi owns heat: false · SmartKettle.prototype owns heat: true · Kettle.prototype still owns its heat: true
```

## Done when

- [ ] Tasks 1–2: child constructor and prototype link
- [ ] Task 3: a new method
- [ ] Task 4: an override (polymorphism)
- [ ] Task 5: 8 lines match, and the lookup explained

## Bonus (optional)

A smart kettle with less than 2 % battery can't heat: log `Xiaomi: battery empty 🪫` instead, and change nothing.

## Hints

<details><summary>Task 5</summary>

`xiaomi` → `SmartKettle.prototype` (has `heat` ✅: stop). For `cool`: `xiaomi` → `SmartKettle.prototype` (no) → `Kettle.prototype` (yes).

</details>
