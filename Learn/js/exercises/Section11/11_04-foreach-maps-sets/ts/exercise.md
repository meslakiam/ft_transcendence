# 11.04 TS — `forEach` Callbacks of Maps and Sets: Travel log, typed

> **TS part of:** [11.04 — `forEach` with Maps and Sets](../exercise.md) (the same dial codes and trips; do the JS part first)
> **Main topic:** a Map's `forEach` callback is `(value: V, key: K, map: Map<K, V>)`, so with different key and value types, the wrong order (key first) is caught as soon as you use the "key"; a Set's callback is `(value: T, value2: T, set: Set<T>)`; and with `noUnusedParameters` on, an unused parameter is an error unless its name starts with `_` — [TS_S08.md §6](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters), [TS_S12.md §4](../../../../../ts/md/TS_S12.md#_-i-know-i-get-this-argument-but-i-dont-need-it)
> **Also uses:** literal types (TS_S02 §8), `Map<K, V>` & `Set<T>` (09.14–09.16 TS), code quality checks (TS_S03 §7), `??` (TS_S02 §15)
> **Time:** ~30 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You loop over the travel log's Map and Set again, with country codes as a literal union. The JS part warned "careful: the value comes first"; here the types check it for you: in the wrong order, the parameter you call `country` is a dial code, a `string`, and the Map refuses it as a key. The Set's strange 2nd parameter shows up in its type, and the `_` name gets a real job: a project with `noUnusedParameters` accepts it, and refuses any other unused name. You train reading callback signatures from their types.

## Revise first (10 min)

- [TS_S08 §6 Multiple generic parameters](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters).
- [TS_S12 §4 `_`: "I know I get this argument, but I don't need it"](../../../../../ts/md/TS_S12.md#_-i-know-i-get-this-argument-but-i-dont-need-it).
- [TS_S03 §7 Code Quality Checks](../../../../../ts/md/TS_S03.md#7-code-quality-checks): `noUnusedParameters`.
- [JS S11 §4 forEach with Maps and Sets](../../../../md/JS_S11.md#4-foreach-with-maps-and-sets).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). Task 3 adds one option.
- `src/app.ts`: `dialCodes` and `trips` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the travel log page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_04-foreach-maps-sets/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `forEach` on a Map

1. Create `type CountryCode = 'MA' | 'FR' | 'ES' | 'SN';`. Set the Map's types at `new` (keys `CountryCode`, values `string`), and give `trips` the type `CountryCode[]`. Write `'MAR'` in `trips` once: write the error.
2. Write the callback in the **wrong** order first: `(country, code) => …`, and use `dialCodes.get(country)` inside it: write the error. Which type does your `country` have, and why?
3. Fix the order and use all 3 parameters, like the JS part. Hover over them:

```
MA: +212 (4 countries)
FR: +33 (4 countries)
ES: +34 (4 countries)
SN: +221 (4 countries)
```

### Task 2 — `forEach` on a Set: the 2nd parameter

Like the JS part, with `visited` (a Set from `trips`). Hover over the Set's callback parameters: what is the type of the 2nd one?

```
MA / MA → same: true
FR / FR → same: true
SN / SN → same: true
ES / ES → same: true
```

### Task 3 — The throwaway name `_`

1. Add `"noUnusedParameters": true` to `tsconfig.json`.
2. Loop over `visited` with `(country, value2, set)`, using only `country` and `set`: write the error. Rename `value2` to `_`: the error is gone.

```
✈️ MA (+212) · 4 unique
✈️ FR (+33) · 4 unique
✈️ SN (+221) · 4 unique
✈️ ES (+34) · 4 unique
```

Keep the option on for the rest of the exercise.

### Task 4 — Count with a Map, then loop over it

`counts` is a Map from country to number, typed at `new`. Count with `trips.forEach` and `??`, then loop over `counts` with `forEach`:

```
MA: 3 trips
FR: 2 trips
SN: 1 trip
ES: 1 trip
```

### Task 5 — The 3 callback signatures

In a comment, write the `forEach` callback of an **array**, a **Map** and a **Set**, with their **types** this time (as TypeScript shows them when you hover).

## Rules

- No `any`, no `as`.
- `forEach` only (no `for-of`). Every Map and Set has its types.
- `tsc` passes with `noUnusedParameters` on.

## Expected result

`tsc` prints nothing. **Console:**

```
MA: +212 (4 countries)
FR: +33 (4 countries)
ES: +34 (4 countries)
SN: +221 (4 countries)
MA / MA → same: true
FR / FR → same: true
SN / SN → same: true
ES / ES → same: true
✈️ MA (+212) · 4 unique
✈️ FR (+33) · 4 unique
✈️ SN (+221) · 4 unique
✈️ ES (+34) · 4 unique
MA: 3 trips
FR: 2 trips
SN: 1 trip
ES: 1 trip
```

## Done when

- [ ] Task 1: `CountryCode`, the `'MAR'` error, the wrong-order error, the 3 parameter types
- [ ] Task 2: the type of a Set's 2nd parameter
- [ ] Task 3: `noUnusedParameters`, and `_`
- [ ] Task 4: a typed count Map
- [ ] Task 5: the 3 signatures with types
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add `'TN'` (`+216`) to `CountryCode` and to the Map, and log the countries never visited. Which other line of your file needed a change when `CountryCode` got a 5th member? (None should, if everything comes from the types.)

## Hints

<details><summary>Task 1</summary>

The first parameter of a Map's callback is always the **value**, here a `string` like `'+212'`, whatever name you give it. Calling it `country` doesn't make it a `CountryCode`, and `get` only accepts a `CountryCode`.

</details>

<details><summary>Task 2</summary>

A Set has no keys, so it passes each value twice: `(value: CountryCode, value2: CountryCode, set: Set<CountryCode>)`. The same shape for the 3 collections means one callback type fits all of them.

</details>

<details><summary>Task 3</summary>

A parameter in the middle can't be left out: the 3rd one is only reachable through the 2nd. `_` (or any name starting with `_`) tells TypeScript, and the reader, that you know it's there and don't need it.

</details>
