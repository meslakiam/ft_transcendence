# 03.08 TS — Array Types & Tuples: Road trip playlist, typed

> **TS part of:** [03.08 — Arrays](../exercise.md) (the same playlist and "now playing" card; do the JS part first)
> **Main topic:** array types (`string[]`, `number[]`, `Array<string>`), the `any[]` that `new Array(3)` gives you, and **tuples** for an array whose positions have different types — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#6-array-types--tuples)
> **Also uses:** `any` (TS_S02 §5), `const` (TS_S05 §2), `as const` (TS_S07 §10), typed `querySelector` (TS_S15 §5), `padStart` (JS S09 §22), `textContent` (JS S07 §2)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You build the playlist of the JS part again and read what TypeScript infers for each array. The `new Array(3)` trap gets a TypeScript twist: it gives an `any[]`, and `any` switches the checks off. You lock a track list so it can't change at all, and you turn the "now playing" record, an array with 5 different types, into a **tuple**, so every position keeps its own type. You train reading array types and choosing between an array and a tuple.

## Revise first (10 min)

- [TS_S02 §6 Array Types & Tuples](../../../../../ts/md/TS_S02.md#6-array-types--tuples): inferred and explicit arrays, `Array<…>`, tuples.
- [TS_S02 §5 The `any` type](../../../../../ts/md/TS_S02.md#the-any-type).
- [TS_S07 §10 Constant Types with `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const): a readonly tuple, and the note "`const` alone isn't the same".
- [JS S03 §8 Arrays](../../../../md/JS_S03.md#8-arrays).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the "now playing" card of the JS part (`../style.css`): `.np-title` (`<h1>`), `.np-artist`, `.np-time` and `.np-tags` (`<p>`). It loads `dist/app.js`.

**The playlist** (the same as the JS part):

| # | Title | Duration (seconds) |
|---|---|---|
| 1 | Atlas | 215 |
| 2 | Desert Rose | 187 |
| 3 | Casablanca Nights | 243 |
| 4 | Blue City | 199 |
| 5 | Ocean Drive | 262 |

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_08-arrays/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Inferred array types

1. Create `playlist` with `[ ]` and `durations` with `new Array(…)`, like the JS part, with **no** type annotations. Hover over both and write their types.
2. Add `playlist.push(215);` on purpose. Run `tsc`, write the error, delete it.
3. Log the 5 lines of the JS part (use `length`, never type `4` or `5`):

```
First: Atlas
Third: Casablanca Nights
Songs: 5
Last: Ocean Drive
Song 10: undefined
```

4. Hover over `playlist[9]` in your `Song 10` line. What type does TypeScript give it, and what does the console show? Write why TypeScript can't know.

### Task 2 — The `new Array` trap, with `any`

1. Create `const a = new Array(3);` and `const b = [3];`. Hover over both and write their types. Log the 2 lines of the JS part:

```
new Array(3): length 3, first undefined
[3]: length 1, first 3
```

2. Add `console.log(a[0].toUpperCase());` on purpose. Run `tsc`: what does it say? Reload: what does the browser say? Write both, and why `tsc` let it through. Delete the line.
3. Give `a` a real type with the generic syntax: `new Array<string>(3)`. Hover again. Now add `console.log(a[0] * 2);`: write the error, then delete it.

### Task 3 — Change a `const` array, or lock it

1. Replace `Desert Rose` with `Sahara Sun` by its index, and log the playlist joined with `' · '`:

```
Atlas · Sahara Sun · Casablanca Nights · Blue City · Ocean Drive
```

2. Add `playlist = ['Silence'];` on purpose: write the error, delete it.
3. The album's official track list must **never** change: create `const albumTracks = ['Atlas', 'Desert Rose', 'Casablanca Nights'] as const;`. Hover over it and write its type. Try `albumTracks[1] = 'Sahara Sun';` and `albumTracks.push('Silence');`: write both errors, then delete the 2 lines.
4. Answer in a comment: `playlist` is a `const` too. Why can you change its songs, but not the album's tracks?

### Task 4 — A tuple for "now playing"

1. Create `nowPlaying` like the JS part (the first title, `'Imane'`, the first duration, `true`, `['road', 'summer', 'chill']`), with **no** type. Hover over it and write its type.
2. Add `console.log(nowPlaying[4].length);`. Run `tsc` and write the error. Why doesn't TypeScript know that index `4` is the tags array?
3. Give `nowPlaying` a **tuple** type: a string, a string, a number, a boolean, an array of strings. The `nowPlaying[4].length` line compiles now.
4. Break it **one change at a time**. Run `tsc`, write the error, then undo:
   - log `nowPlaying[5]`
   - swap `true` and the duration in the value
5. Log the 2 lines of the JS part, every value from `nowPlaying` by index:

```
Now playing: Atlas by Imane (liked: true)
Tags: 3 · the second one is summer
```

### Task 5 — Function calls as array values

1. Write `formatDuration(seconds: number): string`: `215` → `'3:35'`, `187` → `'3:07'` (always 2 digits for the seconds).
2. Create `shortList` **directly** from 3 calls (the first, the second and the last duration, with `length`). Hover over it: what type is it, and why? Log it joined:

```
3:35 · 3:07 · 4:22
```

3. Add the 5 durations by index and format the sum:

```
Playlist: 18:26
```

### Task 6 — The card on the page

Select the 4 elements with `querySelector<…>` and `!` (the title is an `<h1>`, the others are `<p>`). From `nowPlaying` and `formatDuration`, fill the card: `Atlas`, `Imane`, `3:35`, `#road #summer #chill` (the tags by index).

## Rules

- `playlist` uses `[ ]`, `durations` uses `new Array(…)`. No type annotations on them: TypeScript infers both.
- `nowPlaying` has a tuple type. No `any`.
- Never type an index you can get from `length`.
- No loops, no array methods except `push` (in Task 1, on purpose) and `join`.
- Never type a title or a duration outside the 2 arrays.

## Expected result

`tsc` prints nothing. **Console:**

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

- [ ] Task 1: the 2 inferred types, the `push` error, the 5 lines, and the `playlist[9]` answer
- [ ] Task 2: `any[]` found, the crash `tsc` didn't see, and `new Array<string>(3)` with its error
- [ ] Task 3: the song changed, the reassign error, the locked track list with its 2 errors, and the answer
- [ ] Task 4: the inferred union array, the `length` error, the tuple type with its 2 errors, and the 2 lines
- [ ] Task 5: `formatDuration`, `shortList` and its type, and the total
- [ ] Task 6: the card on the page
- [ ] Rules: no `any`, no typed last index, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add a 6th song **by index**: `playlist[playlist.length] = 'Night Train';`. TypeScript accepts it. Now try `nowPlaying[nowPlaying.length] = 'extra';` on the tuple: what does `tsc` say? Why is a tuple stricter than an array here?

## Hints

<details><summary>Task 1</summary>

The type of an array is the type of its values + `[]` ([TS_S02 §6](../../../../../ts/md/TS_S02.md#arrays-inferred)). The type says **what** is in the array, not **how many**: for TypeScript, `playlist[9]` is "a string from this array".

</details>

<details><summary>Task 2</summary>

With one number, `new Array(3)` makes an empty array of length 3, and TypeScript can't guess what you'll put in it, so it uses `any[]`. With `any`, everything compiles: you're back to plain JavaScript ([TS_S02 §5](../../../../../ts/md/TS_S02.md#the-any-type)). `Array<string>` is the generic way to write `string[]` ([TS_S02 §6](../../../../../ts/md/TS_S02.md#alternative-syntax-array-a-first-look-at-generic-types)).

</details>

<details><summary>Task 3</summary>

`const` only stops you from giving the **variable** a new array. `as const` makes the **array** readonly ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const), both notes). Like all types, it's only checked by TypeScript.

</details>

<details><summary>Task 4</summary>

Inferred from mixed values, the array type is a union: **every** element may be **any** of the 5 types. A tuple has a fixed length and one type per position ([TS_S02 §6](../../../../../ts/md/TS_S02.md#tuples)): `let possibleResults: [number, number];`.

</details>

<details><summary>Task 5</summary>

`String(seconds % 60).padStart(2, '0')` gives `'07'` for `7` ([JS S09 §22](../../../../md/JS_S09.md#22-strings--part-3)). Every element of `shortList` comes from a function that returns a `string`.

</details>

<details><summary>Task 6</summary>

`document.querySelector<HTMLHeadingElement>('.np-title')!` ([TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project)). The tags are `nowPlaying[4][0]`, `[1]` and `[2]`.

</details>
