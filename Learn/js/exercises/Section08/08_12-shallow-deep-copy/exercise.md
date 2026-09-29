# 08.12 — Object References: Shallow vs Deep Copies: Trip template cloner

> **Main topic:** a function that changes the object it receives, shallow copies with `{ ...obj }` (nested objects still shared), deep copies with `structuredClone()`, and what `structuredClone` can't copy — [JS_S08.md §12](../../../md/JS_S08.md#12-object-references-shallow-vs-deep-copies)
> **Also uses:** spread (S09 §3), `push` / `join` (S03 §9, S11 §1), `try...catch` (S16 §18)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A travel agency has one trip template. Each customer gets a personal copy, and the template must **never** change. You try 3 ways to "copy" the trip, and each time you check the template afterwards. Only one way is really safe for nested data. Then you build a small factory that makes customer trips the right way.

## Revise first (10 min)

- [S08 §12 Shallow vs Deep Copies](../../../md/JS_S08.md#12-object-references-shallow-vs-deep-copies): `marryPerson`, the spread copy, `structuredClone`, and the table.
- [S09 §3 Spread Operator](../../../md/JS_S09.md#3-spread-operator-).

## Starting point

- `script.js`: `makeTemplate()` (returns a **fresh** template each time: city, nights, an `activities` array, a nested `price` object), `let tripTemplate = makeTemplate();`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

Start Tasks 2, 3, 5 and 6 with `tripTemplate = makeTemplate();`, so each test starts from a clean template.

## Tasks

### Task 1 — No copy at all

Write `personalize(trip, customer)`: it sets `trip.customer` and returns `trip`. Call `const saraTrip = personalize(tripTemplate, 'Sara');`, then log:

```
Template customer: Sara · same object: true
```

The template now belongs to Sara! Write in a comment why, using the word **reference**.

### Task 2 — A shallow copy

`const omarTrip = { ...tripTemplate };`. For Omar: set `nights` to `5`, `push` `'Atlas day trip'` into his activities, and set his `price.perNight` to `650`. Then check the **template**:

```
Template nights: 3 · Omar nights: 5
Template activities: Jemaa el-Fna, Majorelle Garden, Atlas day trip
Template price: 650 DH
```

Write in a comment: which change stayed in Omar's copy, which ones leaked into the template, and why.

### Task 3 — A deep copy

`const linaTrip = structuredClone(tripTemplate);`. For Lina: `push` `'Hammam'` and set `price.perNight` to `950`. Check both:

```
Template activities: Jemaa el-Fna, Majorelle Garden
Lina activities: Jemaa el-Fna, Majorelle Garden, Hammam
Template price: 800 DH · Lina price: 950 DH
```

### Task 4 — The table

Fill this table in a comment, from **your** results:

| After… | a top-level property (`nights`) | a nested array / object (`activities`, `price`) |
|---|---|---|
| `const b = a` | | |
| `{ ...a }` | | |
| `structuredClone(a)` | | |

### Task 5 — What can't be cloned

Create `withMethod`: a spread of a fresh template plus a method `total()` that returns `nights × price.perNight`. Try to `structuredClone` it, inside `try { … } catch (e) { … }`, and log the error:

```
DataCloneError: total() { return this.nights * this.price.perNight; } could not be cloned.
```

(Chrome adds `Failed to execute 'structuredClone' on 'Window':` before it.)

Keep the data plain, and put the logic **outside**: write `calcTotal(trip)`, which returns the total of any trip.

### Task 6 — A safe factory

Write `createTrip(customer, extraActivity)`: it deep-copies `tripTemplate`, sets the customer, adds the extra activity, and returns the new trip. Create 2 trips and check the template last:

```
Nora: Jemaa el-Fna, Majorelle Garden, Cooking class
Adam: Jemaa el-Fna, Majorelle Garden, Quad ride
Template: Jemaa el-Fna, Majorelle Garden · customer: undefined
Nora pays 2400 DH
```

## Rules

- After Tasks 3 and 6, the template is exactly like `makeTemplate()` gives it.
- `createTrip` never changes `tripTemplate`.
- `calcTotal` receives the trip as a parameter (no `this`).

## Expected result

```
Template customer: Sara · same object: true
Template nights: 3 · Omar nights: 5
Template activities: Jemaa el-Fna, Majorelle Garden, Atlas day trip
Template price: 650 DH
Template activities: Jemaa el-Fna, Majorelle Garden
Lina activities: Jemaa el-Fna, Majorelle Garden, Hammam
Template price: 800 DH · Lina price: 950 DH
DataCloneError: total() { return this.nights * this.price.perNight; } could not be cloned.
Nora: Jemaa el-Fna, Majorelle Garden, Cooking class
Adam: Jemaa el-Fna, Majorelle Garden, Quad ride
Template: Jemaa el-Fna, Majorelle Garden · customer: undefined
Nora pays 2400 DH
```

## Done when

- [ ] Task 1: the function changed the template, explained with "reference"
- [ ] Task 2: what the shallow copy protects and what it doesn't
- [ ] Task 3: the deep copy protects everything
- [ ] Task 4: the table from your results
- [ ] Task 5: the clone error, and `calcTotal` outside the data
- [ ] Task 6: the factory, template untouched

## Bonus (optional)

Write a shallow copy that is **good enough** for Omar without `structuredClone`: spread the trip, and also spread each nested part yourself (`activities: [...trip.activities]`, `price: { ...trip.price }`). Why does this get painful when the data has 4 levels?

## Hints

<details><summary>Task 1</summary>

`trip` and `tripTemplate` hold the same reference, so `trip.customer = …` writes into the template object itself, like `marryPerson` in [§12](../../../md/JS_S08.md#12-object-references-shallow-vs-deep-copies).

</details>

<details><summary>Task 2</summary>

The spread copies the **first level** only. `nights` is a number: copied. `activities` and `price` hold references: the copy gets the same references, so both trips share the same array and the same price object.

</details>

<details><summary>Task 5</summary>

`structuredClone` copies data (numbers, strings, arrays, plain objects, dates…), not functions.

</details>
