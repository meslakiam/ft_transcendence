# 14.12 — `Object.create`: the pet clinic

> **Main topic:** the 3rd way: build the prototype object **by hand** (a plain object with the methods) and link new objects to it with `Object.create(proto)`; no constructor function, no `prototype` property, no `new`; an `init` method (a convention, not a constructor) fills the new object — [JS_S14.md §12](../../../md/JS_S14.md#12-objectcreate)
> **Also uses:** rest and spread (S09 §3–4), `reduce` (S11 §11)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A vet clinic's app stores pets. There is no `Pet` class here: one plain object `PetProto` holds the shared methods, and every pet is linked to it directly.

## Revise first (5 min)

- [S14 §12 Object.create](../../../md/JS_S14.md#12-objectcreate): `PersonProto`, the manual way vs `init`, and the diagram.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The prototype object

`PetProto` is a plain object with 3 methods:

- `init(name, species, birthYear)` sets the 3 properties on `this`;
- `age()`;
- `describe()` returns `Luna the cat · 3 years old`.

### Task 2 — The manual way

Create `luna` with `Object.create(PetProto)`, then set her 3 properties one by one (cat, born 2023):

```
Luna the cat · 3 years old
```

### Task 3 — With `init`

Create `rex` the same way, but fill him with **one** `init` call (dog, 2019):

```
Rex the dog · 7 years old
```

Why is `init` not a constructor? (Who calls it, and is there a `new`?)

### Task 4 — The link

```
luna is linked to PetProto: true · owns describe: false
PetProto.prototype: undefined · typeof PetProto: object
```

In a comment, draw the chain from `rex` to `null`. Compare it with the chain of a plant from `new Plant()` (14.05): what's the same, what's different?

### Task 5 — A tiny factory

Write `createPet(...args)`: it creates a pet linked to `PetProto`, calls `init` with the arguments, and returns it. Add Kiwi the parrot (2025) and put the 3 pets in an array:

```
Pets: Luna, Rex, Kiwi · youngest: Kiwi
```

## Rules

- No `class`, no `new`, no constructor function in this exercise.
- The methods live only on `PetProto`.

## Expected result

```
Luna the cat · 3 years old
Rex the dog · 7 years old
luna is linked to PetProto: true · owns describe: false
PetProto.prototype: undefined · typeof PetProto: object
Pets: Luna, Rex, Kiwi · youngest: Kiwi
```

## Done when

- [ ] Task 1: a prototype object with 3 methods
- [ ] Task 2: a pet filled by hand
- [ ] Task 3: a pet filled with `init`, and why it's not a constructor
- [ ] Task 4: the link checked, the chain drawn and compared
- [ ] Task 5: `createPet` with rest and spread

## Bonus (optional)

`Object.create(null)` makes an object with **no** prototype at all. Create one and try `.hasOwnProperty('x')` on it. What happens, and why?

## Hints

<details><summary>Task 4</summary>

`PetProto` is a plain object, not a function, so it has no `prototype` property; it **is** the prototype.

</details>

<details><summary>Task 5</summary>

Rest collects the arguments into an array; spread passes them on to `init` in the same order.

</details>
