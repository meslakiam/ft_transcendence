# 09.13 TS — Challenge #2, Typed: Match report, typed

> **TS part of:** [09.13 — Challenge #2 (loops)](../exercise.md) (the same match report; do the JS part first)
> **Main topic:** the JS trick "the keys `team1` and `team2` of `odds` are also keys of `match`" is invisible to TypeScript with `Object.entries` (a `string` key); with a key type derived from `Match['odds']`, a check on `'x'` **narrows** the key to `'team1' | 'team2'`, and `match[team]` compiles — [TS_S10.md §7](../../../../../ts/md/TS_S10.md#7-understanding-indexed-access-types), [TS_S07.md §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)
> **Also uses:** `keyof` (TS_S10 §5), `Record` (TS_S07 §9), tuples & a possibly `undefined` variable (TS_S02 §6, §11), `as` (TS_S02 §12)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the match report again, with a `Match` type. Most of the challenge types itself, but Task 3 doesn't compile at first: a `string` from `Object.entries` can't be used to look into `match`. You derive the key type from the `Match` type itself, and let a literal check narrow it, so TypeScript also makes you handle the draw (`x` is not a key of `match`). The vote count gets a `Record`, and the MVP search a variable that may stay empty. You train narrowing a union of key names.

## Revise first (10 min)

- [TS_S10 §5 `keyof`](../../../../../ts/md/TS_S10.md#5-extracting-keys-with-keyof) and [§7 Indexed access types](../../../../../ts/md/TS_S10.md#7-understanding-indexed-access-types).
- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): a check on a literal type narrows.
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type).
- [JS S09 §13 Challenge #2](../../../../md/JS_S09.md#13-challenge-2--football-loops).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `match` object of the JS part, **without** a type, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the report page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_13-match-loops/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Numbered votes

Create `type Match` (`team1`, `team2`, `mvpVotes`, and `odds` with its 3 keys) and give `match` this type. Like the JS part:

```
Vote 1: Nova
Vote 2: Falcon
Vote 3: Nova
Vote 4: Kaz
Vote 5: Nova
Vote 6: Falcon
```

### Task 2 — The average odd

Like the JS part: the raw average, then with 2 decimals.

```
2.7000000000000006
Average odd: 2.70
```

Answer in a comment: can a type catch this small error? Why not?

### Task 3 — Odds with team names

1. Loop over `Object.entries(match.odds)` and use `match[team]` like the JS part: write the error.
2. Derive the key type from your `Match` type: `type OddKey = keyof Match['odds'];`. Hover over it. Loop over the keys with `as OddKey[]` (you know they come from `odds`), and read each odd with `match.odds[team]`.
3. Use `match[team]` **before** checking for `'x'` once: write the error. What does it tell you about the draw?
4. Write the ternary of the JS part, and hover over `team` in its `false` branch:

```
Odd of victory Atlas Gaming: 1.6
Odd of draw: 4.2
Odd of victory Sahara Esports: 2.3
```

### Task 4 — Count the votes

Like the JS part, `const votes = {};` and one loop with `??`: write the error, then give `votes` a `Record` type:

```
Nova: 3 votes
Falcon: 2 votes
Kaz: 1 vote
```

### Task 5 — The MVP

Keep the best entry in `let best: [string, number] | undefined;` (a tuple, like the entries), in a `for-of` over the entries of `votes`. After the loop, log `best[0]` once without a check: write the error. Why can TypeScript not be sure that the loop found someone? Add the check:

```
🏆 MVP: Nova (3 votes)
```

## Rules

- No `any`, and only one `as` (on the keys in Task 3).
- Every loop is a `for-of`.
- Task 3: the team names come from `match[team]`, never typed. Task 4: one loop, no `if` (use `??`).

## Expected result

`tsc` prints nothing. **Console:**

```
Vote 1: Nova
Vote 2: Falcon
Vote 3: Nova
Vote 4: Kaz
Vote 5: Nova
Vote 6: Falcon
2.7000000000000006
Average odd: 2.70
Odd of victory Atlas Gaming: 1.6
Odd of draw: 4.2
Odd of victory Sahara Esports: 2.3
Nova: 3 votes
Falcon: 2 votes
Kaz: 1 vote
🏆 MVP: Nova (3 votes)
```

## Done when

- [ ] Task 1: `Match`, numbered votes
- [ ] Task 2: the average, and why types can't help
- [ ] Task 3: the `string` key error, `OddKey`, the `'x'` error, the narrowed key
- [ ] Task 4: the `{}` error and a `Record`
- [ ] Task 5: `best` may be `undefined`, then checked
- [ ] Rules: no `any`, one `as`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add one more `'Falcon'` vote and log all the winners of a tie: `🏆 MVPs: Nova, Falcon (3 votes)`. Which type do you need now for the winners, and for the best count?

## Hints

<details><summary>Task 3</summary>

`Match['odds']` is the type of the `odds` property, and `keyof` of it is `'team1' | 'x' | 'team2'`. `match` has `team1` and `team2`, but no `x`: TypeScript refuses `match[team]` while `team` may still be `'x'`. After `team === 'x'` is false, only `'team1' | 'team2'` is left ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions): a comparison with a literal narrows).

</details>

<details><summary>Task 5</summary>

TypeScript doesn't run the loop: for it, the loop may run 0 times (no votes), so `best` may still be `undefined` after it.

</details>
