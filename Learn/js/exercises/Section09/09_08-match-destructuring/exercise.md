# 09.08 — Challenge #1 (destructuring): Esports match

> **Main topic:** the idea behind Challenge #1: use array and object destructuring, spread, rest (patterns and parameters) and short-circuiting together on one realistic data object — [JS_S09.md §8](../../../md/JS_S09.md#8-challenge-1--football-destructuring)
> **Also uses:** `split` (S09 §22), `join` (S11 §1)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

An esports app receives one `match` object. You pull out everything the screen needs, each time with the right tool of §1–§5 and no index reads: the 2 rosters, the captain, all players, the lineup with subs, the odds, the MVP votes and the favorite. It's the football challenge again, with new data, so you have to choose the tools yourself.

## Revise first (10 min)

- [S09 §8 Challenge #1](../../../md/JS_S09.md#8-challenge-1--football-destructuring): the 7 steps.
- [S09 §1–§5](../../../md/JS_S09.md#1-destructuring-arrays): destructuring, spread, rest, short circuiting.

## Starting point

- `script.js`: the `match` object and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — 2 rosters

One array per team, from `match.players`, in one line:

```
Atlas Gaming: Zed, Nova, Kaz, Rimo, Lynx
Sahara Esports: Falcon, Mira, Dune, Taz, Echo
```

### Task 2 — Captain + the others

From team 1, the captain (the first player) and an array of the other 4, in one line:

```
Captain: Zed · others: Nova, Kaz, Rimo, Lynx
```

### Task 3 — All players

One array with the 10 players:

```
All players: 10
```

### Task 4 — Subs

Team 1's lineup plus 2 substitutes, `'Blaze'` and `'Onyx'`, in a new array:

```
With subs: Zed, Nova, Kaz, Rimo, Lynx, Blaze, Onyx
```

### Task 5 — The odds

In **one** line, create `odd1`, `draw` and `odd2` from `match.odds` (nested destructuring + renaming):

```
Odds: 1.6 / 4.2 / 2.3
```

### Task 6 — MVP votes

Write `printVotes(...names)`: it logs how many votes and the names. Call it with 2 names you type, then with **all** the votes of `match.mvpVotes`:

```
2 MVP votes: Zed, Mira
4 MVP votes: Nova, Falcon, Nova, Kaz
```

### Task 7 — The favorite, and the final score

1. The team with the **lower** odd is more likely to win. Log it **without** `if` / `else` and without ternary:

```
Atlas Gaming is more likely to win
```

2. `match.score` is the string `'2:1'`. Split it and destructure the 2 parts in one line, then log them with their type:

```
Final: Atlas Gaming 2 - 1 Sahara Esports (string)
```

Write in a comment what you'd need to do before adding those 2 values.

## Rules

- No `[0]` / `[1]` index reads, no `match.odds.team1`-style reads for the values: destructuring, spread and rest only.
- Task 6: rest parameters; the second call uses spread.
- Task 7.1: `&&` only.

## Expected result

```
Atlas Gaming: Zed, Nova, Kaz, Rimo, Lynx
Sahara Esports: Falcon, Mira, Dune, Taz, Echo
Captain: Zed · others: Nova, Kaz, Rimo, Lynx
All players: 10
With subs: Zed, Nova, Kaz, Rimo, Lynx, Blaze, Onyx
Odds: 1.6 / 4.2 / 2.3
2 MVP votes: Zed, Mira
4 MVP votes: Nova, Falcon, Nova, Kaz
Atlas Gaming is more likely to win
Final: Atlas Gaming 2 - 1 Sahara Esports (string)
```

## Done when

- [ ] Tasks 1–5: each one line of destructuring or spread
- [ ] Task 6: rest to receive, spread to call
- [ ] Task 7: the favorite with `&&`, and the score split into 2 strings

## Bonus (optional)

Count the MVP votes per player into an object `{ Nova: 2, Falcon: 1, Kaz: 1 }` with a `for-of` loop and `??` (S09 §6), then log the MVP: `MVP: Nova (2 votes)`.

## Hints

<details><summary>Task 5</summary>

`const { odds: { team1: odd1, x: draw, team2: odd2 } } = match;`: the path goes into `odds`, and each property gets a new name.

</details>

<details><summary>Task 7</summary>

Write 2 lines: `odd1 < odd2 && console.log(…)` and the opposite. Only the one whose comparison is `true` reaches `console.log`. `match.score.split(':')` returns an array of strings.

</details>

