# 02.12 — Challenge #2 (message with values): Who runs faster?

> **Main topic:** the idea behind Challenge #2: compare two computed values with `if / else`, and print a clear message that shows the values, rounded with `toFixed` — [JS_S02.md §12](../../../md/JS_S02.md#12-challenge-2--bmi-message)
> **Also uses:** functions (S03 §2), objects (S03 §11), `else if` (S02 §15)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console

## Goal

A running club compares members who ran different distances. Pace (minutes per km) is the fair way to compare them. You compute it, print who is faster in a sentence with the rounded values, and handle a tie. You also find out why you must compare **numbers**, not the strings that `toFixed` gives back.

## Revise first (10 min)

- [S02 §12 Challenge #2](../../../md/JS_S02.md#12-challenge-2--bmi-message): the message with `${BMIMark.toFixed(1)}`, and the note about `.toFixed(n)`.
- [S02 §13 Type Conversion & Coercion](../../../md/JS_S02.md#13-type-conversion--coercion): `'23' > '180'` is `true`. Why?
- [S03 §11 Objects](../../../md/JS_S03.md#11-objects): reading a property with the dot.

## Starting point

- `script.js`: 6 runner objects (`name`, `km`, `minutes`), and one `// TODO Task N` marker per task.
- `index.html`: a race board (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The formulas:**
- pace = minutes ÷ km (in min/km, **smaller** = faster)
- speed = km ÷ (minutes ÷ 60) (in km/h)

## Tasks

### Task 1 — Pace

Write `calcPace(runner)`. It takes a runner object and returns the pace as a **number**.

`calcPace(sara)` → `5.2` · `calcPace(karim)` → `5.75`

### Task 2 — The message

Write `comparePace(runner1, runner2)`. It logs **one** sentence. The faster runner always comes first:

- one runner is faster: `Sara's pace (5.20 min/km) is faster than Omar's (5.50 min/km)!`
- same pace: `Same pace for Nora and Adam: 5.50 min/km. It's a tie!`

Paces are shown with **2 decimals**. Call it for the 3 pairs:

```
Sara's pace (5.20 min/km) is faster than Omar's (5.50 min/km)!
Karim's pace (5.75 min/km) is faster than Lina's (6.20 min/km)!
Same pace for Nora and Adam: 5.50 min/km. It's a tie!
```

The calls are `comparePace(sara, omar)`, `comparePace(lina, karim)` and `comparePace(nora, adam)`. Look at the second one: Lina is passed first, but Karim is printed first.

### Task 3 — Speed

Write `calcSpeed(runner)`, which returns km/h as a number. Then add a second line to `comparePace`: the speeds, with **1 decimal**, in the order of the parameters:

```
Sara's pace (5.20 min/km) is faster than Omar's (5.50 min/km)!
Speeds: Sara 11.5 km/h · Omar 10.9 km/h
```

### Task 4 — The `toFixed` trap

Create `const slowPace = 10;` and `const fastPace = 9.5;`. Log these 3 lines:

```
Numbers: 9.5 < 10 is true
Strings: 9.50 < 10.00 is false
toFixed gives a: string
```

- line 1 compares the numbers
- line 2 compares `fastPace.toFixed(2)` with `slowPace.toFixed(2)`
- line 3 uses `typeof`

Write in a comment why line 2 is `false`, and what rule this gives you for `comparePace`.

## Rules

- `calcPace` and `calcSpeed` **return numbers**. Round only inside the template literals.
- Compare the numbers, never the `toFixed` strings.
- `comparePace` uses `calcPace` and `calcSpeed`. It doesn't repeat the formulas.
- One `if / else if / else` in `comparePace`.
- Every name and number in the messages comes from the objects or the functions.

## Expected result

```
Sara's pace (5.20 min/km) is faster than Omar's (5.50 min/km)!
Speeds: Sara 11.5 km/h · Omar 10.9 km/h
Karim's pace (5.75 min/km) is faster than Lina's (6.20 min/km)!
Speeds: Lina 9.7 km/h · Karim 10.4 km/h
Same pace for Nora and Adam: 5.50 min/km. It's a tie!
Speeds: Nora 10.9 km/h · Adam 10.9 km/h
Numbers: 9.5 < 10 is true
Strings: 9.50 < 10.00 is false
toFixed gives a: string
```

## Done when

- [ ] Task 1: `calcPace` returns a number
- [ ] Task 2: 3 messages, the faster runner first, and the tie
- [ ] Task 3: the speed line after each message
- [ ] Task 4: the 3 lines, and the comment about string comparison
- [ ] Rules: numbers compared, rounding only for display

## Bonus (optional)

Show the gap: when one runner is faster, add how many **seconds per km** faster, rounded to a whole number: `Sara's pace (5.20 min/km) is faster than Omar's (5.50 min/km)! (18 s/km faster)`. Use `Math.round` (S12 §2). Check the numbers by hand: 0.3 min = 18 s.

## Hints

<details><summary>Task 1</summary>

`runner.minutes / runner.km`.

</details>

<details><summary>Task 2</summary>

Compute both paces once, at the top of the function, in two `const`. Then: `if (pace1 < pace2) … else if (pace2 < pace1) … else …`. The `else` is the tie.

</details>

<details><summary>Task 3</summary>

`52 / 60` is the time in hours. Watch the `( )` ([§8](../../../md/JS_S02.md#8-operator-precedence)).

</details>

<details><summary>Task 4</summary>

Two strings are compared character by character, from the left, like words in a dictionary. Compare the first character of `'9.50'` and of `'10.00'`.

</details>
