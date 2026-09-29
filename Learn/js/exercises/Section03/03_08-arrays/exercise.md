# 03.08 — Arrays: Road trip playlist

> **Main topic:** creating arrays, zero-based indexes, `length`, the last element, changing a `const` array, arrays inside arrays, and function calls as array values — [JS_S03.md §8](../../../md/JS_S03.md#8-arrays)
> **Also uses:** functions (S03 §2–4), `Math.trunc` and `%` (S12 §2–3), `join` (S11 §1), `textContent` (S07 §2)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + page

## Goal

You build the playlist of a music app with 2 arrays: song titles and durations. You read songs by position, find the last one without counting, learn the `new Array` trap, change a song in a `const` array, and store a "now playing" record with an array inside it. At the end, the "now playing" card shows on the page.

## Revise first (10 min)

- [S03 §8 Arrays](../../../md/JS_S03.md#8-arrays): the 2 syntaxes, `[0]`, `length`, `[length - 1]`, "a `const` array can be mutated", any type inside, and function calls as values.
- [S12 §3](../../../md/JS_S12.md#3-remainder-operator-): the remainder `%`.

## Starting point

- `script.js`: one `// TODO Task N` marker per task.
- `index.html`: a "now playing" card with `.np-title`, `.np-artist`, `.np-time` and `.np-tags`. It loads `script.js` with `defer`.
- `style.css`: finished.

**The playlist:**

| # | Title | Duration (seconds) |
|---|---|---|
| 1 | Atlas | 215 |
| 2 | Desert Rose | 187 |
| 3 | Casablanca Nights | 243 |
| 4 | Blue City | 199 |
| 5 | Ocean Drive | 262 |

## Tasks

### Task 1 — 2 arrays, 2 syntaxes

- `playlist`: the 5 titles, with the **literal** syntax `[ ]`
- `durations`: the 5 durations, with the **constructor** syntax `new Array(…)`

Log these 5 lines. Use `length` for the count and for the last song: never type `4` or `5`.

```
First: Atlas
Third: Casablanca Nights
Songs: 5
Last: Ocean Drive
Song 10: undefined
```

Write in a comment why "Third" is at index `2`, and why asking for a song that doesn't exist gives no error.

### Task 2 — The `new Array` trap

Create `const a = new Array(3);` and `const b = [3];`. Log their length and their first element:

```
new Array(3): length 3, first undefined
[3]: length 1, first 3
```

Write in a comment why `new Array(3)` doesn't make `[3]`, while `new Array(215, 187, …)` in Task 1 worked fine.

### Task 3 — Change a `const` array

1. Replace `Desert Rose` with `Sahara Sun` (by its index). Log the playlist joined with `' · '`:

```
Atlas · Sahara Sun · Casablanca Nights · Blue City · Ocean Drive
```

2. Now try `playlist = ['Silence'];`. Write the error in a comment, then comment the line out.
3. Answer in a comment: why is step 1 allowed and step 2 not, when both "change" the playlist?

### Task 4 — An array inside an array

Create `nowPlaying`, an array of 5 values of different types, in this order: the first title (from `playlist`, not typed), the artist `'Imane'`, the first duration (from `durations`), `true` (liked), and an array of tags `['road', 'summer', 'chill']`.

Log:

```
Now playing: Atlas by Imane (liked: true)
Tags: 3 · the second one is summer
```

Every value comes from `nowPlaying`, with indexes.

### Task 5 — Function calls as array values

Write `formatDuration(seconds)`: it returns the time as `m:ss`. `215` → `'3:35'`, `187` → `'3:07'` (always 2 digits for the seconds).

1. Create `shortList`: an array of 3 values, made **directly** from 3 calls: the first duration, the second one, and the last one (with `length`). Log it joined:

```
3:35 · 3:07 · 4:22
```

2. Log the length of the whole playlist. Add the 5 durations by index (no loop yet), and format the sum:

```
Playlist: 18:26
```

Write in a comment what would be painful here with 100 songs (§15 fixes it).

### Task 6 — The card on the page

From `nowPlaying` and `formatDuration`:
- `.np-title` → `Atlas`
- `.np-artist` → `Imane`
- `.np-time` → `3:35`
- `.np-tags` → `#road #summer #chill` (by index, 3 values)

## Rules

- `playlist` uses `[ ]`, `durations` uses `new Array(…)`.
- Never type an index you can get from `length` (the last element, the count).
- No loops, no array methods except `join` (loops are §15–19).
- Never type a title or a duration outside the 2 arrays.

## Expected result

**Console:**

```
First: Atlas
Third: Casablanca Nights
Songs: 5
Last: Ocean Drive
Song 10: undefined
new Array(3): length 3, first undefined
[3]: length 1, first 3
Atlas · Sahara Sun · Casablanca Nights · Blue City · Ocean Drive
Now playing: Atlas by Imane (liked: true)
Tags: 3 · the second one is summer
3:35 · 3:07 · 4:22
Playlist: 18:26
```

**Page:** the card shows `Atlas`, `Imane`, `3:35` and `#road #summer #chill`.

## Done when

- [ ] Task 1: 2 syntaxes, 5 lines with `length`, and the 2 answers
- [ ] Task 2: the `new Array(3)` trap explained
- [ ] Task 3: the song changed, the reassign error, and why one is allowed
- [ ] Task 4: `nowPlaying` with a nested array, and the 2 lines
- [ ] Task 5: `formatDuration`, `shortList` from calls, and the total
- [ ] Task 6: the card on the page
- [ ] Rules: no typed last index, no loops

## Bonus (optional)

Add a 6th song at the end **by index** (`playlist[playlist.length] = …`), without `push`. Then log `Songs: 6` and `Last: …` again, with the same code as Task 1. Why does this index always point just after the last element?

## Hints

<details><summary>Task 1</summary>

Indexes start at `0`: the 1st element is `[0]`, the last is `[length - 1]`. A missing element is `undefined`, like a missing property.

</details>

<details><summary>Task 2</summary>

With **one** number, the constructor makes an **empty** array of that length. With 2 or more values, it puts the values inside.

</details>

<details><summary>Task 3</summary>

`const` protects the **variable** (the box can't point to another array), not the **content** of the array ([§8](../../../md/JS_S03.md#8-arrays)).

</details>

<details><summary>Task 5</summary>

Minutes: `Math.trunc(seconds / 60)`. Seconds: `seconds % 60`. For 2 digits: a ternary, `sec < 10 ? '0' + sec : sec`.

</details>
