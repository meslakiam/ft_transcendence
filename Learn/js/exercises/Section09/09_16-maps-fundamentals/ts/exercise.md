# 09.16 TS — `Map<K, V>`: Marina Parking, typed

> **TS part of:** [09.16 — Maps: Fundamentals](../exercise.md) (the same garage, cars and spot buttons; do the JS part first)
> **Main topic:** a `Map` has 2 placeholders, `Map<K, V>`: an empty `new Map()` is a `Map<any, any>` where everything compiles, one Map for every kind of data gives union types that make each `get` painful, so you use one Map per kind of key; `get` always returns `V | undefined`, even after `has`; and the object-key collision of the JS part is a compile error — [TS_S08.md §6](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters), [TS_S08.md §9](../../../../../ts/md/TS_S08.md#9-generic-classes--interfaces)
> **Also uses:** possibly `undefined` & `??` (TS_S02 §11, §15), object type aliases (TS_S02 §9), typed DOM selection (TS_S15 §5), `dom.iterable` (TS_S03 §8)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You build the parking garage's Maps again and read their 2 types: the keys and the values. The JS part's single Map holds everything (names, numbers, booleans): typed honestly, every `get` becomes a union that may be `undefined`, and the opening-hours check doesn't compile. So you split the data the TypeScript way: a typed object for the fixed settings, and one small Map per kind of key. The cars and the spot buttons become Map keys with exact types, and the `[object Object]` collision of the JS part never compiles. You train choosing `K` and `V`, and handling `undefined` from `get`.

## Revise first (10 min)

- [TS_S08 §6 Multiple generic parameters](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters) and [§9 Generic classes](../../../../../ts/md/TS_S08.md#9-generic-classes--interfaces).
- [TS_S02 §15 Nullish Coalescing](../../../../../ts/md/TS_S02.md#15-nullish-coalescing).
- [TS_S15 §5 The project folder](../../../../../ts/md/TS_S15.md#the-project-folder): `querySelector<HTMLDivElement>`.
- [JS S09 §16 Maps: Fundamentals](../../../../md/JS_S09.md#16-maps-fundamentals).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). Its `lib` also has `dom.iterable`, so `for-of` works on `querySelectorAll` lists in TypeScript 5 too (tsc 7's `dom` already includes it: [TS_S03 §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson)).
- `src/app.ts`: `carA` and `carB` of the JS part, **without** a type, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the garage page of the JS part (`../style.css`): 3 `.spot` buttons and `.info`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_16-maps-fundamentals/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The garage chain, and `Map<any, any>`

1. Like the JS part, `garage = new Map()` and the chain of 8 `.set(…)`:

```
Marina Parking · 8 entries
```

2. Hover over `garage`: what are `K` and `V`? Write `garage.get('nmae').toUpperCase();` once: does it compile? What happens when it runs? Remove it.

### Task 2 — Typed, but mixed

1. Set the 2 types at `new`: keys `string | number | boolean`, values `string | number`. Run `tsc`: the chain still compiles.
2. Write the 12h line of the JS part's Task 3: `garage.get(hour >= garage.get('open') && hour < garage.get('close'))`. Run `tsc`: write the errors. Answer in a comment: why does one Map for every kind of data make each `get` so hard to use?

### Task 3 — One structure per kind of data

1. The settings have fixed names: create `type GarageSettings` (`name`, `floors`, `open`, `close`) and a `settings` object of that type.
2. Create `floorNames` and `messages` with the array-of-pairs syntax, from the floor and boolean entries of the garage. Hover over both: which `K` and `V` did TypeScript infer?
3. Write `floorNames.get('1')` once: write the error. What did the JS part log for `get('1')`?
4. Like the JS part, with `floorNames` and `messages`, and `??` for a missing message:

```
get(1): Floor 1: small cars
6h → Closed ⛔
12h → Open 🅿️
23h → Closed ⛔
```

### Task 4 — `has`, `delete`, `size`

1. Inside `if (floorNames.has(1)) { … }`, hover over `floorNames.get(1)`. Why is `undefined` still there? Write the safe pattern instead: store `get`'s result in a constant, then check it.
2. With `floorNames`:

```
has floor 1: true
after delete: size 1 · has 2: false
```

### Task 5 — Objects as keys: Map vs object

1. Create `type Car` and give `carA` and `carB` that type. Build `spots` with the array-of-pairs syntax and hover over it. Then:

```
carA parks at A-12 · a copy of carA: undefined
```

Use `{ ...carA }` for the copy. Does it compile? Why can't the type see that it's another object?
2. Like the JS part, try `const obj = {}; obj[carA] = 'A-12';` once: write the error. What happened in the JS part with this line? Remove it.

### Task 6 — DOM elements as keys

1. Select the buttons with `querySelectorAll<HTMLButtonElement>`, and `.info` with its element type (check it for `null`). Create `spotInfo` as a `Map<HTMLButtonElement, string>` and fill it like the JS part.
2. One click listener per button, with `for-of`. Write `info.textContent = spotInfo.get(button);` first: write the error. Fix it with `??` and the text `'Unknown spot'`.

| Click | `.info` |
|---|---|
| A-12 | `Clio · since 08:40` |
| B-07 | `Free` |
| C-03 | `Duster · since 10:15` |

## Rules

- No `any`, no `as`, no `!`.
- Every Map has known types: set at `new`, or inferred from the pairs.
- Task 6: the texts are stored in the Map, keyed by the elements; the handler only reads the Map.

## Expected result

`tsc` prints nothing. **Console:**

```
Marina Parking · 8 entries
get(1): Floor 1: small cars
6h → Closed ⛔
12h → Open 🅿️
23h → Closed ⛔
has floor 1: true
after delete: size 1 · has 2: false
carA parks at A-12 · a copy of carA: undefined
```

**Page:** the 3 rows of the Task 6 table.

## Done when

- [ ] Task 1: the chain, `Map<any, any>`, the `nmae` line that compiles
- [ ] Task 2: the typed mixed Map, and the errors of the hours check
- [ ] Task 3: `GarageSettings`, 2 inferred Maps, the `'1'` error, the hours with a boolean key
- [ ] Task 4: `get` after `has`, and the safe pattern
- [ ] Task 5: `Map<Car, string>`, the copy, the object-key error
- [ ] Task 6: typed elements as keys, the `textContent` error and `??`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, make a free spot bookable: on click, if the text is `'Free'`, ask for a car model with `prompt`, store `` `${model} · just now` `` with `set`, and show it. Hover over `prompt`'s return type: which case must you handle before calling `set`?

## Hints

<details><summary>Task 1</summary>

`new Map()` gets no pairs and no `<…>`: TypeScript uses `any` for both placeholders, and `any` turns the type checks off.

</details>

<details><summary>Task 2</summary>

Every `get` returns `V | undefined`: TypeScript can't know which keys you've set. With mixed values, `garage.get('open')` is `string | number | undefined`, and `>=` needs numbers.

</details>

<details><summary>Task 4</summary>

`has` and `get` are 2 separate method calls: TypeScript doesn't connect them. `const name = floorNames.get(1); if (name !== undefined) { … }` narrows the value itself.

</details>

<details><summary>Task 5</summary>

`{ ...carA }` has the same type as `carA`: types describe shapes. A Map compares keys by reference when the code runs. An object needs `string` keys (or numbers), so TypeScript refuses a `Car` as a key, where JavaScript turned it into `'[object Object]'`.

</details>
