# 09.16 — Maps: Fundamentals: Marina Parking

> **Main topic:** `Map`: a key → value store where keys can be **any type** (numbers, booleans, objects, DOM elements); `set` (chainable), `get`, `has`, `delete`, `size` — [JS_S09.md §16](../../../md/JS_S09.md#16-maps-fundamentals)
> **Also uses:** `&&` (S02 §17), `Object.keys` (S09 §12), click events and `querySelectorAll` (S07 §2–3)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A parking garage stores its settings, its floors (numbered keys), its open/closed messages (boolean keys), the parked cars (object keys), and the spot buttons on the page (element keys), all in Maps. You see what a Map can do that an object can't: an object turns every key into a **string**, a Map keeps the key as it is.

## Revise first (10 min)

- [S09 §16 Maps: Fundamentals](../../../md/JS_S09.md#16-maps-fundamentals): the chain of `set`, `get` with different key types, the "compute a boolean, use it as the key" trick, and objects as keys.

## Starting point

- `index.html`: 3 `.spot` buttons (`A-12`, `B-07`, `C-03`) and a `.info` paragraph. It loads `script.js` with `defer`.
- `script.js`: 2 car objects (`carA`, `carB`) and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — Build the garage with a chain

Create `garage = new Map()`, then add these 8 entries in **one** chain of `.set(…)`:

| Key | Value |
|---|---|
| `'name'` | `'Marina Parking'` |
| `'floors'` | `3` |
| `1` (number) | `'Floor 1: small cars'` |
| `2` (number) | `'Floor 2: SUVs'` |
| `'open'` | `7` |
| `'close'` | `23` |
| `true` | `'Open 🅿️'` |
| `false` | `'Closed ⛔'` |

```
Marina Parking · 8 entries
```

Why can you chain `.set()`? What does it return?

### Task 2 — Keys of different types

```
get(1): Floor 1: small cars · get('1'): undefined
```

Write in a comment why `'1'` doesn't find the entry.

### Task 3 — A boolean as the key

For the hours `6`, `12` and `23`, compute "is it open?" (at or after `open`, before `close`) as a boolean, and use it **directly** as the key of `get`:

```
6h → Closed ⛔
12h → Open 🅿️
23h → Closed ⛔
```

No `if`, no ternary: the boolean **is** the key.

### Task 4 — `has`, `delete`, `size`

```
has floors: true
after delete: 7 entries · has 2: false
```

(Delete floor `2`.)

### Task 5 — Objects as keys: Map vs object

1. Create `spots`: a Map from each **car object** to its spot (`carA` → `'A-12'`, `carB` → `'C-03'`), with the array-of-pairs syntax `new Map([[key, value], …])`. Then read carA's spot, and try with a **new** object that has the same plate:

```
carA parks at A-12 · a copy of carA: undefined
```

2. Now try the same with a plain object: `const obj = {}; obj[carA] = 'A-12'; obj[carB] = 'C-03';`. Log its keys and `obj[carA]`:

```
Object keys: [object Object] · obj[carA]: C-03
```

carA's spot says `C-03`! Write in a comment what happened to the 2 keys.

### Task 6 — DOM elements as keys

Build `spotInfo`: a Map from each `.spot` **button element** to a text: `A-12` → `'Clio · since 08:40'`, `B-07` → `'Free'`, `C-03` → `'Duster · since 10:15'`. Add one click listener per button (a `for-of` over `querySelectorAll`): on click, show `spotInfo.get(button)` in `.info`.

| Click | `.info` |
|---|---|
| A-12 | `Clio · since 08:40` |
| B-07 | `Free` |
| C-03 | `Duster · since 10:15` |

## Rules

- Task 1: one chain.
- Task 3: the boolean is the `get` key: no `if` / ternary.
- Task 6: the texts are stored in the Map, keyed by the elements; the handler only reads the Map.

## Expected result

**Console:**

```
Marina Parking · 8 entries
get(1): Floor 1: small cars · get('1'): undefined
6h → Closed ⛔
12h → Open 🅿️
23h → Closed ⛔
has floors: true
after delete: 7 entries · has 2: false
carA parks at A-12 · a copy of carA: undefined
Object keys: [object Object] · obj[carA]: C-03
```

**Page:** the 3 rows of the Task 6 table.

## Done when

- [ ] Task 1: one chain, and why it works
- [ ] Task 2: key types matter
- [ ] Task 3: a computed boolean as the key
- [ ] Task 4: `has`, `delete`, `size`
- [ ] Task 5: objects as keys, and the object key collision explained
- [ ] Task 6: elements as keys

## Bonus (optional)

Make the spots bookable: a click on a `Free` spot asks for a car model with `prompt`, and **updates** the Map with `set`, then shows the new text. A click on a taken spot shows it as before.

## Hints

<details><summary>Task 1</summary>

`set` returns the Map itself, so the next `.set` is called on it again.

</details>

<details><summary>Task 3</summary>

`garage.get(hour >= garage.get('open') && hour < garage.get('close'))`: the comparison gives `true` or `false`, and those are keys of the Map.

</details>

<details><summary>Task 5</summary>

A Map compares keys like `===`: a new object is a different key. An object turns every key into a string: both cars become `'[object Object]'`, so they share one key, and the second assignment overwrote the first.

</details>

<details><summary>Task 6</summary>

`const buttons = document.querySelectorAll('.spot');` then `new Map([[buttons[0], '…'], …])`. In the loop: `button.addEventListener('click', function () { … spotInfo.get(button) … })`.

</details>
