# 09.08 TS — Challenge #1, Typed: Esports match, typed

> **TS part of:** [09.08 — Challenge #1 (destructuring)](../exercise.md) (the same match object; do the JS part first)
> **Main topic:** one `Match` type for a realistic data object, built from the tools of the last exercises: a tuple of 2 five-player rosters, an `Odds` object, a **template literal type** for the score, and typed rest parameters; then every one-line destructuring gets exact types — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#tuples), [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types)
> **Also uses:** object type aliases (TS_S02 §9), destructuring & renaming (TS_S05 §7), rest parameters (TS_S05 §6), `Record` (TS_S02 §7)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The esports app gets a type for its `match` object first. You decide how precise each part should be: a team is exactly 5 players, the match has exactly 2 teams, and the score must look like `2:1`. Then you do the challenge again and hover over what each destructuring gives you. The types catch a wrong score format, a missing player and a misspelled key, but not the last trap of the challenge: the 2 parts of the score are strings, and `+` happily joins them. You train choosing types for real data.

## Revise first (10 min)

- [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [TS_S10 §11 Template literal types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types): `${}` injects **types**.
- [TS_S05 §7 Destructuring](../../../../../ts/md/TS_S05.md#7-array--object-destructuring), with renaming.
- [JS S09 §8 Challenge #1](../../../../md/JS_S09.md#8-challenge-1--football-destructuring).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `match` object of the JS part, **without** a type, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the match page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_08-match-destructuring/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A type for the match, then 2 rosters

1. Hover over `match.players` and write its inferred type.
2. Create the types:
   - `Roster`: a tuple of exactly 5 player names
   - `Score`: a template literal type for "a number, a colon, a number"
   - `Odds`: `team1`, `x` (the draw) and `team2`, all numbers
   - `Match`: all 7 properties; `players` is a tuple of 2 `Roster`s
3. Give `match` the type `Match`. Break it on purpose, one at a time, write each error, then undo: `score: '2-1'`, and a roster with only 4 players.
4. Like the JS part, one array per team in one line:

```
Atlas Gaming: Zed, Nova, Kaz, Rimo, Lynx
Sahara Esports: Falcon, Mira, Dune, Taz, Echo
```

### Task 2 — Captain + the others

Like the JS part. Hover over `others`: what did TypeScript keep from the `Roster` tuple?

```
Captain: Zed · others: Nova, Kaz, Rimo, Lynx
```

### Task 3 — All players

One array with the 10 players. Hover over it: is it still a tuple?

```
All players: 10
```

### Task 4 — Subs

```
With subs: Zed, Nova, Kaz, Rimo, Lynx, Blaze, Onyx
```

### Task 5 — The odds

In one line, `odd1`, `draw` and `odd2` (nested destructuring + renaming):

```
Odds: 1.6 / 4.2 / 2.3
```

Write `X: draw` (capital `X`) once: write the error. In the JS part, what would `draw` have been?

### Task 6 — MVP votes

Write `printVotes` with a typed rest parameter and the return type `void`. Call it with 2 names, then with all the votes (spread):

```
2 MVP votes: Zed, Mira
4 MVP votes: Nova, Falcon, Nova, Kaz
```

### Task 7 — The favorite, and the final score

1. Like the JS part, the favorite with `&&` only:

```
Atlas Gaming is more likely to win
```

2. Split the score and destructure the 2 parts in one line. Hover over them: the `Score` type checked the format, but what did `split` give back?

```
Final: Atlas Gaming 2 - 1 Sahara Esports (string)
```

3. Log the total goals with `goals1 + goals2` once: does it compile? What does it print? Fix it with `Number()`:

```
Total goals: 3
```

## Rules

- No `any`, no `as`.
- No `[0]` / `[1]` index reads, no `match.odds.team1`-style reads for the values: destructuring, spread and rest only.
- Task 7.1: `&&` only.

## Expected result

`tsc` prints nothing. **Console:**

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
Total goals: 3
```

## Done when

- [ ] Task 1: the 4 types, the 2 errors, the 2 rosters
- [ ] Task 2–4: the hovers on `others` and on all the players
- [ ] Task 5: the odds in one line, the `X` error
- [ ] Task 6: typed rest, called with spread
- [ ] Task 7: the favorite, the score parts are strings, `+` vs `Number()`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, count the votes per player. Start with `const votes = {};` and `votes[name] = (votes[name] ?? 0) + 1;` in a `for-of` loop: write the error. Give `votes` a `Record` type ([TS_S02 §7](../../../../../ts/md/TS_S02.md#flexible-objects-with-record)), then find the MVP:

```
MVP: Nova (2 votes)
```

## Hints

<details><summary>Task 1</summary>

`` type Score = `${number}:${number}`; ``: like `` `${ReadPermissions}-${WritePermissions}` `` in the notes, but the injected type is `number`, so any number fits on each side. `players: [Roster, Roster]` is a tuple whose 2 elements are tuples.

</details>

<details><summary>Task 2</summary>

Rest on a tuple keeps the positions that are left: 4 strings.

</details>

<details><summary>Task 7</summary>

`split` returns a `string[]`, whatever the string looked like: the type of `match.score` doesn't change what `split` gives back. `+` with 2 strings joins them, and that's valid code for TypeScript.

</details>
