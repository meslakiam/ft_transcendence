# 02.21 — Ternary Operator: Streaming app movie list

> **Main topic:** `condition ? a : b` as a value, inside template literals, and when **not** to use it — [JS_S02.md §21](../../../md/JS_S02.md#21-ternary-operator)
> **Also uses:** arrow functions and objects (S03 §4, §11), `forEach` / `filter` (S11 §3, §10), `insertAdjacentHTML` (S13 §2)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A streaming app shows a list of movies for a 14-year-old viewer: HD or SD, the age rating, a ❤️ for favorites, and a **Play** or **Locked** button. Every one of these is a choice between two values, so every one is a ternary. You refactor `if / else` blocks into ternaries, use them inside template literals, handle "1 favorite" vs "2 favorites", and render the cards on the page.

## Revise first (10 min)

- [S02 §21 Ternary Operator](../../../md/JS_S02.md#21-ternary-operator): as a statement vs as a value, and inside a template literal.
- [S02 §20 Statements vs Expressions](../../../md/JS_S02.md#20-statements-vs-expressions): why the ternary works in `${}`.
- [S13 §2](../../../md/JS_S13.md#2-selecting-creating--deleting-elements): `insertAdjacentHTML`.

## Starting point

- `script.js`: `viewerAge` (`14`), the `movies` array (4 objects), and one `// TODO Task N` marker per task. Under Task 1 there are **4 blocks written with `if / else`** to refactor.
- `index.html`: an empty `.movies` container and a `.fav-count` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. It styles the card markup shown in Task 5, with the classes `.movie--fav` and `.movie--locked`.

## Tasks

### Task 1 — Refactor to ternaries

The 4 blocks under `// TODO Task 1` work on the first movie. Replace each block with **one line**:
- blocks 1–3: `let x; if … else …` → one `const x = … ? … : …;`
- block 4 uses a ternary **as a statement** (two `console.log` inside). Rewrite it as **one** `console.log` with the ternary inside, as a value.

The output doesn't change:

```
HD 13+ Play ▶
Teen account
```

### Task 2 — One line per movie

Write `movieLine(movie)`. It **returns** one string, built with **one** template literal, with the ternaries directly inside `${}`:

- `❤️` if favorite, else `🤍`
- `HD` or `SD`
- `All ages` when `minAge` is `0`, else `<minAge>+`
- `Play ▶` when `viewerAge` is at least `minAge`, else `Locked 🔒`

Log it for every movie:

```
❤️ Inception (2010) · HD · 13+ · ★ 8.8 · Play ▶
🤍 Coco (2017) · HD · All ages · ★ 8.4 · Play ▶
🤍 Joker (2019) · SD · 16+ · ★ 8.4 · Locked 🔒
❤️ Up (2009) · SD · All ages · ★ 8.3 · Play ▶
```

### Task 3 — 1 favorite, 2 favorites

Write `favText(count)`: it returns `You have <count> favorite` with an `s` at the end, except when `count` is `1`. Use **one** ternary for the `s` only (don't write the whole sentence twice).

```
You have 0 favorites
You have 1 favorite
You have 2 favorites
```

Then count the favorites of `movies` (with `filter`), and log `favText` of that count: `You have 2 favorites`.

### Task 4 — When not to use a ternary

The app wants a rating label: `Top` for 8.5 or more, `Great` for 8 or more, else `Good`. That's **3** cases.

1. Write it once as a **nested** ternary in a `const`, and log it for Inception (`Top`).
2. Write it again as a function `ratingLabel(rating)` with `if / else if / else`, and log it for the 4 movies: `Top`, `Great`, `Great`, `Great`.
3. Answer in a comment: which one would you keep in a real project, and why? Then delete the nested ternary.

### Task 5 — The cards on the page

For each movie, add this markup at the end of `.movies` with `insertAdjacentHTML('beforeend', …)`:

```html
<article class="movie movie--fav">
  <h3 class="movie__title">❤️ Inception</h3>
  <p class="movie__info">2010 · HD · 13+ · ★ 8.8</p>
  <button class="movie__btn">Play ▶</button>
</article>
```

- the class `movie--fav` is there only for favorites
- the class `movie--locked` is there only when the viewer is too young
- the heart, the quality, the age label and the button text use the same ternaries as Task 2

Then show `favText(…)` in `.fav-count`.

## Rules

- No `if / else` anywhere in the final file, **except** in `ratingLabel` (Task 4).
- One ternary = one choice between **two** values. No nested ternary in the final file.
- Ternaries are used as **values** (in a `const`, a `return`, or `${}`), never as statements.
- `favText` writes the sentence once.

## Expected result

**Console:**

```
HD 13+ Play ▶
Teen account
❤️ Inception (2010) · HD · 13+ · ★ 8.8 · Play ▶
🤍 Coco (2017) · HD · All ages · ★ 8.4 · Play ▶
🤍 Joker (2019) · SD · 16+ · ★ 8.4 · Locked 🔒
❤️ Up (2009) · SD · All ages · ★ 8.3 · Play ▶
You have 0 favorites
You have 1 favorite
You have 2 favorites
You have 2 favorites
Top
Great
Great
Great
```

(The nested ternary line from Task 4 step 1 is deleted at the end.)

**Page:** `You have 2 favorites` at the top, then 4 cards. Inception and Up have the favorite style. Joker is locked (grey, `Locked 🔒` button). The others have a `Play ▶` button.

## Done when

- [ ] Task 1: 4 blocks refactored, same output
- [ ] Task 2: `movieLine` with 4 ternaries in one template literal
- [ ] Task 3: `favText` with one ternary for the `s`, and the real count
- [ ] Task 4: nested ternary vs `if / else if`, and your opinion in a comment
- [ ] Task 5: 4 cards with the right classes, and the favorite count
- [ ] Rules: no `if / else` outside `ratingLabel`, no nested ternary

## Bonus (optional)

Click a card's ❤️ to toggle `isFavorite` on its movie object, then render the whole list again (clear `.movies` first) and update the count. The heart, the class and the count all come from the data, so your ternaries do all the work.

## Hints

<details><summary>Task 1</summary>

`let x; if (c) { x = a; } else { x = b; }` is `const x = c ? a : b;`. Block 4 is the first example of [§21](../../../md/JS_S02.md#21-ternary-operator): move the `console.log` outside the ternary.

</details>

<details><summary>Task 2</summary>

You can put a template literal **inside** a ternary inside a template literal: `` `${m.minAge === 0 ? 'All ages' : `${m.minAge}+`}` ``. The ternary needs `( )` nowhere here, because `${}` already groups it.

</details>

<details><summary>Task 3</summary>

The ternary gives only the ending: `'s'` or `''` (an empty string).

</details>

<details><summary>Task 5</summary>

`class="movie ${movie.isFavorite ? 'movie--fav' : ''}"`: the empty string adds nothing. Extra spaces in a `class` attribute don't matter.

</details>
