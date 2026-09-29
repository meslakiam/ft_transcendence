# 14.13 — Challenge #2 (ES6 class, getter & setter): the kettle class

> **Main topic:** the idea of Challenge #2 on the kettle of 14.08: rewrite a constructor function as an ES6 class, and add a getter / setter pair that shows the same value in another unit (one source of truth, 2 views) — [JS_S14.md §13](../../../md/JS_S14.md#13-challenge-2--car-es6-class-getters--setters)
> **Also uses:** classes (S14 §9), getters and setters (S14 §10), `Math.min` (S12 §2)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The kettle of 14.08, as a class. An American guest asks for the temperature in Fahrenheit: add a `tempF` property that is computed from `temp` when read, and converted back into `temp` when set.

**Formula:** °F = °C × 1.8 + 32, and °C = (°F − 32) / 1.8.

## Revise first (5 min)

- [S14 §13 Challenge #2](../../../md/JS_S14.md#13-challenge-2--car-es6-class-getters--setters): `speedUS`, and the last paragraph.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The class

Rewrite `Kettle` from 14.08 as a class `KettleCl`: constructor (`brand`, `temp`), `printTemp()`, `heat()` (+15, max 100), `cool()` (−5).

### Task 2 — The getter `tempF`

Reading `tempF` returns the temperature in °F.

### Task 3 — The setter `tempF`

Setting `tempF` converts the value to °C and stores it in `temp`.

### Task 4 — Test drive

Create `tefal` at 20°C, then:

```
Tefal: 68°F
Tefal kettle at 35°C
Tefal kettle at 50°C
Tefal kettle at 45°C
Tefal: 113°F
KettleCl {brand: 'Tefal', temp: 100}
```

(Read `tempF`; heat, heat, cool; read `tempF`; set `tempF = 212` and log the object.)

Look at the logged object: is there a `tempF` property in it? Why not?

## Rules

- `tempF` is never stored: only `temp` holds data.
- No `()` after `tempF`.

## Expected result

```
Tefal: 68°F
Tefal kettle at 35°C
Tefal kettle at 50°C
Tefal kettle at 45°C
Tefal: 113°F
KettleCl {brand: 'Tefal', temp: 100}
```

## Done when

- [ ] Task 1: the class with 3 methods
- [ ] Tasks 2–3: the `tempF` getter and setter
- [ ] Task 4: 6 lines match, and no `tempF` in the object

## Bonus (optional)

Setting `tempF = 250` would put the water at 121°C. Make the setter refuse anything above 212°F (log a warning, change nothing).

## Hints

<details><summary>Task 3</summary>

The setter receives the °F value as its only parameter; it writes the converted value into `this.temp`.

</details>
