# 09.13 — Challenge #2 (loops): Match report

> **Main topic:** the idea behind Challenge #2: `for-of` with `.entries()` for numbered lines, `Object.values` for an average, `Object.entries` with a lookup into the same object (`match[team]`), and counting occurrences into an object — [JS_S09.md §13](../../../md/JS_S09.md#13-challenge-2--football-loops)
> **Also uses:** `??` (S09 §6), ternary (S02 §21), `toFixed` (S02 §12)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

After the esports match of 09.08, the app writes a report: every MVP vote in order, the average odd, each odd with the full team name, and the vote count per player with the MVP. It's the football challenge again, with new data and one extra step: find the winner of the count.

## Revise first (10 min)

- [S09 §13 Challenge #2](../../../md/JS_S09.md#13-challenge-2--football-loops): the 3 steps and the bonus.

## Starting point

- `script.js`: the `match` object (6 MVP votes, 3 odds) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Numbered votes

```
Vote 1: Nova
Vote 2: Falcon
Vote 3: Nova
Vote 4: Kaz
Vote 5: Nova
Vote 6: Falcon
```

### Task 2 — The average odd

With `Object.values` and a `for-of`, compute the average odd. Log it with 2 decimals:

```
Average odd: 2.70
```

Log the raw number once too. Write in a comment why it isn't exactly `2.7`.

### Task 3 — Odds with team names

Loop over the entries of `match.odds`. The keys `team1` and `team2` are **also** keys of `match`: use `match[team]` to get the team name. `x` means a draw:

```
Odd of victory Atlas Gaming: 1.6
Odd of draw: 4.2
Odd of victory Sahara Esports: 2.3
```

### Task 4 — Count the votes

Build an object `votes`: player name → number of votes, in one `for-of` over `mvpVotes`. Use `??` so the first vote of a player starts from `0`. Then log each player (`vote` without `s` for 1):

```
Nova: 3 votes
Falcon: 2 votes
Kaz: 1 vote
```

### Task 5 — The MVP

Loop over the entries of `votes` and keep the player with the most votes:

```
🏆 MVP: Nova (3 votes)
```

## Rules

- Every loop is a `for-of` (with `.entries()`, `Object.values` or `Object.entries` where needed).
- Task 3: the team names come from `match[team]`, never typed.
- Task 4: one loop, no `if` (use `??`).

## Expected result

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

- [ ] Task 1: numbered with `.entries()`
- [ ] Task 2: the average, and why it's not exactly 2.7
- [ ] Task 3: team names looked up with `match[team]`
- [ ] Task 4: a count object built with `??`
- [ ] Task 5: the MVP found in a loop

## Bonus (optional)

A tie: add one more `'Falcon'` vote. Now Nova and Falcon both have 3. Change Task 5 so it logs `🏆 MVPs: Nova, Falcon (3 votes)`.

## Hints

<details><summary>Task 2</summary>

Decimal numbers are stored in binary, so small errors appear when you add them ([S12 §1](../../../md/JS_S12.md#1-converting--checking-numbers)). Round only for display.

</details>

<details><summary>Task 3</summary>

`for (const [team, odd] of Object.entries(match.odds))`, then `team === 'x' ? 'draw' : `victory ${match[team]}``.

</details>

<details><summary>Task 4</summary>

`votes[player] = (votes[player] ?? 0) + 1;`: the first time, `votes[player]` is `undefined`, so `??` gives `0`.

</details>
