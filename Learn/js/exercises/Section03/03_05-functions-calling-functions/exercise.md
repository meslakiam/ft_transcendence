# 03.05 — Functions Calling Other Functions: Floor tiling quote

> **Main topic:** splitting a problem into small functions, one function calling others, and following the data from arguments to return values — [JS_S03.md §5](../../../md/JS_S03.md#5-functions-calling-other-functions)
> **Also uses:** arrow functions (S03 §4), `Math.ceil` (S12 §2), template literals (S02 §10)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A tiling shop gives quotes: how many tiles a room needs, with some extra for broken ones, and the price. You write 4 tiny functions, each doing one step, then one function that calls them all. You trace the data through the calls, and see the real reward: when the shop changes its tiles, you change **one** line.

## Revise first (10 min)

- [S03 §5 Functions Calling Other Functions](../../../md/JS_S03.md#5-functions-calling-other-functions): `cutFruitPieces` inside `fruitProcessor`, and "change it in one place".
- [S12 §2 Math & Rounding](../../../md/JS_S12.md#2-math--rounding): `Math.ceil` rounds **up**.

## Starting point

- `script.js`: 2 constants, `TILE_AREA` (m² of one tile) and `TILE_PRICE` (DH), and one `// TODO Task N` marker per task.
- `index.html`: a quote form (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The shop's rules:**
1. area = width × length (m²)
2. tiles = area ÷ `TILE_AREA`, rounded **up** (you can't buy half a tile)
3. extra = tiles ÷ 10, rounded **up** (about 10% more, for cuts and breaks)
4. cost = number of tiles × `TILE_PRICE`

## Tasks

### Task 1 — 4 small functions

Write one arrow function per rule. Each one does **one** thing and returns a number:

| Function | Test | Result |
|---|---|---|
| `calcArea(width, length)` | `calcArea(3, 4)` | `12` |
| `calcTiles(area)` | `calcTiles(12)` | `48` |
| `calcTiles(area)` | `calcTiles(5.5)` | `22` |
| `calcExtra(tiles)` | `calcExtra(48)` | `5` |
| `calcExtra(tiles)` | `calcExtra(20)` | `2` |
| `calcCost(tileCount)` | `calcCost(53)` | `1325` |

Log the 6 tests.

### Task 2 — One function that calls the others

Write `quote(room, width, length)` as a function declaration. It calls your 4 functions and **returns** one string:

`quote('Kitchen', 3, 4)` → `Kitchen (3 × 4 m): 12 m² → 48 tiles + 5 extra = 53 tiles → 1325 DH`

The cost is for **all** the tiles, extra included. Log 3 quotes:

```
Kitchen (3 × 4 m): 12 m² → 48 tiles + 5 extra = 53 tiles → 1325 DH
Bathroom (2 × 2.5 m): 5 m² → 20 tiles + 2 extra = 22 tiles → 550 DH
Hall (1.5 × 4 m): 6 m² → 24 tiles + 3 extra = 27 tiles → 675 DH
```

### Task 3 — Follow the data

For the Kitchen call, write in a comment the path of the data, one line per step, like this:

```
quote('Kitchen', 3, 4)
  → calcArea(3, 4) returns 12
  → …
```

Every value that goes **into** a function and comes **out** of it must be there, up to the final string.

### Task 4 — The shop changes its tiles

The shop now sells bigger tiles: 60 × 60 cm (`0.36` m²) at `30` DH. Change **only** the 2 constants and reload. Don't touch any function. The 3 quotes become:

```
Kitchen (3 × 4 m): 12 m² → 34 tiles + 4 extra = 38 tiles → 1140 DH
Bathroom (2 × 2.5 m): 5 m² → 14 tiles + 2 extra = 16 tiles → 480 DH
Hall (1.5 × 4 m): 6 m² → 17 tiles + 2 extra = 19 tiles → 570 DH
```

Your Task 1 tests change too: update the expected results in your comments. Then answer in a comment: if all the math was written inside `quote` only, and a second function `invoice` also needed the number of tiles, how many places would you have had to change?

## Rules

- Each small function does **one** rule. `quote` does no math itself: it only calls the others and builds the string.
- `quote` returns the string. It never logs.
- `0.25`, `0.36`, `25` and `30` appear only in the 2 constants.
- No `Math.round` or `Math.floor`: the rules say "rounded up".

## Expected result

**Before Task 4** (tiles 0.25 m² at 25 DH):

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

- [ ] Task 1: 4 one-rule functions, and the 6 tests
- [ ] Task 2: `quote` calls them and returns the 3 lines
- [ ] Task 3: the full data path for the Kitchen
- [ ] Task 4: only the 2 constants changed, the new quotes, and the "how many places" answer
- [ ] Rules: `quote` does no math, no numbers outside the constants

## Bonus (optional)

Try a balcony of `1.2 × 3` m. The area shows `3.5999999999999996 m²`! Round the area **only for display** with `toFixed(1)` inside `quote`, and keep the full number for the math. What type does `toFixed` give back? Why is that fine to show, but a bad idea to pass to `calcTiles`?

## Hints

<details><summary>Task 1</summary>

`Math.ceil(21.6)` → `22`, `Math.ceil(4.8)` → `5`, `Math.ceil(48)` → `48`.

</details>

<details><summary>Task 2</summary>

Inside `quote`: `const area = calcArea(width, length);`, then `const tiles = calcTiles(area);`… Each result is the argument of the next call.

</details>

<details><summary>Task 3</summary>

It's the `2 → 8` and `3 → 12` comments of `fruitProcessor` in [§5](../../../md/JS_S03.md#5-functions-calling-other-functions), but with every step written down.

</details>

