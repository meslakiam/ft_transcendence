# 10.06 TS — `call` and `apply`, Checked: Bus seat booking, typed

> **TS part of:** [10.06 — `call` and `apply`](../exercise.md) (the same 3 bus companies and `book` method; do the JS part first)
> **Main topic:** with a `this` parameter on `book` and `strictBindCallApply` (part of `strict`), TypeScript checks every `call` and `apply` like a normal call: the object you give as `this`, the number and the types of the arguments; `apply` needs a **tuple**, not a plain array; and the method taken out of its object is a compile error — [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), [TS_S11.md §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind)
> **Also uses:** intersection types (TS_S07 §2), object type aliases (TS_S02 §9), tuples (TS_S02 §6), spread & rest with tuples (TS_S05 §6)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You share CTM's `book` method with the other companies again, with `call` and `apply`. In JavaScript, `call` and `apply` accept anything: a wrong `this`, a missing argument, a trip number as text, and the bug shows up later in the bookings. Here, a `this` type on `book` and the `strictBindCallApply` check turn each of them into a compile error. You also see why the booking form's data must be a tuple before `apply` accepts it, and what happens when you turn the check off. You train calling functions indirectly, with full type checks.

## Revise first (10 min)

- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `strictBindCallApply` and `noImplicitThis`.
- [TS_S11 §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind): the `this` "parameter" (the `this: any` part).
- [TS_S07 §2 Intersection Types](../../../../../ts/md/TS_S07.md#2-intersection-types) and [TS_S05 §6 A rest parameter with a tuple](../../../../../ts/md/TS_S05.md#a-rest-parameter-with-a-tuple).
- [JS S10 §6 call and apply](../../../../md/JS_S10.md#6-call-and-apply).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). Task 3 changes it for a moment.
- `src/app.ts`: the 3 companies of the JS part, **without** types (`ctm` has a TODO for its method), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the booking page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_06-call-apply/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Types, and `book` with a `this` parameter

1. Create `type Booking = { trip: string; name: string };` and `type Company` (`company`, `code`, `bookings`). Give `supratours` and `pullman` the type `Company`.
2. Create `type BookingCompany = Company & { book(this: Company, tripNum: number, name: string): void };` and give `ctm` that type.
3. Add `book` to `ctm` with the method shorthand, like the JS part. Hover over `this` inside it. Then:

```
Nadia booked a seat on CTM trip CT101
```

### Task 2 — The method taken out

`const book = ctm.book;` then `book(45, 'Omar');` once: write the error. In the JS part, when did you find this bug? Remove the call (keep `book`).

### Task 3 — `call`, checked

1. Like the JS part, 3 bookings with `call`:

```
Omar booked a seat on Supratours trip ST45
Lina booked a seat on Pullman du Sud trip PS7
Sara booked a seat on CTM trip CT220
```

2. Break it on purpose, one call at a time, and write each error:
   - `book.call(supratours, '45', 'Omar')`
   - `book.call({ company: 'Test Bus' }, 1, 'Tester')`
   - `book.call(supratours, 45)`
3. Add `"strictBindCallApply": false` to `tsconfig.json` (after `strict`) and run `tsc` with the 3 calls: which errors are left? Remove the option and the 3 calls.

### Task 4 — `apply`, and the modern way

1. Like the JS part, `const tripData = [12, 'Karim'];` and `book.apply(supratours, tripData)`: write the error (both lines). Hover over `tripData`, and give it a tuple type.
2. Book `[8, 'Hind']` on Pullman with `call` and spread, from a constant `hindData`. Without a tuple type first: write the error. Then with one:

```
Karim booked a seat on Supratours trip ST12
Hind booked a seat on Pullman du Sud trip PS8
```

### Task 5 — Every company's bookings

Like the JS part (a `for-of` over the 3 companies; build each list in a typed array):

```
CTM: CT101 Nadia, CT220 Sara
Supratours: ST45 Omar, ST12 Karim
Pullman du Sud: PS7 Lina, PS8 Hind
```

### Task 6 — `apply` with a built-in function

```
Max (apply): 180 · Max (spread): 180
```

Write `Math.max.apply(null, ['180'])` once: write the error.

## Rules

- No `any`, no `as`.
- `book` is written **once**, in `ctm`, with a `this` parameter.
- Tasks 3–4: `call` / `apply` only, never `supratours.book = …`.

## Expected result

`tsc` prints nothing. **Console:**

```
Nadia booked a seat on CTM trip CT101
Omar booked a seat on Supratours trip ST45
Lina booked a seat on Pullman du Sud trip PS7
Sara booked a seat on CTM trip CT220
Karim booked a seat on Supratours trip ST12
Hind booked a seat on Pullman du Sud trip PS8
CTM: CT101 Nadia, CT220 Sara
Supratours: ST45 Omar, ST12 Karim
Pullman du Sud: PS7 Lina, PS8 Hind
Max (apply): 180 · Max (spread): 180
```

The JS part's `TypeError` line is gone: that call doesn't compile.

## Done when

- [ ] Task 1: the 3 types, `book` with `this: Company`
- [ ] Task 2: the lost `this` as a compile error
- [ ] Task 3: 3 bookings, the 3 errors, and what `strictBindCallApply: false` turns off
- [ ] Task 4: the tuple for `apply`, and for `call` + spread
- [ ] Task 5: the lists
- [ ] Task 6: `Math.max` with `apply` and spread, the `'180'` error
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, book on a test company: `book.call({ company: 'Test Bus', code: 'TB', bookings: [] }, 1, 'Tester')`. It compiles: why is a plain object literal accepted as `this`? Hover over `call` to see which types it expects now.

## Hints

<details><summary>Task 1</summary>

`this: Company` is not a real parameter: it tells TypeScript which object must be before the dot (or given to `call`), and it's gone in `dist/app.js`. With `ctm` typed as `BookingCompany`, the method shorthand gets `tripNum` and `name` typed from the type.

</details>

<details><summary>Task 3</summary>

With `strictBindCallApply`, `book.call` has the same parameters as `book`, plus the `this` object first. Turned off, `call` accepts any arguments.

</details>

<details><summary>Task 4</summary>

`apply` gets all the arguments in one array, and `book` needs exactly a number, then a string. `(string | number)[]` could hold anything, in any order, any length: a tuple `[number, string]` says exactly that.

</details>
