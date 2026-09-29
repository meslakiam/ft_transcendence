# 10.06 — `call` and `apply`: Bus seat booking

> **Main topic:** a method copied out of its object loses `this`; `fn.call(thisArg, a, b)` calls it **now** with the `this` you choose; `fn.apply(thisArg, [a, b])` does the same with an array of arguments; modern code uses `call` + spread instead of `apply` — [JS_S10.md §6](../../../md/JS_S10.md#6-call-and-apply)
> **Also uses:** `this` (S08 §8–9), spread (S09 §3), `for-of` (S09 §9)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

3 bus companies share a booking system. Only CTM has the `book` method, and you don't want to copy it into the others. With `call` and `apply`, the **same** function books seats for any company, because you tell it which object `this` is at each call.

## Revise first (10 min)

- [S10 §6 call and apply](../../../md/JS_S10.md#6-call-and-apply): `lufthansa.book`, the `TypeError`, `call`, `apply`, and "modern JS".
- [S08 §9](../../../md/JS_S08.md#9-this-in-practice): a method taken out of its object.

## Starting point

- `script.js`: `ctm` (with a TODO for its method), `supratours` and `pullman` (data only), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The `book` method

Add `book(tripNum, name)` to `ctm` (method shorthand). It logs `'<name> booked a seat on <company> trip <code><tripNum>'` and pushes `{ trip: '<code><tripNum>', name }` into `this.bookings`. Call it:

```
Nadia booked a seat on CTM trip CT101
```

### Task 2 — The method taken out

`const book = ctm.book;`. Call `book(45, 'Omar')` inside `try { … } catch (e) { … }` and log the error:

```
TypeError: Cannot read properties of undefined (reading 'company')
```

Why is `this` `undefined` here?

### Task 3 — `call`

Book with `call`, choosing the company each time:
- Omar on Supratours trip 45
- Lina on Pullman trip 7
- Sara on CTM trip 220

```
Omar booked a seat on Supratours trip ST45
Lina booked a seat on Pullman du Sud trip PS7
Sara booked a seat on CTM trip CT220
```

### Task 4 — `apply`, and the modern way

The booking form gives the data as an array: `const tripData = [12, 'Karim'];`. Book it on Supratours with `apply`. Then book `[8, 'Hind']` on Pullman with `call` and **spread** instead:

```
Karim booked a seat on Supratours trip ST12
Hind booked a seat on Pullman du Sud trip PS8
```

### Task 5 — Every company's bookings

Loop over the 3 companies and list their bookings:

```
CTM: CT101 Nadia, CT220 Sara
Supratours: ST45 Omar, ST12 Karim
Pullman du Sud: PS7 Lina, PS8 Hind
```

Write in a comment: the `bookings` array of `supratours` was filled by a function that lives in `ctm`. How?

### Task 6 — `apply` with a built-in function

Before spread existed, `apply` was used to pass an array to `Math.max`. `this` doesn't matter there, so pass `null`:

```
Max (apply): 180 · Max (spread): 180
```

(With `const prices = [120, 95, 180, 60];`.)

## Rules

- `book` is written **once**, in `ctm`.
- Tasks 3–4: `call` / `apply` only, never `supratours.book = …`.

## Expected result

```
Nadia booked a seat on CTM trip CT101
TypeError: Cannot read properties of undefined (reading 'company')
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

## Done when

- [ ] Task 1: `book` with `this`
- [ ] Task 2: the lost `this`
- [ ] Task 3: 3 bookings with `call`
- [ ] Task 4: `apply`, and `call` + spread
- [ ] Task 5: the lists, and how `supratours` got its bookings
- [ ] Task 6: `Math.max` with `apply` and with spread

## Bonus (optional)

Test the booking system without a real company: `book.call({ company: 'Test Bus', code: 'TB', bookings: [] }, 1, 'Tester')`. This is the trick of the poll challenge's bonus (§8). When is it useful?

## Hints

<details><summary>Task 2</summary>

`book(…)` is a simple call: no object before the dot. In strict mode, `this` is `undefined`.

</details>

<details><summary>Task 3</summary>

`book.call(supratours, 45, 'Omar')`: the first argument becomes `this`, the others are the normal arguments.

</details>

<details><summary>Task 4</summary>

`book.apply(supratours, tripData)` = `book.call(supratours, ...tripData)`.

</details>

<details><summary>Task 5</summary>

Inside `book`, `this.bookings` is the `bookings` of whatever object `this` is at that call.

</details>
