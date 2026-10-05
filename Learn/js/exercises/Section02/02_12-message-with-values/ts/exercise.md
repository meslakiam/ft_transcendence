# 02.12 TS — Typed Objects & Return Types: Who runs faster?

> **TS part of:** [02.12 — Challenge #2 (message with values)](../exercise.md) (the same runners)
> **Main topic:** an object type for the data, functions with return types, and an optional property with `??` — [TS_S02.md §9](../../../../../ts/md/TS_S02.md#9-type-aliases-custom-types), [§10](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types), [§14–15](../../../../../ts/md/TS_S02.md#14-optional-parameters--properties)
> **Also uses:** arrays of a custom type (TS_S04), the array spread (TS_S05 §5), `else if` (JS S02 §15), `sort` (JS S11 §22), `toFixed` (JS S02 §12)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The running club compares paces again, with a real `Runner` type. TypeScript now finds a runner with a missing or misspelled property, a pace that comes back as a `toFixed` string, and a misspelled property inside a formula. Then some runners get a nickname (optional), and you build a leaderboard sorted by pace, without changing the original list. You train typing data and functions, and handling a property that may be missing.

## Revise first (10 min)

- [TS_S02 §9 Object type aliases](../../../../../ts/md/TS_S02.md#object-type-aliases) and [§10 Return types](../../../../../ts/md/TS_S02.md#return-value-types).
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties) and [§15 `??`](../../../../../ts/md/TS_S02.md#15-nullish-coalescing).
- [TS_S04 §7](../../../../../ts/md/TS_S04.md#7-compiling--running-the-calculator): the errors for a missing or misspelled property.
- [JS S11 §22 Sorting Arrays](../../../../md/JS_S11.md#22-sorting-arrays).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 6 runner objects of the JS part (no types yet), a `runners` array, and one `// TODO Task N` marker per task.
- `index.html`: the race board of the JS part (`../style.css`). It loads `dist/app.js`.

**The formula:** pace = minutes ÷ km, in min/km. **Smaller** = faster.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_12-message-with-values/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The `Runner` type

1. Create the type alias `Runner`: `name`, `km`, `minutes`. Give the type to the 6 runners, and to `runners` (an array of `Runner`).
2. Break it twice on purpose, one at a time. Write each error, then undo:
   - remove `minutes` from `lina`
   - write `minuts` instead of `minutes` in `lina`

### Task 2 — Pace, with a return type

1. Write `calcPace(r: Runner): number`.

`calcPace(sara)` → `5.2` · `calcPace(karim)` → `5.75`

2. Break it twice on purpose, one at a time. Write each error, then undo:
   - return the pace with `.toFixed(2)` at the end
   - write `r.minute` instead of `r.minutes`

### Task 3 — The message, and a nickname

1. Some runners have a **nickname**. Add an optional `nickname` (a string) to `Runner`, and give `omar` the nickname `'Omar the Rocket'`. The other runners don't change.
2. Write `displayName(r: Runner): string`: the nickname when there is one, else the name. Use `??`.
3. Write `comparePace(a: Runner, b: Runner): string`. It **returns** one sentence (it doesn't log). The faster runner always comes first, the paces have 2 decimals, and the names come from `displayName`:
   - one is faster: `Sara's pace (5.20 min/km) is faster than Omar the Rocket's (5.50 min/km)!`
   - same pace: `Same pace for Nora and Adam: 5.50 min/km. It's a tie!`
4. Log `comparePace(sara, omar)`, `comparePace(lina, karim)` and `comparePace(nora, adam)`.

### Task 4 — The leaderboard

1. Write `rankByPace(list: Runner[]): Runner[]`. It returns a **new** array sorted by pace (fastest first). It doesn't change `list`.
2. Log one line per runner, then the original order, to prove it didn't change:

```
1. Sara — 5.20 min/km
2. Omar the Rocket — 5.50 min/km
3. Nora — 5.50 min/km
4. Adam — 5.50 min/km
5. Karim — 5.75 min/km
6. Lina — 6.20 min/km
Original order: Sara, Omar, Lina, Karim, Nora, Adam
```

## Rules

- No `any`.
- `calcPace` returns a number. Round only inside the template literals.
- Compare the **numbers**, never the `toFixed` strings.
- `comparePace` uses `calcPace` and `displayName`: no formula or `??` written twice.
- `rankByPace` doesn't change its parameter.

## Expected result

`tsc` prints nothing. **Console:**

```
Sara's pace (5.20 min/km) is faster than Omar the Rocket's (5.50 min/km)!
Karim's pace (5.75 min/km) is faster than Lina's (6.20 min/km)!
Same pace for Nora and Adam: 5.50 min/km. It's a tie!
1. Sara — 5.20 min/km
2. Omar the Rocket — 5.50 min/km
3. Nora — 5.50 min/km
4. Adam — 5.50 min/km
5. Karim — 5.75 min/km
6. Lina — 6.20 min/km
Original order: Sara, Omar, Lina, Karim, Nora, Adam
```

## Done when

- [ ] Task 1: `Runner`, 6 typed runners, and the 2 errors
- [ ] Task 2: `calcPace` with a return type, and the 2 errors
- [ ] Task 3: the optional `nickname`, `displayName` with `??`, and the 3 sentences
- [ ] Task 4: `rankByPace` returns a new sorted array, and the 7 lines
- [ ] Rules: no `any`, numbers compared, the original list unchanged

## Bonus (optional)

`comparePace` compares the numbers. Write the comparison with `calcPace(a).toFixed(2) < calcPace(b).toFixed(2)` instead, and test `comparePace(lina, karim)` with Lina's minutes changed to `50` (pace `10.00`). Does `tsc` complain? What does it print, and why? (JS S02 §13: two strings are compared like words in a dictionary.) Undo both changes.

## Hints

<details><summary>Task 1</summary>

`const sara: Runner = { … };` With the type on the variable, TypeScript checks every property: a missing one, or one it doesn't know ([TS_S04 §7](../../../../../ts/md/TS_S04.md#7-compiling--running-the-calculator)).

</details>

<details><summary>Task 2</summary>

`toFixed` returns a string, and the return type says `number`. A misspelled property is caught because `Runner` lists the exact property names; the message even suggests the right one.

</details>

<details><summary>Task 3</summary>

`nickname?: string`: inside the function, `r.nickname` is `string | undefined` ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-properties)). `??` uses the right side only when the left side is `null` or `undefined` ([TS_S02 §15](../../../../../ts/md/TS_S02.md#the-fix-)).

</details>

<details><summary>Task 4</summary>

`sort` changes the array it's called on, so copy first: `[...list].sort(…)` ([TS_S05 §5](../../../../../ts/md/TS_S05.md#spreading-an-array)). Sort numbers with `(a, b) => calcPace(a) - calcPace(b)` ([JS S11 §22](../../../../md/JS_S11.md#22-sorting-arrays)). Runners with the same pace keep their order.

</details>
