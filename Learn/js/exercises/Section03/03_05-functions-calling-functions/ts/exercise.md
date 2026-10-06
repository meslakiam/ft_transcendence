# 03.05 TS — Types Follow the Data: Floor tiling quote, typed

> **TS part of:** [03.05 — Functions Calling Other Functions](../exercise.md) (the same tiling shop; do the JS part first)
> **Main topic:** every small function has a type, so TypeScript follows the data from one call to the next, and **one object parameter** replaces a list of arguments that must come in the right order — [TS_S04.md §3](../../../../../ts/md/TS_S04.md#3-the-input-type-investmentdata), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#return-value-types)
> **Also uses:** object type aliases (TS_S02 §9), missing & extra properties (TS_S02 §7, TS_S06 §11), type aliases of `number` (TS_S02 §9), argument count (TS_S05 §4), `Math.ceil` (JS S12 §2)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the tiling quote again from 4 tiny typed functions and one `quote` that calls them. This time the room is **one object** with a type, so a missing or misspelled measure is an error before the page runs. You follow the data by hovering, then break one step on purpose and watch `tsc` point at every place that uses it. You also find a mistake TypeScript can't see: when every step takes and gives a plain number. You train letting the types carry the data from function to function.

## Revise first (10 min)

- [TS_S04 §3 The Input Type](../../../../../ts/md/TS_S04.md#3-the-input-type-investmentdata): one object parameter instead of a long parameter list.
- [TS_S02 §10 Return value types](../../../../../ts/md/TS_S02.md#return-value-types): inferred return types, and hovering over a function.
- [TS_S02 §9 Type aliases](../../../../../ts/md/TS_S02.md#the-type-keyword): `type MyNumber = number;` "doesn't make much sense". You find out why.
- [JS S03 §5 Functions Calling Other Functions](../../../../md/JS_S03.md#5-functions-calling-other-functions).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 2 constants `TILE_AREA` and `TILE_PRICE`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the quote form of the JS part (`../style.css`). It loads `dist/app.js`.

**The shop's rules** (the same as the JS part):
1. area = width × length (m²)
2. tiles = area ÷ `TILE_AREA`, rounded **up**
3. extra = tiles ÷ 10, rounded **up**
4. cost = number of tiles × `TILE_PRICE`

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_05-functions-calling-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — 4 typed functions

Write one arrow function per rule, with typed parameters. Each one does **one** thing and returns a number: `calcArea(width, length)`, `calcTiles(area)`, `calcExtra(tiles)`, `calcCost(tileCount)`.

Hover over each one and check that TypeScript inferred `number` as the return type. Log the 6 tests of the JS part:

| Test | Result |
|---|---|
| `calcArea(3, 4)` | `12` |
| `calcTiles(12)` | `48` |
| `calcTiles(5.5)` | `22` |
| `calcExtra(48)` | `5` |
| `calcExtra(20)` | `2` |
| `calcCost(53)` | `1325` |

### Task 2 — One object for the room

1. Create `type Room`: a `name` (string), a `width` and a `length` (numbers).
2. Write `quote(room: Room): string` as a function declaration. It calls your 4 functions and returns the line of the JS part. Log 3 quotes, each made with an object written right in the call: `quote({ name: 'Kitchen', width: 3, length: 4 })`.

```
Kitchen (3 × 4 m): 12 m² → 48 tiles + 5 extra = 53 tiles → 1325 DH
Bathroom (2 × 2.5 m): 5 m² → 20 tiles + 2 extra = 22 tiles → 550 DH
Hall (1.5 × 4 m): 6 m² → 24 tiles + 3 extra = 27 tiles → 675 DH
```

3. Break the Kitchen call **one change at a time**. Run `tsc`, write the error, then undo:
   - leave out `length`
   - write `lenght` instead of `length`
4. Answer in a comment: with `quote('Kitchen', 3, 4)` (the JS version), what could go wrong when calling it that can't go wrong with the object?

### Task 3 — Follow the data

1. Inside `quote`, store each step in a `const`: `area`, `tiles`, `extra`, `total`. Hover over each one and write its type.
2. Change `calcArea` so it returns the text `` `${width * length} m²` `` instead of the number. Run `tsc` and write the errors: **where** are they? You changed one function: who is affected? Undo.
3. Now a different bug: in `quote`, call `calcExtra(area)` instead of `calcExtra(tiles)`. Run `tsc`: what does it say? Reload: is the Kitchen quote still right? Write why TypeScript couldn't see it.
4. Try to "fix" it with names: create `type Area = number;` and `type TileCount = number;`, and use them for the parameters and return types of `calcTiles` and `calcExtra`. Run `tsc` again: what changes? Write why. Then undo the bug (keep or remove the aliases, your choice).

### Task 4 — The shop changes its tiles

1. Bigger tiles: change **only** the 2 constants to `0.36` m² and `30` DH. Don't touch any function. The 3 quotes become:

```
Kitchen (3 × 4 m): 12 m² → 34 tiles + 4 extra = 38 tiles → 1140 DH
Bathroom (2 × 2.5 m): 5 m² → 14 tiles + 2 extra = 16 tiles → 480 DH
Hall (1.5 × 4 m): 6 m² → 17 tiles + 2 extra = 19 tiles → 570 DH
```

2. Another shop sells several tile sizes, so `calcTiles` would need a second parameter, `tileArea`. Add it (use it instead of `TILE_AREA`) and run `tsc`. Answer: how did you find **every** place you have to change? Write the error. Then undo: this shop has only one size.

## Rules

- Each small function does **one** rule. `quote` only calls them, adds the extra tiles, and builds the string.
- Every parameter has a type. No `any`.
- `quote` takes one `Room` object and returns the string. It never logs.
- `0.25`, `0.36`, `25` and `30` appear only in the 2 constants.
- No `Math.round` or `Math.floor`: the rules say "rounded up".

## Expected result

`tsc` prints nothing. **Before Task 4** (tiles 0.25 m² at 25 DH):

```
12
48
22
5
2
1325
Kitchen (3 × 4 m): 12 m² → 48 tiles + 5 extra = 53 tiles → 1325 DH
Bathroom (2 × 2.5 m): 5 m² → 20 tiles + 2 extra = 22 tiles → 550 DH
Hall (1.5 × 4 m): 6 m² → 24 tiles + 3 extra = 27 tiles → 675 DH
```

**After Task 4** (tiles 0.36 m² at 30 DH):

```
12
34
16
5
2
1590
Kitchen (3 × 4 m): 12 m² → 34 tiles + 4 extra = 38 tiles → 1140 DH
Bathroom (2 × 2.5 m): 5 m² → 14 tiles + 2 extra = 16 tiles → 480 DH
Hall (1.5 × 4 m): 6 m² → 17 tiles + 2 extra = 19 tiles → 570 DH
```

## Done when

- [ ] Task 1: 4 typed one-rule functions, and the 6 tests
- [ ] Task 2: `Room`, `quote(room: Room)`, the 3 lines, the 2 errors, and the "why an object" answer
- [ ] Task 3: the 4 hover types, the errors of the text version, and the 2 answers about what TypeScript can't see
- [ ] Task 4: only the 2 constants changed, and the "every place" answer with its error
- [ ] Rules: `quote` does no math except the extra tiles, no typed numbers outside the constants, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, try a balcony of `1.2 × 3` m: the area shows `3.5999999999999996 m²`. Round the area **only for display** with `toFixed(1)` inside `quote`. Then pass the rounded value to `calcTiles` once, on purpose: write the error. In JavaScript, what would `calcTiles('3.6')` have done? Why is the TypeScript error a good thing here?

## Hints

<details><summary>Task 2</summary>

An object literal written right where a `Room` is expected must have **all** the properties of the type, and **no** other ones ([TS_S02 §7](../../../../../ts/md/TS_S02.md#explicit-object-types), [TS_S06 §11](../../../../../ts/md/TS_S06.md#11-interfaces-as-object-types), the note: the same check works for `type` aliases). With 3 parameters, nothing tells you which number is the width: you must remember the order ([TS_S04 §3](../../../../../ts/md/TS_S04.md#3-the-input-type-investmentdata)).

</details>

<details><summary>Task 3</summary>

Every function's return type is the next function's input: change one return type, and every call that receives it is checked again. An alias is only a **new name** for the same type: `Area` and `TileCount` are both just `number` for TypeScript ([TS_S02 §9](../../../../../ts/md/TS_S02.md#the-type-keyword)). What catches the `calcExtra(area)` bug is you: compare the output with the expected quotes (`5 extra`, not `2 extra`).

</details>

<details><summary>Task 4</summary>

A function that needs 2 arguments can't be called with 1 ([TS_S05 §4](../../../../../ts/md/TS_S05.md#defaults-must-be-last), the same error). `tsc` lists every call, with its line.

</details>
