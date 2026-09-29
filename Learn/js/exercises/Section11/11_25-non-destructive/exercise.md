# 11.25 — Non-destructive alternatives: Playlist remix

> **Main topic:** the ES2023 methods that return a **new** array and leave the original alone: `toReversed()` (vs `reverse`), `toSorted()` (vs `sort`), `toSpliced()` (vs `splice`), `with(index, value)` (vs `arr[i] = value`) — [JS_S11.md §25](../../../md/JS_S11.md#25-non-destructive-alternatives)
> **Also uses:** compare functions (S11 §22), `join` (S11 §1), arrow functions (S03)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A music app shows the same playlist in several views: reversed, sorted, shortened, with one track replaced, with a track moved up. Every view is a **new** array: at the end, `playlist` and `durations` are exactly as they started.

## Revise first (10 min)

- [S11 §25 Non-Destructive Alternatives](../../../md/JS_S11.md#25-non-destructive-alternatives): the table (mutating → non-destructive) and the 4 examples.

## Starting point

- `script.js`: `playlist` (6 track names) and `durations` (6 lengths in seconds), plus one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `toReversed`

```
Reversed: Outro, Sahara, Medina, Atlas, Sunrise, Intro
Original: Intro, Sunrise, Atlas, Medina, Sahara, Outro
```

### Task 2 — `toSorted`

Sort `durations` shortest first (a compare function), then the track names A to Z. Keep the sorted durations in a variable, and check it is **not** the same array as `durations`:

```
Shortest first: 60, 95, 185, 200, 210, 240
A–Z: Atlas, Intro, Medina, Outro, Sahara, Sunrise
durations still: 95, 210, 185, 240, 200, 60 · new array: true
```

Compare with Task 1 of the sorting exercise (11.22): what did `sort` return there?

### Task 3 — `toSpliced`

It takes the same arguments as `splice` (start, how many to delete). Remove `Atlas` and `Medina`, then keep only the first 2 tracks:

```
Without Atlas & Medina: Intro, Sunrise, Sahara, Outro
Only the first 2: Intro, Sunrise
```

### Task 4 — `with`

A live version of `Medina` replaces the studio one (index 3):

```
Live version: Intro, Sunrise, Atlas, Medina (live), Sahara, Outro
```

What is the mutating way to do the same thing, and what would it change?

### Task 5 — A helper built on `with`

Write `moveUp(list, i)`: it returns a **new** list where the item at `i` and the item at `i - 1` switch places. Use `with` twice (chained). Then test it, and use it twice in a row to move `Outro` up 2 places:

```
Atlas moved up: Intro, Atlas, Sunrise, Medina, Sahara, Outro
Outro moved up twice: Intro, Sunrise, Atlas, Outro, Medina, Sahara
```

### Task 6 — Final check

```
Original: Intro, Sunrise, Atlas, Medina, Sahara, Outro
Total: 990 s
```

## Rules

- Never use `reverse`, `sort`, `splice` or `arr[i] = ...` in this exercise.
- `playlist` and `durations` never change: Task 6 proves it.

## Expected result

```
Reversed: Outro, Sahara, Medina, Atlas, Sunrise, Intro
Original: Intro, Sunrise, Atlas, Medina, Sahara, Outro
Shortest first: 60, 95, 185, 200, 210, 240
A–Z: Atlas, Intro, Medina, Outro, Sahara, Sunrise
durations still: 95, 210, 185, 240, 200, 60 · new array: true
Without Atlas & Medina: Intro, Sunrise, Sahara, Outro
Only the first 2: Intro, Sunrise
Live version: Intro, Sunrise, Atlas, Medina (live), Sahara, Outro
Atlas moved up: Intro, Atlas, Sunrise, Medina, Sahara, Outro
Outro moved up twice: Intro, Sunrise, Atlas, Outro, Medina, Sahara
Original: Intro, Sunrise, Atlas, Medina, Sahara, Outro
Total: 990 s
```

## Done when

- [ ] Task 1: `toReversed`, original shown intact
- [ ] Task 2: `toSorted` on numbers and strings, proved to be a new array
- [ ] Task 3: `toSpliced` with 2 arguments and with 1
- [ ] Task 4: `with`, and the mutating way explained
- [ ] Task 5: `moveUp` with 2 chained `with`s
- [ ] Task 6: the originals unchanged

## Bonus (optional)

1. The playlist Z to A in one chain of 2 non-destructive methods: `Sunrise, Sahara, Outro, Medina, Intro, Atlas`.
2. Try `playlist.with(10, 'Encore')`. What happens, and how is it different from `playlist[10] = 'Encore'`?

## Hints

<details><summary>Task 3</summary>

With one argument, `toSpliced(start)` removes everything from `start` to the end.

</details>

<details><summary>Task 5</summary>

The first `with` puts `list[i]` at `i - 1`. The second one, called on that new array, puts the old `list[i - 1]` at `i`. Read both values from `list` (the original), not from the new array.

</details>
