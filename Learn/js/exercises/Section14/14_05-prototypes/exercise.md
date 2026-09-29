# 14.05 — Prototypes: one method for every plant

> **Main topic:** every function has a `prototype` property; objects built with `new Plant()` can use everything on `Plant.prototype`; methods go there (one copy, shared); `obj.__proto__ === Plant.prototype`; `Plant.prototype.isPrototypeOf(rose)` but **not** of `Plant`; properties on the prototype are shared too; `hasOwnProperty`; assigning the same name on an object **shadows** the prototype's value without changing it — [JS_S14.md §5](../../../md/JS_S14.md#5-prototypes)
> **Also uses:** `reduce` (S11 §11), constructor functions (S14 §4)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Give every plant an `age()` method, stored **once**. Then look at the link between the plants and their prototype, and at what happens when a plant has its own value with the same name as the prototype's.

## Revise first (10 min)

- [S14 §5 Prototypes](../../../md/JS_S14.md#5-prototypes): the diagram, the warning about the name `prototype`, and shadowing.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026`, the `Plant` constructor, `rose` and `mint`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — A method on the prototype

Add `age()` to `Plant.prototype` (it uses `CURRENT_YEAR` and `this.plantedYear`). Note: `rose` and `mint` were created **before** you added it.

```
Rose is 5 years old · Mint is 2
rose owns age: false · one shared age: true
```

How can `rose` use a method that didn't exist when it was created?

### Task 2 — The link

```
rose.__proto__ is Plant.prototype: true
```

Then type `rose` in the console and open `[[Prototype]]`: find `age` and `constructor`.

### Task 3 — The confusing name

```
Plant.prototype is the prototype of rose: true · of Plant: false
```

In a comment: so what **is** `Plant.prototype`? Suggest a clearer name for it.

### Task 4 — A property on the prototype

Add `kingdom = 'Plantae'` to `Plant.prototype`:

```
Kingdom: Plantae, Plantae · rose owns kingdom: false · owns name: true
```

### Task 5 — Shadowing

Set `rose.kingdom = 'Queen of the garden'`:

```
After shadowing: rose → Queen of the garden · mint → Plantae · prototype → Plantae
```

Did you change the prototype? What does `rose.hasOwnProperty('kingdom')` say now?

### Task 6 — Use it

Put `rose`, `mint` and a new `Olive tree` (planted in 1998) in an array `garden`, and find the oldest one with `reduce` and `age()`:

```
Oldest: Olive tree
```

## Rules

- `age` is written once, on the prototype.
- Every `true` / `false` in the logs comes from a real check.

## Expected result

```
Rose is 5 years old · Mint is 2
rose owns age: false · one shared age: true
rose.__proto__ is Plant.prototype: true
Plant.prototype is the prototype of rose: true · of Plant: false
Kingdom: Plantae, Plantae · rose owns kingdom: false · owns name: true
After shadowing: rose → Queen of the garden · mint → Plantae · prototype → Plantae
Oldest: Olive tree
```

## Done when

- [ ] Task 1: `age` on the prototype, shared by all plants
- [ ] Task 2: the `__proto__` link checked and seen in the console
- [ ] Task 3: what `Plant.prototype` really is
- [ ] Task 4: a shared property, own vs inherited
- [ ] Task 5: shadowing without changing the prototype
- [ ] Task 6: the method used in a real task

## Bonus (optional)

Add `needsWater(daysSinceWatering)` to the prototype: `true` when the days reach `this.waterEveryDays`. Where should `waterEveryDays` live: on each plant (own property) or on the prototype? Why?

## Hints

<details><summary>Task 1</summary>

JS looks for `age` when you **call** it, not when the object is created. At that moment, `rose` → not found → `Plant.prototype` → found.

</details>

<details><summary>Task 6</summary>

In `reduce`, keep the plant with the bigger `age()` as the accumulator (no initial value needed here, or start with the first plant).

</details>
