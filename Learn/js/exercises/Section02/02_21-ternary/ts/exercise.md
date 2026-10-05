# 02.21 TS — Literal Types from Ternaries: Streaming app movie list, typed

> **TS part of:** [02.21 — Ternary Operator](../exercise.md) (the same movies and viewer)
> **Main topic:** a ternary between 2 literals has a **literal union** type, and label functions with literal return types — [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types), [TS_S10.md §2](../../../../../ts/md/TS_S10.md#const-vs-let), [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types)
> **Also uses:** interfaces (TS_S06 §11), return types (TS_S02 §10), arrow functions (TS_S05 §3), `filter` (JS S11 §10), `insertAdjacentHTML` (JS S13 §2)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

Every label of the movie list is a choice between a few fixed texts: `HD` or `SD`, `Play ▶` or `Locked 🔒`, `Top`, `Great` or `Good`. TypeScript can type each choice exactly: a ternary between 2 literals is inferred as a **union of those 2 literals**, and a label function can promise to return only its allowed texts. Then a typo like `'Locked'` (no emoji) or `'Grate'` is a compile error, not a wrong button on the page. You train literal types as return types, and render the cards.

## Revise first (10 min)

- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [TS_S10 §2 `const` vs `let`](../../../../../ts/md/TS_S10.md#const-vs-let): when a value is inferred as a literal type.
- [TS_S10 §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types): `` `${number}+` `` as a type.
- [JS S02 §21 Ternary Operator](../../../../md/JS_S02.md#21-ternary-operator).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `viewerAge` (`14`), the 4 movies of the JS part (no types yet), and one `// TODO Task N` marker per task.
- `index.html`: the movie page of the JS part (`../style.css`): an empty `.movies` container and a `.fav-count` paragraph. It loads `dist/app.js`.
- `../style.css` styles the card markup of Task 4, with `.movie--fav` and `.movie--locked`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_21-ternary/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — What type does a ternary have?

1. Create the interface `Movie`, and give `movies` the type "array of `Movie`".
2. Write `const quality = movies[0].isHD ? 'HD' : 'SD';` and `let quality2 = movies[0].isHD ? 'HD' : 'SD';`. Hover over both and write their types.
3. Answer in a comment: why are they different? Then delete both lines.

### Task 2 — Label functions with literal return types

1. Write 4 arrow functions, each with **one ternary** and a literal return type:

| Function | Returns | Return type |
|---|---|---|
| `heart(m: Movie)` | `'❤️'` if favorite, else `'🤍'` | only these 2 |
| `qualityLabel(m: Movie)` | `'HD'` or `'SD'` | only these 2 |
| `ageLabel(m: Movie)` | `'All ages'` when `minAge` is `0`, else `'13+'`, `'16+'`… | `'All ages'`, or a number followed by `+` |
| `action(m: Movie, age: number)` | `'Play ▶'` when `age` is at least `minAge`, else `'Locked 🔒'` | only these 2 |

2. In `action`, return `'Locked'` (no emoji) on purpose. Write the error, then undo.
3. Write `movieLine(m: Movie): string` with **one** template literal that uses the 4 functions, and log it for every movie:

```
❤️ Inception (2010) · HD · 13+ · ★ 8.8 · Play ▶
🤍 Coco (2017) · HD · All ages · ★ 8.4 · Play ▶
🤍 Joker (2019) · SD · 16+ · ★ 8.4 · Locked 🔒
❤️ Up (2009) · SD · All ages · ★ 8.3 · Play ▶
```

### Task 3 — 3 choices: when not to use a ternary

1. Write `ratingLabel(rating: number)` with the return type "only `'Top'`, `'Great'` or `'Good'`", and `if / else if / else`: `Top` for 8.5 or more, `Great` for 8 or more, else `Good`. Log it for the 4 movies: `Top`, `Great`, `Great`, `Great`.
2. Break it twice, one at a time. Write each error, then undo:
   - return `'Grate'` instead of `'Great'`
   - delete the final `else` (and its `return`)
3. Write `favText(count: number): string`: `You have <count> favorite`, with an `s` at the end except when `count` is `1`. **One** ternary, for the `s` only. Log it for `0`, `1` and `2`:

```
You have 0 favorites
You have 1 favorite
You have 2 favorites
```

### Task 4 — The cards on the page

For each movie, add this markup at the end of `.movies` with `insertAdjacentHTML('beforeend', …)`:

```html
<article class="movie movie--fav">
  <h3 class="movie__title">❤️ Inception</h3>
  <p class="movie__info">2010 · HD · 13+ · ★ 8.8</p>
  <button class="movie__btn">Play ▶</button>
</article>
```

- `movie--fav` only for favorites, `movie--locked` only when `action` gives `'Locked 🔒'` for the viewer
- the heart, the quality, the age label and the button text come from the Task 2 functions

Then show `favText` of the number of favorites (counted with `filter`) in `.fav-count`.

## Rules

- No `any`.
- The 4 functions of Task 2 have a literal return type and **one** ternary each. No `if / else` outside `ratingLabel`.
- No nested ternary.
- Ternaries are used as **values**, never as statements.
- The label texts are written only in their functions: the cards reuse them.

## Expected result

`tsc` prints nothing. **Console:**

```
❤️ Inception (2010) · HD · 13+ · ★ 8.8 · Play ▶
🤍 Coco (2017) · HD · All ages · ★ 8.4 · Play ▶
🤍 Joker (2019) · SD · 16+ · ★ 8.4 · Locked 🔒
❤️ Up (2009) · SD · All ages · ★ 8.3 · Play ▶
Top
Great
Great
Great
You have 0 favorites
You have 1 favorite
You have 2 favorites
```

**Page:** `You have 2 favorites` at the top, then 4 cards. Inception and Up have the favorite style, Joker is locked (grey, `Locked 🔒`), the others show `Play ▶`.

## Done when

- [ ] Task 1: `Movie`, the 2 hover types, and the answer
- [ ] Task 2: 4 functions with literal return types, the `'Locked'` error, and the 4 lines
- [ ] Task 3: `ratingLabel` and its 2 errors, `favText` with one ternary, and the 7 lines
- [ ] Task 4: 4 cards with the right classes, and the favorite count
- [ ] Rules: one ternary per label function, no nested ternary, labels written once

## Bonus (optional)

TypeScript has a ternary for **types** too: the conditional type ([TS_S10 §12](../../../../../ts/md/TS_S10.md#12-introducing-conditional-types)). Write `type Plural<N extends number> = N extends 1 ? 'favorite' : 'favorites';`, then `` type FavText<N extends number> = `You have ${N} ${Plural<N>}`; ``. Check it with 3 constants: `const a: FavText<1> = 'You have 1 favorite';` and `const b: FavText<2> = 'You have 2 favorites';` compile; `const c: FavText<2> = 'You have 2 favorite';` doesn't. Write the error.

## Hints

<details><summary>Task 1</summary>

A `const` can never change, so TypeScript keeps the exact values the ternary can give. A `let` can get any other string later, so TypeScript widens it to `string` ([TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let)).

</details>

<details><summary>Task 2</summary>

A literal return type: `(m: Movie): 'HD' | 'SD' => …` ([TS_S05 §3](../../../../../ts/md/TS_S05.md#3-arrow-functions)). For `ageLabel`, the second part of the union is the template literal type `` `${number}+` `` ([TS_S10 §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types)): `` `${m.minAge}+` `` fits it.

</details>

<details><summary>Task 3</summary>

With `'Grate'`, TypeScript even suggests the right word. Without the last `else`, a rating under 8 reaches the end of the function with nothing to return. The ternary of `favText` gives `'s'` or `''`.

</details>

<details><summary>Task 4</summary>

`` class="movie ${m.isFavorite ? 'movie--fav' : ''}" ``: an empty string adds nothing. Compare the result of `action(m, viewerAge)` with `'Locked 🔒'`: TypeScript checks that string too.

</details>
