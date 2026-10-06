# 03.11 TS — Object Types: Apartment listing, typed

> **TS part of:** [03.11 — Objects](../exercise.md) (the same 2 listings; do the JS part first)
> **Main topic:** object types: what TypeScript infers from an object, an **object type alias** with a nested object and an array, and the missing or misspelled keys it catches — [TS_S02.md §7](../../../../../ts/md/TS_S02.md#7-object-types--record), [TS_S02.md §9](../../../../../ts/md/TS_S02.md#object-type-aliases)
> **Also uses:** union arrays (TS_S02 §6), optional properties (TS_S02 §14), extra properties (TS_S06 §11), `typeof` in a type (TS_S10 §3), ternary (JS S02 §21), `join` (JS S11 §1)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You turn the apartment array into an object again, and look at it with TypeScript's eyes. For the array, TypeScript knows the values but not what each position **means**. For the object, it knows every key and its type. You write the `Apartment` type once, use it for both listings and for `printListing`, and see TypeScript refuse a listing with a missing key, a misspelled key, or a key typo when you **read** it, the bug that even strict mode couldn't catch in the JS part. You train describing your data with an object type before you use it.

## Revise first (10 min)

- [TS_S02 §7 Object Types](../../../../../ts/md/TS_S02.md#7-object-types--record): inferred and explicit object types, nested objects and arrays.
- [TS_S02 §9 Object type aliases](../../../../../ts/md/TS_S02.md#object-type-aliases).
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties).
- [JS S03 §11 Objects](../../../../md/JS_S03.md#11-objects).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the old array `flatArray`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the listing card of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_11-objects/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The array problem, for TypeScript

1. Log `flatArray[4]` and `flatArray[2]`, like the JS part (`4500`, `3`).
2. Hover over `flatArray` and write its type.
3. The yearly rent is the rent × 12: add `console.log(flatArray[4] * 12);`. Run `tsc` and write the error. Why doesn't TypeScript know that index `4` is the rent? Delete the line.

### Task 2 — The same data as an object

Create `apartment` like the JS part (`city`, `district`, `rooms`, `areaM2`, `rent`, `isFurnished`, `features`), starting with `rent`, with **no** type annotation. Hover over it and write the inferred type. Log 2 values by name:

```
4500
Rabat
```

Then multiply `apartment.rent` by 12 in a `console.log` for a moment: no error. What does TypeScript know now that it didn't know with the array? Delete the line.

### Task 3 — Values of any type

Add `owner` (an object with `name` = `'Mr. Tazi'` and `phone` = `'0612345678'`) and `yearlyRent` (`4500 * 12`) **inside** the object literal. Hover over `apartment.owner` and write its type. Log:

```
Owner: Mr. Tazi · 0612345678
Features: 3 · the first one is wifi
Yearly rent: 54000
```

### Task 4 — One type for every listing

1. Above `apartment`, write the type alias `Apartment` by hand, with all 9 keys. `owner` is a nested object type, `features` an array of strings.
2. Give `apartment` the type `Apartment`.
3. Write `printListing(listing: Apartment): void`. It logs the 5 lines of the JS part (`furnished` shows `yes` or `no`):

```
🏠 3-room apartment in Agdal, Rabat
85 m² · furnished: yes
Rent: 4500 DH / month (54000 DH / year)
Features: wifi, balcony, parking (3)
Owner: Mr. Tazi · 0612345678
```

4. Create `studio: Apartment` (Casablanca, Maarif, 1 room, 32 m², 3200 DH, not furnished, `['wifi']`, `Ms. Bennis` / `0698765432`, `3200 * 12`) and call `printListing(studio)`:

```
🏠 1-room apartment in Maarif, Casablanca
32 m² · furnished: no
Rent: 3200 DH / month (38400 DH / year)
Features: wifi (1)
Owner: Ms. Bennis · 0698765432
```

5. Break `studio` **one change at a time**. Run `tsc`, write the error, then undo:
   - leave out `owner`
   - write `isFurnised` instead of `isFurnished`
   - write the rent as `'3200'`

### Task 5 — Keys that don't exist

1. Add ``console.log(`pool: ${apartment.pool}`);`` and ``console.log(`Rent: ${apartment.Rent}`);``, like the JS part. Run `tsc` and write both errors. In the JS part, even strict mode said nothing: compare.
2. Some apartments have a pool, some don't. Add an **optional** `pool` property (a boolean) to `Apartment`. Run `tsc`: which error is gone? Hover over `apartment.pool` and write its type.
3. Delete the `Rent` line: a typo stays a typo. The console ends with:

```
pool: undefined
```

## Rules

- `apartment` and `studio` are created with `{ }`, all properties inside it, and both have the type `Apartment`.
- `printListing` reads everything from its parameter: no `apartment.` or `studio.` inside it.
- No `any`. Every value printed comes from an object.

## Expected result

`tsc` prints nothing. **Console:**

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
```

## Done when

- [ ] Task 1: the 2 values, the array's type, and the `* 12` error explained
- [ ] Task 2: the inferred object type, and what TypeScript knows now
- [ ] Task 3: the nested type of `owner`, and the 3 lines
- [ ] Task 4: `Apartment` written once, both listings typed, `printListing`, and the 3 errors
- [ ] Task 5: the 2 errors JavaScript can't give, the optional `pool`, and its type
- [ ] Rules: `printListing` only uses its parameter, no `any`, `tsc` gives 0 errors

## Bonus (optional)

You wrote `Apartment` by hand, but you already had a value with that shape. Comment out your type and write `type Apartment = typeof apartment;` instead ([TS_S10 §3](../../../../../ts/md/TS_S10.md#3-typeof--a-more-useful-example)), with `apartment` back to no annotation. Run `tsc`. What do you lose? (Look at `pool`.) Which way would you choose here, and when is the other one better? Put your hand-written type back.

## Hints

<details><summary>Task 1</summary>

An array type is "values of these types, in any position": the type of `flatArray[4]` is the whole union, so TypeScript can't allow `*` on it ([TS_S02 §6](../../../../../ts/md/TS_S02.md#arrays-explicit)).

</details>

<details><summary>Task 3</summary>

TypeScript checks "all the way down": nested objects and arrays get their own types ([TS_S02 §7](../../../../../ts/md/TS_S02.md#explicit-object-types)).

</details>

<details><summary>Task 4</summary>

```ts
type Apartment = {
  rent: number;
  owner: { name: string; phone: string };
  // …
};
```

An object literal written where an `Apartment` is expected needs **all** the keys, with the right types, and **no** unknown key ([TS_S06 §11](../../../../../ts/md/TS_S06.md#11-interfaces-as-object-types), the note: the same goes for `type`).

</details>

<details><summary>Task 5</summary>

`TS2551` means "this key doesn't exist, did you mean this one?". An optional property may be missing, so reading it gives its type `| undefined` ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-properties)).

</details>
