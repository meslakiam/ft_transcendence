# 14.03 — OOP in JavaScript: prototypes (linked, not copied)

> **Main topic:** in JS, objects are **linked** to a **prototype** object; the methods live on the prototype and every linked object can use them (**delegation**, prototypal inheritance), instead of being copied into each object like in classical OOP; `Array.prototype` holds `map`, `filter`...; the 3 ways to do OOP in JS: constructor functions, ES6 classes, `Object.create` — [JS_S14.md §3](../../../md/JS_S14.md#3-oop-in-javascript-prototypes)
> **Also uses:** `hasOwnProperty` (S14 §5, a first look), `Object.getPrototypeOf` (S14 §6)
> **Time:** ~20 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Every array can call `map`, but no array has `map` inside it. Find out where it really lives, and prove that all arrays share **one** copy of it.

## Revise first (5 min)

- [S14 §3 OOP in JavaScript: Prototypes](../../../md/JS_S14.md#3-oop-in-javascript-prototypes): the table (classical vs JS), and the 3 ways.

## Starting point

- `script.js`: 2 arrays (`cups`, `plates`) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

`obj.hasOwnProperty('x')` is `true` only if `x` is stored **on `obj` itself**.

## Tasks

### Task 1 — Does the array own `map`?

```
cups owns map: false · Array.prototype owns map: true · same function: true
```

(The 3rd check: is `cups.map` the very same function as `Array.prototype.map`?) So how can `cups.map(...)` work?

### Task 2 — Strings and numbers too

```
'mint'.toUpperCase comes from String.prototype: true
(5).toFixed comes from Number.prototype: true
```

### Task 3 — One copy for everyone

```
2 arrays share one map: true
```

(Compare `cups.map` and `plates.map`.) In a comment: if JS copied `map` into every array, what would that cost in a page with 10,000 arrays?

### Task 4 — The link itself

```
cups is linked to Array.prototype: true
```

Use `Object.getPrototypeOf(cups)`. Then type `cups` in the console, open it, and find the `[[Prototype]]` line: what's inside?

### Task 5 — Classical OOP vs JS (in comments)

1. In Java, a class's methods are **copied** into each instance. In JS, what happens instead? Use the words *linked*, *prototype* and *delegate*.
2. Name the 3 ways to create objects linked to a prototype in JS. Which one is how `Array`, `Map` and `Set` are built? Which one is "syntactic sugar"?

## Rules

- Every line is computed with `hasOwnProperty`, `===` or `Object.getPrototypeOf`, not typed as `true`.

## Expected result

```
cups owns map: false · Array.prototype owns map: true · same function: true
'mint'.toUpperCase comes from String.prototype: true
(5).toFixed comes from Number.prototype: true
2 arrays share one map: true
cups is linked to Array.prototype: true
```

## Done when

- [ ] Task 1: `map` found on the prototype, not on the array
- [ ] Task 2: strings and numbers checked
- [ ] Task 3: one shared copy, and the cost of copying explained
- [ ] Task 4: the link checked, `[[Prototype]]` seen in the console
- [ ] Task 5: delegation explained, the 3 ways named

## Bonus (optional)

`cups.length` works too. Is `length` on the array or on the prototype? Check with `hasOwnProperty`. Why is it different from `map`?

## Hints

<details><summary>Task 1</summary>

JS looks for `map` on `cups` first. It isn't there, so JS looks on the object `cups` is linked to: `Array.prototype`.

</details>
