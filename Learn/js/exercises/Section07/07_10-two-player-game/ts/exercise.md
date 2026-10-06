# 07.10 TS — A Typed Game Model: Tic-tac-toe match, typed

> **TS part of:** [07.10 — Project 3 patterns](../exercise.md) (the same tic-tac-toe match; do the JS part first)
> **Main topic:** the game's state as **types**: `Mark` derived from `MARKS`, a `Cell` that is a mark or empty, `Player` = `0 | 1`, `scores` as a **tuple**, a `Line` tuple for the winning lines, and `checkWin()` returning `Line | null` — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#tuples), [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types), [TS_S10.md §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types)
> **Also uses:** `as const` (TS_S07 §10), union return types (TS_S04 §4), narrowing (TS_S02 §11), `HTMLImageElement` (TS_S15 §5), destructuring (TS_S05 §7), `classList.toggle` (JS S07 §8)
> **Time:** ~75 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page

## Goal

You build the tic-tac-toe match again with the Pig Game structure. Before any logic, you write the game's **model** as types: what a mark is, what a cell can hold, who can play, what a winning line looks like. Then TypeScript refuses a third player, an upper-case `'X'` in the board, a winning line of 2 cells, and a win check whose result you forget to test for `null`. You train designing the types of an app's state first, and letting them guide the code.

## Revise first (10 min)

- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples) and [§8 Literal types](../../../../../ts/md/TS_S02.md#literal-types) (the `[1 | -1, 1 | -1]` example).
- [TS_S10 §8 Indexed access on arrays](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types) and [TS_S07 §10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const).
- [TS_S04 §4 A union return type](../../../../../ts/md/TS_S04.md#a-union-return-type).
- [JS S07 §10 Project 3 — Pig Game](../../../../md/JS_S07.md#10-project-3--pig-game): the **Patterns to remember**.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `MARKS`, `WIN_SCORE` (3) and `LINES` of the JS part (no types yet), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the match of the JS part (`../style.css`): `.player--0` / `.player--1` with `#score--0` / `#score--1`, `img.turn-img`, `.message`, 9 `button.cell` (`#cell--0` … `#cell--8`) with a hidden `img.mark` inside, `.btn--next` and `.btn--new`. It loads `dist/app.js`.
- The images `x.svg` and `o.svg` are in the **parent** folder: in this page, their paths are `../x.svg` and `../o.svg`.

The cells are numbered like this:

```
0 | 1 | 2
3 | 4 | 5
6 | 7 | 8
```

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_10-two-player-game/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The model, then select, state and `init()`

1. Add `as const` to `MARKS`, then create `type Mark = (typeof MARKS)[number];` and `type Cell = Mark | '';`. Hover over `MARKS` (before and after `as const`) and over `Mark`.
2. Create `type Player = 0 | 1;` and `type Line = [number, number, number];`, and give `LINES` the type `Line[]`. Shorten one line to 2 cells once: write the error.
3. Declare the state with types and no values: `board` (`Cell[]`), `scores` (a tuple of 2 numbers), `activePlayer` (`Player`), `playing` and `matchOver` (booleans).
4. Select once, with their types: the 2 panels, the turn image (`HTMLImageElement`), the message, the cells.
5. Write `newRound(): void` and `init(): void` like the JS part, and call `init()` on load and on `.btn--new`.
6. Break the model **one change at a time** (at the end of the file), write the error, then undo: `activePlayer = 2;` and `board[0] = 'X';`.

### Task 2 — Play a cell

Like the JS part: one `for` loop, a click handler per cell, the guard clause, the mark in `board[i]` (from `MARKS[activePlayer]`), and the image. Select the image with `` `#cell--${i} .mark` ``: first without a type, and set its `src`: write the error. Then select it as an `HTMLImageElement`, with `src` = `` `../${mark}.svg` ``.

### Task 3 — `switchPlayer()`

`switchPlayer(): void`: `activePlayer` goes from 0 to 1 or 1 to 0 (a ternary: hover over it, is it still a `Player`?), **toggle** `.player--active` on both panels, change the turn image and the message (`O's turn`).

### Task 4 — Win a round

1. Write `checkWin(): Line | null` like the JS part (destructure each line into `a`, `b`, `c`). Hover over it.
2. In the click handler, write `const line = checkWin();` and use `line[0]` right away once: write the error. Then handle the 3 cases of the JS part: a winning line (block the board, `scores[activePlayer]` +1, highlight the 3 cells, `X wins the round!`), a full board (`Draw!`), else `switchPlayer()`.
3. `.btn--next` starts a new round only when the round is over.

### Task 5 — Win the match

Like the JS part: at `WIN_SCORE`, `matchOver` becomes `true`, the winner's panel gets `.player--winner` and loses `.player--active` (`` `.player--${activePlayer}` ``), the message is `🏆 X wins the match!`, and only **New match** starts again.

## Rules

- The state lives in the typed variables. The DOM only shows it.
- `scores[activePlayer]`, never `if (activePlayer === 0)`.
- `Mark`, `Cell`, `Player` and `Line` are written once; `Mark` is derived from `MARKS`.
- Marks are shown with `img.src`, turns with `classList.toggle`. No `any`, no `as` (except `as const`).

## Expected result

`tsc` prints nothing. **Page**, clicks in this order (the same as the JS part; numbers are cells):

| Moves | Message | Score X–O | Notes |
|---|---|---|---|
| *(page load)* | `X's turn` | 0–0 | X panel active, X in the turn image |
| 0, 3 | `X's turn` | 0–0 | X on 0, O on 3, the panels swapped twice |
| 1, 4, 2 | `X wins the round!` | 1–0 | cells 0, 1, 2 highlighted |
| 5 | `X wins the round!` | 1–0 | nothing happens, the round is over |
| **Next round** | `X's turn` | 1–0 | empty board, no highlight |
| 4, then 4 again | `O's turn` | 1–0 | the 2nd click on a taken cell does nothing |
| 0, 2, 6, 3, 5, 1, 7, 8 | `Draw!` | 1–0 | full board, no highlight |
| **Next round**, then 0, 4, 1, 2, 8, 6 | `O wins the round!` | 1–1 | cells 2, 4, 6 highlighted |
| **Next round**, then 0, 3, 1, 4, 2 | `X wins the round!` | 2–1 | |
| **Next round**, then 0, 3, 1, 4, 2 | `🏆 X wins the match!` | 3–1 | X panel dark (winner), no active panel |
| **Next round**, or any cell | `🏆 X wins the match!` | 3–1 | nothing happens |
| **New match** | `X's turn` | 0–0 | empty board, X active, no winner |

## Done when

- [ ] Task 1: `Mark`, `Cell`, `Player`, `Line`, the typed state, `init()` / `newRound()`, and the 3 errors (short line, player 2, `'X'`)
- [ ] Task 2: a cell takes the mark once, the `src` error, and `HTMLImageElement`
- [ ] Task 3: `switchPlayer` with a ternary that stays a `Player`, and 2 toggles
- [ ] Task 4: `checkWin(): Line | null`, the "possibly null" error, round win, draw, and **Next round**
- [ ] Task 5: match win, and the board blocked until New match
- [ ] Rules: typed state, types written once, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, make the **loser** of the last round start the next one (after a draw, the player who didn't start). Add a typed `let starter: Player;`. Then write `const other = (p: Player): Player => …;` and use it in `switchPlayer` too: how many places get simpler?

## Hints

<details><summary>Task 1</summary>

Without `as const`, `MARKS` is a `string[]`, and `(typeof MARKS)[number]` would be `string`. With it, `Mark` is `'x' | 'o'` ([TS_S10 §8](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types)). `let scores: [number, number];`, like `possibleResults` in [TS_S02 §6](../../../../../ts/md/TS_S02.md#tuples).

</details>

<details><summary>Task 2</summary>

`querySelector` with a selector like `#cell--0 .mark` only gives an `Element`, and `src` belongs to `HTMLImageElement`. `const mark = MARKS[activePlayer];` is a `Mark`, so `` `../${mark}.svg` `` can only be one of the 2 images.

</details>

<details><summary>Task 3</summary>

`activePlayer === 0 ? 1 : 0` can only give `1` or `0`: the ternary's type is `0 | 1`, so it fits `Player`.

</details>

<details><summary>Task 4</summary>

`checkWin` returns a line **or** `null`, like the union return type of [TS_S04 §4](../../../../../ts/md/TS_S04.md#a-union-return-type). `if (line) { … }` narrows it to a `Line`. Inside, `const [a, b, c] = line;` gives you the 3 cells to highlight.

</details>
