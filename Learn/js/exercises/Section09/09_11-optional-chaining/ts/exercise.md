# 09.11 TS — `?.` Where the Type Says "Maybe": Users with missing data, typed

> **TS part of:** [09.11 — Optional Chaining](../exercise.md) (the same users and pharmacy hours; do the JS part first)
> **Main topic:** with optional properties in the `User` type, the deep read that crashed in JavaScript is a compile error, `?.` and `??` give a typed default, and `!` silences the compiler without fixing anything; an index read (`list[0]`, `hours[day]` on a `Record<string, …>`) is trusted by default, so the type must say when a key may be missing — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining), [TS_S02.md §14](../../../../../ts/md/TS_S02.md#optional-properties)
> **Also uses:** `??` (TS_S02 §15), `!` (TS_S02 §11), function types for methods (TS_S02 §10), `Partial` & `Record` (TS_S10 §15), `as const` (TS_S07 §10)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You read the incomplete user data again, with a `User` type that says what may be missing. The crash of the JS part never reaches the browser: `tsc` refuses the deep read. With `?.` and `??`, each value gets a clear default, and TypeScript checks that the default removes `undefined`. Then you find 2 places where the types trust you too much: an empty array, and a `Record` with string keys. You fix the second one with a precise type, and compare `?.` with `!`. You train putting "maybe" into types, and `?.` exactly where they say it.

## Revise first (10 min)

- [TS_S02 §11 The `?.` operator](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining) and [the `!` operator](../../../../../ts/md/TS_S02.md#the--operator-this-is-not-null).
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties).
- [TS_S10 §15 `Partial` and `Record`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [JS S09 §11 Optional Chaining](../../../../md/JS_S09.md#11-optional-chaining-).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `users`, `days` and `pharmacyHours` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the users page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_11-optional-chaining/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The crash, found before the code runs

1. Create `type Geo`, `type Address` (a `city`, an **optional** `geo`) and `type User`: a `name`, an optional `address`, optional `phones`, and an optional `greet` method (a function type that returns a `string`). Give `users` the type `User[]`.
2. Write `console.log(users[1].address.geo.lat);` once. Run `tsc`: write the errors. Answer: why don't you need `try...catch` to find this bug here? Remove the line.
3. Like the JS part, write the old fix for Omar with `if` and `&&`. It compiles: each `&&` check narrows the next part.

```
Old way: no location
```

### Task 2 — `?.` on properties

Like the JS part, loop over `users` and log the city and the latitude with `?.` and `??`. Hover over `u.address?.geo?.lat`, then over the whole expression with `?? 'no location'`:

```
Sara: Rabat · lat 34.02
Omar: Fès · lat no location
Lina: unknown city · lat no location
```

### Task 3 — `?.` on methods and arrays

1. Like the JS part, call `greet` only if it exists, and read the first phone. Hover over `u.greet?.()`:

```
Sara: Hi, I'm Sara · phone 0612345678
Omar: no greeting · phone no phone
Lina: no greeting · phone no phone
```

2. Write in a comment why Lina still gets `no phone`.
3. Create `const emptyList: { name: string }[] = [];` and write `console.log(emptyList[0].name);` once. Does it compile? What happens when it runs? Write why TypeScript trusts `emptyList[0]`. Then read it safely:

```
List empty
```

### Task 4 — `?.[]` with a dynamic key

1. Loop over `days` and read `pharmacyHours[day]` like the JS part: write the error.
2. Give `pharmacyHours` the type `Record<string, Hours>` (with `type Hours = { open: number; close: number };`). Write `pharmacyHours[day].open` (no `?.`) once: does it compile? What happens for `mon` when it runs?
3. Make the type precise instead: `as const` on `days`, `type Day = (typeof days)[number];`, and `Partial<Record<Day, Hours>>`. Write `pharmacyHours[day].open` again: write the error. Now use `?.` and `??`:

```
mon: closed
tue: closed
wed: closed
thu: 12
fri: 11
sat: 0
sun: closed
```

What would `||` have shown for `sat`?

### Task 5 — When not to use `?.`, and why not `!`

Answer in comments:
1. Hover over `users`. Can `users?.length` ever stop at the `?.`? What does the type tell you about where `?.` is needed?
2. Write `console.log(users[1].address!.geo!.lat);` once. Does it compile? What happens when it runs? Compare `?.`, `!` and a crash: which one hides the bug, which one moves it?
3. One rule for `?.` in a TypeScript project.

## Rules

- No `any`, no `as` (except `as const`), and no `!` in the final code.
- Tasks 2–4: no `if` and no `&&` checks: `?.` and `??` only.
- Every missing value shows a clear default, never `undefined`.

## Expected result

`tsc` prints nothing. **Console:**

```
Old way: no location
Sara: Rabat · lat 34.02
Omar: Fès · lat no location
Lina: unknown city · lat no location
Sara: Hi, I'm Sara · phone 0612345678
Omar: no greeting · phone no phone
Lina: no greeting · phone no phone
List empty
mon: closed
tue: closed
wed: closed
thu: 12
fri: 11
sat: 0
sun: closed
```

The JS part's `TypeError` line is gone: that line doesn't compile anymore.

## Done when

- [ ] Task 1: the 3 types, the crash as compile errors, the old `&&` fix
- [ ] Task 2: `?.` + `??`, and the 2 hovers
- [ ] Task 3: `?.()`, `?.[0]`, Lina's case, and the empty list that compiles
- [ ] Task 4: the 3 versions of `pharmacyHours`, and `0` kept
- [ ] Task 5: when `?.` is useless, and what `!` does
- [ ] Rules: no `any`, no `!`, `tsc` gives 0 errors

## Bonus (optional)

Turn on `"noUncheckedIndexedAccess": true` in `tsconfig.json` ([TS_S03 §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson)) and run `tsc`. Which of your lines report errors now, and why each one? (`emptyList[0].name` from Task 3 would be one of them.) Fix them with `?.`, `??` or a check, or turn the option off again and write which version of the file you prefer.

## Hints

<details><summary>Task 1</summary>

`address` is optional, so `users[1].address` is `Address | undefined`: reading `.geo` from it is an error, and the same for `.geo` → `.lat`. The compiler stops the build, so the crash never reaches the browser.

</details>

<details><summary>Task 3</summary>

Lina's `phones` exists, so `?.` doesn't stop: `[0]` of an empty array is `undefined` when the code runs. For TypeScript, reading `[0]` of a `string[]` gives a `string`: it doesn't know the length of an array.

</details>

<details><summary>Task 4</summary>

`Record<string, Hours>` promises a `Hours` for **every** string key, so TypeScript believes `pharmacyHours.mon` exists. `Partial<Record<Day, Hours>>` says each day **may** be missing, so `pharmacyHours[day]` is `Hours | undefined`.

</details>

<details><summary>Task 5</summary>

`!` tells TypeScript "this is not `undefined`, trust me": the error disappears, the bug stays, and the crash happens later, when the code runs ([TS_S02 §11](../../../../../ts/md/TS_S02.md#the--operator-this-is-not-null), the warning).

</details>
