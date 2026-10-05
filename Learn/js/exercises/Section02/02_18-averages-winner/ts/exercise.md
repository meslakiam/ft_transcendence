# 02.18 TS — Tuples & a Result Union: Hackathon finals, typed

> **TS part of:** [02.18 — Challenge #3 (averages + winner)](../exercise.md) (the same finals and rules)
> **Main topic:** exactly 3 scores with a tuple, and the winner as a **discriminated union** result, separate from the output — [TS_S05.md §6](../../../../../ts/md/TS_S05.md#a-rest-parameter-with-a-tuple), [TS_S07.md §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)
> **Also uses:** literal types & aliases (TS_S02 §8–9), `Record` with literal keys (TS_S07 §9), the spread operator (TS_S05 §5), `switch` (JS S02 §19), precedence (JS S02 §8)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The hackathon finals again, built the way a real app would: the scores are **data** (a typed array of finals), each final has exactly 3 scores per team (a tuple), and the decision returns a **result object** instead of logging. Another function turns that result into text. TypeScript then checks the parts the JS part could get wrong: a missing team, a 4th judge, the precedence bug of Task 4 (`avgAlpha === avgBeta >= MIN_AVERAGE`), and a `gap` read on a result that has none. You train modelling the outcome of a decision as a union type.

## Revise first (10 min)

- [TS_S05 §6 A rest parameter with a tuple](../../../../../ts/md/TS_S05.md#a-rest-parameter-with-a-tuple).
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type): literal keys, all of them required.
- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): the `switch` note.
- [JS S02 §18 Challenge #3](../../../../md/JS_S02.md#18-challenge-3--gymnastics-teams): the 4 branches.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `MIN_AVERAGE` (`7`), the judges' scores in a comment, and one `// TODO Task N` marker per task.
- `index.html`: the trophy page of the JS part (`../style.css`). It loads `dist/app.js`.

**The rules** (the same as the JS part): a team wins with the higher average **and** at least `MIN_AVERAGE` · a draw counts only when both averages are equal **and** at least `MIN_AVERAGE` · else no winner.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_18-averages-winner/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Exactly 3 judges

1. Create `type Scores = [number, number, number];`.
2. Write `calcAverage(...scores: Scores): number`.

`calcAverage(8, 7, 9)` → `8` · `calcAverage(6, 9, 7.5)` → `7.5`

3. Call `calcAverage(8, 7)` on purpose. Write the error, then delete the call.

### Task 2 — The finals as data

1. Create `type Team = 'Alpha' | 'Beta';` and `type Final`: a `year` (number) and `scores`, a `Record` from each `Team` to its `Scores`.
2. Create `const finals: Final[]` with the 5 finals of the comment.
3. Add a 6th final on purpose, twice, one at a time. Write each error, then delete it:
   - with scores for `Alpha` only
   - with 4 scores for `Alpha`

### Task 3 — The decision, as a result object

1. Create the union `FinalResult`, with a `kind` property in each member:
   - `kind: 'win'`, with `winner` (a `Team`) and `gap` (a number)
   - `kind: 'draw'`
   - `kind: 'none'`
2. Write `decideWinner(avgAlpha: number, avgBeta: number): FinalResult`, with one `if / else if / else if / else`. It **returns** the result, it never logs. The `gap` is the difference between the averages (always positive).
3. Write the draw condition as `avgAlpha === avgBeta >= MIN_AVERAGE` on purpose (the "time saver" of the JS part). Write the error, and answer: which operator runs first, and what 2 types does `===` get? Then fix it.

### Task 4 — The text, and the 5 finals

1. Write `formatResult(result: FinalResult): string` with a `switch` on `result.kind`, one `return` per case:
   - `'win'` → `🏆 <winner> wins by <gap> points!`
   - `'draw'` → `🤝 Both teams win!`
   - `'none'` → `😭 No winner this year.`
2. Add `console.log(result.gap);` **before** the `switch` on purpose. Write the error, then delete the line.
3. Loop over `finals`. For each final, compute the 2 averages with `calcAverage` (spread the tuples into it), log the averages line, then the result line:

```
Final 2023 — Alpha: 8, Beta: 7.5
🏆 Alpha wins by 0.5 points!
```

## Rules

- No `any`.
- The number `7` is never typed: use `MIN_AVERAGE`.
- `decideWinner` returns a `FinalResult` and never logs. `formatResult` is the only place with the result texts.
- The scores live only in `finals`.
- The gap is computed, never typed.

## Expected result

`tsc` prints nothing. **Console:**

```
Final 2023 — Alpha: 8, Beta: 7.5
🏆 Alpha wins by 0.5 points!
Final 2024 — Alpha: 7, Beta: 8.5
🏆 Beta wins by 1.5 points!
Final 2025 — Alpha: 7, Beta: 7
🤝 Both teams win!
Final 2026 — Alpha: 6, Beta: 5
😭 No winner this year.
Final 2027 — Alpha: 6, Beta: 6
😭 No winner this year.
```

## Done when

- [ ] Task 1: `Scores`, `calcAverage` with a tuple rest parameter, and the 2-scores error
- [ ] Task 2: `Team`, `Final`, the 5 finals, and the 2 errors
- [ ] Task 3: `FinalResult`, `decideWinner` returns, and the precedence error explained
- [ ] Task 4: `formatResult` with a `switch`, the `gap` error, and the 10 lines
- [ ] Rules: no `any`, no typed `7`, result logic and text separate

## Bonus (optional)

Delete the `case 'none':` of `formatResult` and run `tsc`. Write the error: TypeScript knows that a `'none'` result would reach the end of the function with nothing to return. Put it back. Then add a 4th kind, `{ kind: 'cancelled'; reason: string }`, to `FinalResult`: where does `tsc` send you? Make `decideWinner` return it when a team's average is `0` (`reason`: `'Alpha didn't show up'`).

## Hints

<details><summary>Task 1</summary>

With a tuple, `calcAverage(8, 7)` is refused: it's like 3 parameters ([TS_S05 §6](../../../../../ts/md/TS_S05.md#a-rest-parameter-with-a-tuple)). Inside, `scores[0]`, `scores[1]` and `scores[2]` are numbers.

</details>

<details><summary>Task 2</summary>

`scores: Record<Team, Scores>`: with literal keys, every key is required ([TS_S07 §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type), the note). An item: `{ year: 2023, scores: { Alpha: [8, 7, 9], Beta: [6, 9, 7.5] } }`.

</details>

<details><summary>Task 3</summary>

Each member of the union is an object type with its own literal `kind` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)). `>=` is above `===` in the precedence list, so `avgBeta >= MIN_AVERAGE` runs first and gives a boolean.

</details>

<details><summary>Task 4</summary>

Inside `case 'win':`, TypeScript knows `result` has `winner` and `gap`. Outside, `result` could be a draw, which has no `gap`. `calcAverage(...f.scores.Alpha)`: spread a `Scores` tuple into the 3 parameters ([TS_S05 §5](../../../../../ts/md/TS_S05.md#5-the-spread-operator)).

</details>
