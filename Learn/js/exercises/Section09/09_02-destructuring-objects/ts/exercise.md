# 09.02 TS — Typed Objects You Take Apart: Guest profile & bookings, typed

> **TS part of:** [09.02 — Destructuring Objects](../exercise.md) (the same guest and bookings; do the JS part first)
> **Main topic:** destructuring only accepts property names the type knows, so the API type must list the fields that **may** come as optional (`?`); a colon renames, it's never a type; and a typed options object catches the missing, misspelled or wrong option that JavaScript silently replaced with a default — [TS_S05.md §7](../../../../../ts/md/TS_S05.md#object-destructuring), [TS_S02.md §14](../../../../../ts/md/TS_S02.md#optional-properties)
> **Also uses:** object type aliases (TS_S02 §9), literal types (TS_S02 §8), return types (TS_S02 §10), missing and misspelled properties in a typed object (TS_S04 §7, TS_S06 §11)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The hotel app takes the guest's data apart again, now with an `ApiUser` type. In the JS part, a misspelled property name gave `undefined` and a default hid it. Here the compiler refuses a name the type doesn't know, so the fields the API **sometimes** sends must be in the type, as optional. Then the `createBooking` options object gets a type: a forgotten guest, a typo in an option name and a room that doesn't exist all become errors. You train typing the objects you destructure.

## Revise first (10 min)

- [TS_S05 §7 Object destructuring](../../../../../ts/md/TS_S05.md#object-destructuring) and [Renaming with a colon](../../../../../ts/md/TS_S05.md#renaming-with-a-colon) (the warning).
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties).
- [TS_S04 §7 Compiling & Running the Calculator](../../../../../ts/md/TS_S04.md#7-compiling--running-the-calculator): an explicit type on an object catches a missing or misspelled property.
- [JS S09 §2 Destructuring Objects](../../../../md/JS_S09.md#2-destructuring-objects).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `apiUser` object of the JS part, **without** a type, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the guest page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_02-destructuring-objects/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A type for the API data, then by name

1. Create `type Geo`, `type Address` (with a `geo`) and `type ApiUser` (with an `address` and the `preferences` object). Give `apiUser` the type `ApiUser`.
2. Like the JS part, take `fullName` and `email` in one line:

```
Nadia Berrada <nadia@example.ma>
```

3. Write `const { fullname } = apiUser;` (lower-case `n`) once: write the error. In the JS part, what would `fullname` have been, and what would the line print? Remove it.

### Task 2 — Rename, and the colon that is not a type

1. Like the JS part: `id` as `userId`, `fullName` as `displayName`:

```
User #4812: Nadia Berrada
```

2. Write `const { id: number } = apiUser;` once, as if `number` were a type. Run `tsc`: what does it say? Hover over `number`: what is it? Remove the line, and write in a comment where a type goes in a destructuring line.

### Task 3 — Defaults need optional properties

1. Like the JS part, in one line: `phone` (default `'no phone'`), `role` (default `'guest'`), `email` renamed to `mail` with a default `'none'`. Run `tsc`: write the 2 errors.
2. In the JS part, the defaults handled the missing fields. Here, the type must say that the API **may** send them: add `phone` (a string) and `role` (a new `type Role = 'guest' | 'staff' | 'admin'`) to `ApiUser`, both **optional**. Run `tsc`.
3. Hover over `phone` and `role`. Then take `role` once **without** a default and hover again. What does the default change in the type?

```
Phone: no phone · role: guest · email: nadia@example.ma
```

### Task 4 — Nested

In one line, the `city`, and `lat` and `lng` from inside `geo`:

```
Tangier (35.76, -5.83)
```

Misspell `lng` as `lon` once: write the error. In the JS part, what would the line have printed?

### Task 5 — Existing variables

`let lastCity = 'Rabat', lastZip = '10000';`. Like the JS part, write the destructuring **without** `( )` first. Run `tsc`: write the 2 errors. What does the second message tell you to do? Fix it:

```
Last known: Tangier 90000
```

### Task 6 — A typed options object

1. Create `type RoomType = 'standard' | 'suite' | 'family';` and `type BookingOptions`: `guest` (required), and `room`, `nights`, `breakfast` (all optional).
2. Write `createBooking`, destructuring a `BookingOptions` in the parameter list with the defaults of the JS part, and the return type `string`:

```
Nadia: standard room, 3 nights, breakfast included
Omar: suite room, 1 night, no breakfast
```

3. Break it on purpose, one call at a time. Write each error, then remove the call:
   - `createBooking({ room: 'suite' })` (no guest)
   - `createBooking({ guest: 'Omar', rooom: 'suite' })`. What would the JS part have returned for this call?
   - `createBooking({ guest: 'Omar', room: 'penthouse' })`
4. Write in a comment 2 advantages of the options object, like the JS part, plus one that only TypeScript gives you.

## Rules

- No `any`, and no `apiUser.something` reads to build the logs: destructuring only.
- Tasks 1–5: one destructuring line each.
- The optional fields are optional in the type (`?`), not removed from it.
- `createBooking` has a typed parameter and the return type `string`; it doesn't log.

## Expected result

`tsc` prints nothing. **Console:**

```
Nadia Berrada <nadia@example.ma>
User #4812: Nadia Berrada
Phone: no phone · role: guest · email: nadia@example.ma
Tangier (35.76, -5.83)
Last known: Tangier 90000
Nadia: standard room, 3 nights, breakfast included
Omar: suite room, 1 night, no breakfast
```

## Done when

- [ ] Task 1: `ApiUser`, by name, the `fullname` error
- [ ] Task 2: rename, and what `{ id: number }` really does
- [ ] Task 3: the 2 errors, `phone?` and `role?`, the types with and without a default
- [ ] Task 4: nested in one line, the `lon` error
- [ ] Task 5: the 2 errors without `( )`, then fixed
- [ ] Task 6: `BookingOptions`, the 3 errors, and the advantages
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, call `createBooking()` with no argument: write the error. Make it work: the whole parameter gets the default `= {}`, `guest` the default `'Guest'`, and the parameter type must then allow a missing `guest` (one utility type from [TS_S10 §15](../../../../../ts/md/TS_S10.md#the-most-common-ones) does it). Expected: `Guest: standard room, 1 night, no breakfast`.

## Hints

<details><summary>Task 2</summary>

After a colon in a destructuring pattern comes a **new name** ([TS_S05 §7](../../../../../ts/md/TS_S05.md#renaming-with-a-colon), the warning). `number` isn't a reserved word, so it's a perfectly good constant name. A type goes after the whole pattern: `const { … }: SomeType = …`.

</details>

<details><summary>Task 3</summary>

Destructuring a property that isn't in the type is the same error as reading it with a dot. `phone?: string` means "a string, or not there at all": without a default the constant is `string | undefined`; the default replaces `undefined`.

</details>

<details><summary>Task 5</summary>

The message explains what happened: the line starts with `{`, so it's read as a block of statements, and the `=` after it makes no sense. Wrap the whole assignment in `( )`.

</details>

<details><summary>Task 6</summary>

`function createBooking({ guest, room = 'standard', nights = 1, breakfast = false }: BookingOptions): string`. The type goes after the whole `{ }`. An object literal passed straight to a typed parameter can't have properties the type doesn't know: that's how the typo is caught.

</details>
