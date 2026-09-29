# 14.11 — Static methods: the weather station

> **Main topic:** static methods live on the **constructor / class itself**, not on its prototype, so instances can't use them (`Array.from` ✅, `[].from` ❌); in a class with the `static` keyword; with a constructor function by adding a property to the function; inside a static method, `this` is the **class** — [JS_S14.md §11](../../../md/JS_S14.md#11-static-methods)
> **Also uses:** classes (S14 §9), `toSorted` (S11 §25), `Math.round` (S12 §2)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A weather station stores temperatures in °C. Some readings arrive in °F, so the class needs a way to **create** a temperature from °F, and a way to **compare** 2 temperatures for sorting. Neither belongs to one reading: they belong to the class.

## Revise first (5 min)

- [S14 §11 Static Methods](../../../md/JS_S14.md#11-static-methods): the built-in examples, the 2 syntaxes, and what `this` is.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Static methods you already know

```
Array.from('tea'): t, e, a · [].from: undefined
Number.parseFloat('12.5px'): 12.5 · (12.5).parseFloat: undefined
```

Why is `from` reachable on `Array` but not on an array?

### Task 2 — The `Temperature` class

A class `Temperature`: the constructor takes `celsius`; an instance method `describe()` returns it rounded, like `25°C`.

### Task 3 — A static factory

`static fromFahrenheit(f)` returns a **new** `Temperature` in °C (`(f - 32) / 1.8`). Inside, create it with `new this(...)`. Add also `static check()` that returns whether `this` is `Temperature`.

```
From 212°F: 100°C
this in a static method is the class: true
```

### Task 4 — A static helper for `sort`

`static compare(a, b)` returns the difference of the 2 temperatures (for sorting from cold to hot). Build 4 readings: `25`°C, `212`°F, `98.6`°F, `18`°C; sort a copy by passing `Temperature.compare` **by name**:

```
Sorted: 18°C, 25°C, 37°C, 100°C
```

### Task 5 — Not on the instances

```
boiling.fromFahrenheit: undefined
```

(`boiling` is the 212°F reading.) Where exactly is `fromFahrenheit` stored? Where is `describe` stored?

### Task 6 — The constructor-function way

A constructor function `Kettle(brand)`. Add a static function `Kettle.brands()` that returns `['Tefal', 'Philips', 'Moulinex']`:

```
Kettle.brands(): Tefal, Philips, Moulinex · on an instance: undefined
```

## Rules

- `fromFahrenheit` uses `new this(...)`, not `new Temperature(...)`.
- Task 4: `compare` is passed by name to the sort method, not wrapped in an arrow function.

## Expected result

```
Array.from('tea'): t, e, a · [].from: undefined
Number.parseFloat('12.5px'): 12.5 · (12.5).parseFloat: undefined
From 212°F: 100°C
this in a static method is the class: true
Sorted: 18°C, 25°C, 37°C, 100°C
boiling.fromFahrenheit: undefined
Kettle.brands(): Tefal, Philips, Moulinex · on an instance: undefined
```

## Done when

- [ ] Task 1: built-in statics vs instance methods
- [ ] Task 2: the class with an instance method
- [ ] Task 3: a static factory using `this`
- [ ] Task 4: a static compare function used by sort
- [ ] Task 5: where statics and instance methods live
- [ ] Task 6: a static on a constructor function

## Bonus (optional)

Inside a static method, try `this.celsius`. What do you get, and why? (What is `this` there?)

## Hints

<details><summary>Task 3</summary>

When you call `Temperature.fromFahrenheit(212)`, `this` inside is `Temperature` (the thing before the dot), so `new this(...)` builds a `Temperature`.

</details>

<details><summary>Task 4</summary>

A compare function returns a negative number when `a` should come first: `a.celsius - b.celsius`, like `a - b` for numbers (S11 §22).

</details>
