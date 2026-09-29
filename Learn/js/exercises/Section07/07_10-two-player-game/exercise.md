# 07.10 — Project 3 patterns: Tic-tac-toe match

> **Main topic:** the patterns of the *Pig Game*: select first, state in variables (`scores[activePlayer]`), `init()` used for start and restart, `switchPlayer` with `toggle`, a `playing` flag, dynamic selectors with template literals, and changing an image with `src` — [JS_S07.md §10](../../../md/JS_S07.md#10-project-3--pig-game)
> **Also uses:** `classList` (S07 §8), nested data: an array of arrays (S03 §8, §17), `includes` (S03 §9), destructuring (S09 §1)
> **Time:** ~75 min · **Run:** open `index.html` in Chrome → page

## Goal

A 2-player tic-tac-toe **match**: X and O play rounds, the winner of a round gets a point, and the first to 3 points wins the match. You build it with the structure of the Pig Game: a flowchart in your head, all the state in JS, the DOM only as a display, one `init()` for "new match", one `switchPlayer()`, and a flag that blocks the board when a round is over. The game logic is new, so you can't copy: you have to apply the patterns.

## Revise first (10 min)

- [S07 §10 Project 3 — Pig Game](../../../md/JS_S07.md#10-project-3--pig-game): the code, and the **Patterns to remember** list.
- [S07 §8](../../../md/JS_S07.md#8-working-with-classes): `toggle`.

## Starting point

- `index.html`: 2 panels `.player--0` (X, starts with `.player--active`) and `.player--1` (O) with `#score--0` / `#score--1`; a `.turn-img` and a `.message` between them; 9 `button.cell` with the ids `cell--0` … `cell--8`, each with a hidden `img.mark` inside; a `.btn--next` and a `.btn--new` button. It loads `script.js` with `defer`.
- `x.svg` and `o.svg`: the 2 marks.
- `script.js`: `'use strict';`, `MARKS` (`['x', 'o']`: player 0 plays X, player 1 plays O), `WIN_SCORE` (3), and `LINES`, the 8 winning lines as arrays of 3 cell indexes.
- `style.css`: finished. The classes: `.player--active`, `.player--winner`, `.cell--win` (a cell of the winning line), `.hidden`.

The cells are numbered like this:

```
0 | 1 | 2
3 | 4 | 5
6 | 7 | 8
```

## Tasks

### Task 1 — Select, state, `init()`

1. Select once: the 2 player panels, the turn image, the message, and all the cells.
2. Declare the state with `let`, no values: `board` (an array of 9 strings: `''`, `'x'` or `'o'`), `scores` (`[0, 0]`), `activePlayer` (`0` or `1`), `playing` (can the board be clicked?), `matchOver`.
3. Write `newRound()`: an empty `board`, player 0 starts, `playing` is `true`; on the page, every mark is hidden and no cell has `.cell--win`, player 0's panel is active and player 1's is not, the turn image is `x.svg`, the message is `X's turn`.
4. Write `init()` (a new match): scores back to `[0, 0]` and `0` on the page, no `.player--winner`, `matchOver` is `false`, then it calls `newRound()`. Call `init()` when the page loads, and on `.btn--new`.

### Task 2 — Play a cell

With one `for` loop, give each cell a click handler. On a click on cell `i`:
1. if the board is not playable, or the cell is already taken → do nothing
2. store the mark in `board[i]` (from `MARKS[activePlayer]`)
3. show it: the cell's `.mark` gets `src` = `x.svg` or `o.svg`, and loses `.hidden`. Select it with a template literal: `` `#cell--${i} .mark` ``
4. for now, call `switchPlayer()` (Task 3)

### Task 3 — `switchPlayer()`

`activePlayer` goes from 0 to 1, or 1 to 0 (a ternary). **Toggle** `.player--active` on **both** panels. Change the turn image and the message (`O's turn`, from `MARKS`).

Click 2 cells: an X, then an O, and the panels swap each time.

### Task 4 — Win a round

Write `checkWin()`: it loops over `LINES` and returns the winning line (the array of 3 indexes) when the 3 cells hold the **same** mark (not `''`), or `null` when there is none.

In the click handler, after placing the mark:
- a winning line → the board is blocked (`playing`), `scores[activePlayer]` gets +1 and is shown in `#score--<activePlayer>`, the 3 winning cells get `.cell--win`, the message is `X wins the round!` (or `O…`). No switch.
- else, if the board is full (no `''` left) → `Draw!`, and the board is blocked
- else → `switchPlayer()`

`.btn--next` starts a new round, but only when the current round is over.

### Task 5 — Win the match

When a round win brings the score to `WIN_SCORE`:
- `matchOver` becomes `true`
- the winner's panel gets `.player--winner` and loses `.player--active` (select it with `` `.player--${activePlayer}` ``)
- the message is `🏆 X wins the match!`
- **Next round** does nothing anymore; only **New match** starts again

## Rules

- The state lives in the variables. The DOM only shows it: never read a mark or a score back from the page to decide something.
- `scores[activePlayer]`, never `if (activePlayer === 0) scoreX++`.
- `init()` and `newRound()` are each used in 2 places (on load / button): no copy of their code.
- Dynamic selectors are built with template literals from `i` or `activePlayer`.
- Marks are shown with `img.src`, turns with `classList.toggle`.

## Expected result

**Page**, clicks in this order (numbers are cells):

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

- [ ] Task 1: elements selected first, the state, `newRound()` and `init()` each used twice
- [ ] Task 2: a cell takes the mark once, shown with `src`
- [ ] Task 3: `switchPlayer` with a ternary and 2 toggles
- [ ] Task 4: `checkWin`, round win, draw, and **Next round** only after a round
- [ ] Task 5: match win, and the board / Next round blocked until New match
- [ ] Rules: state in JS, `scores[activePlayer]`, template-literal selectors

## Bonus (optional)

Make the **loser** of the last round start the next one (after a draw, the player who didn't start). You'll need one more state variable. Which functions change?

## Hints

<details><summary>Task 1</summary>

The Pig Game declares `let scores, currentScore, activePlayer, playing;` with no values, and `init()` gives them their values. Same here, split in 2 functions because a new round keeps the scores.

</details>

<details><summary>Task 2</summary>

`if (!playing || board[i]) return;`: `''` is falsy, `'x'` and `'o'` are truthy. `let i` gives each handler its own `i`.

</details>

<details><summary>Task 3</summary>

Both panels start in opposite states (one active, one not), so toggling both swaps them. That's `switchPlayer` in [§10](../../../md/JS_S07.md#10-project-3--pig-game).

</details>

<details><summary>Task 4</summary>

For each line: `const [a, b, c] = LINES[i];` then `board[a] && board[a] === board[b] && board[a] === board[c]`. The first test (`board[a]`) stops 3 empty cells from "winning".
"Full board": `!board.includes('')`.

</details>

<details><summary>Task 5</summary>

`matchOver` is checked by **Next round**: `if (playing || matchOver) return;`, or at the top of `newRound()`.

</details>
