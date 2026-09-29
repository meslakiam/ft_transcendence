# 03.11 — Objects: Apartment listing

> **Main topic:** objects as `key: value` pairs, why they beat arrays for structured data, and values of any type (arrays, objects, expressions) — [JS_S03.md §11](../../../md/JS_S03.md#11-objects)
> **Also uses:** reading with the dot (S03 §12), functions (S03 §2), ternary (S02 §21), `join` (S11 §1)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A rental website stores its apartments. The old code used an array, and nobody remembers what `[4]` means. You rewrite the data as an object, put an array and another object inside it, write one function that prints any listing, and discover what happens when you ask an object for a key it doesn't have.

## Revise first (10 min)

- [S03 §11 Objects](../../../md/JS_S03.md#11-objects): the same data as an array and as an object, "order does not matter", values of any type.
- [S03 §12](../../../md/JS_S03.md#12-dot-vs-bracket-notation): reading a property with the dot (the details are in the next exercise).

## Starting point

- `script.js`: the old array `flatArray`, and one `// TODO Task N` marker per task.
- `index.html`: a listing card (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — The array problem

Log `flatArray[4]` and `flatArray[2]`. Then write in a comment what each one means. Could you know it without reading the whole array? What happens to `flatArray[4]` if someone adds the number of bathrooms at index 3?

### Task 2 — The same data as an object

Create `apartment` with the same data and these keys: `city`, `district`, `rooms`, `areaM2`, `rent`, `isFurnished`, `features`. Write the keys in a **different order** than the array: start with `rent`.

Log 2 values by name:

```
4500
Rabat
```

Write in a comment why the order of the keys doesn't matter here, when it matters so much in the array.

### Task 3 — Values of any type

Add 2 more properties **inside** the object literal (not after it):
- `owner`: an **object** with `name` = `'Mr. Tazi'` and `phone` = `'0612345678'`
- `yearlyRent`: the expression `4500 * 12`, like `age: 2037 - 1991` in the lesson

Log:

```
Owner: Mr. Tazi · 0612345678
Features: 3 · the first one is wifi
Yearly rent: 54000
```

`yearlyRent` repeats the number `4500`. Write in a comment what goes wrong if the rent changes to `4800` and someone forgets `yearlyRent`. (§13 fixes this with a method.)

### Task 4 — One function for every listing

Write `printListing(listing)`. It takes **any** apartment object and logs 5 lines. `furnished` shows `yes` or `no`:

```
🏠 3-room apartment in Agdal, Rabat
85 m² · furnished: yes
Rent: 4500 DH / month (54000 DH / year)
Features: wifi, balcony, parking (3)
Owner: Mr. Tazi · 0612345678
```

Then create a second object `studio` with the **same keys**: Casablanca, Maarif, 1 room, 32 m², 3200 DH, not furnished, features `['wifi']`, owner `Ms. Bennis` / `0698765432`, yearly rent `3200 * 12`. Call `printListing(studio)`:

```
🏠 1-room apartment in Maarif, Casablanca
32 m² · furnished: no
Rent: 3200 DH / month (38400 DH / year)
Features: wifi (1)
Owner: Ms. Bennis · 0698765432
```

### Task 5 — Keys that don't exist

Log `apartment.pool` and `apartment.Rent` (capital R):

```
pool: undefined
Rent: undefined
```

Write in a comment: why is there no error? Why is the typo `Rent` more dangerous than a typo in a variable name, even in strict mode?

## Rules

- `apartment` and `studio` are created with the object literal `{ }`, all properties inside it.
- `printListing` reads everything from its parameter: no `apartment.` or `studio.` inside it.
- Never type a value in `printListing`'s output: every number and name comes from the object.

## Expected result

```
4500
3
4500
Rabat
Owner: Mr. Tazi · 0612345678
Features: 3 · the first one is wifi
Yearly rent: 54000
🏠 3-room apartment in Agdal, Rabat
85 m² · furnished: yes
Rent: 4500 DH / month (54000 DH / year)
Features: wifi, balcony, parking (3)
Owner: Mr. Tazi · 0612345678
🏠 1-room apartment in Maarif, Casablanca
32 m² · furnished: no
Rent: 3200 DH / month (38400 DH / year)
Features: wifi (1)
Owner: Ms. Bennis · 0698765432
pool: undefined
Rent: undefined
```

## Done when

- [ ] Task 1: the 2 values, and the "what does it mean" comment
- [ ] Task 2: the object with `rent` first, and why order doesn't matter
- [ ] Task 3: a nested object, an expression value, the 3 lines, and the `yearlyRent` risk
- [ ] Task 4: `printListing` works for both objects
- [ ] Task 5: `undefined` for missing keys, and the "why more dangerous" answer
- [ ] Rules: `printListing` only uses its parameter

## Bonus (optional)

Log `Object.keys(apartment).length` (S09 §12) to count the properties. Then compare `apartment.features.length` with `Object.keys(apartment).length`: one counts elements of an array, the other counts keys of an object. Also try `console.log(apartment)` and look at how the console shows the nested `owner` object.

## Hints

<details><summary>Task 1</summary>

In an array, the meaning of each value is only its **position**. Insert one value, and every index after it moves.

</details>

<details><summary>Task 3</summary>

`apartment.owner` is an object, so `apartment.owner.name` reads inside it. `apartment.features` is an array, so `apartment.features[0]` and `apartment.features.length` work on it.

</details>

<details><summary>Task 4</summary>

`listing.isFurnished ? 'yes' : 'no'` inside the template literal. The features line: `listing.features.join(', ')`.

</details>

<details><summary>Task 5</summary>

Reading a missing property gives `undefined`, never an error ([S03 §12](../../../md/JS_S03.md#12-dot-vs-bracket-notation), the rule at the end). Strict mode catches a wrong **variable** name, but not a wrong **property** name.

</details>
