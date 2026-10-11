# 02.14 — Lists with `@for`: Road Trip Playlist

> **Main topic:** outputting lists with `@for` and `track` — [NG_S02_4.md §1](../../../md/NG_S02_4.md#1-outputting-lists-with-for)
> **Also uses:** object inputs (S02.3 §10), event binding (S02.2 §7), property binding `[disabled]` (S02.2 §4), getters (S02.2 §6), `push` / `shift` (JS S03)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The playlist has five songs in an array, and a queue of three more. You show every song with one `@for` block instead of copying markup, use a `SongItem` component inside the loop, and add songs from the queue with a button. The list on the page grows by itself, because the template describes **all** the items, however many there are.

## Revise first (10 min)

- [§1 Outputting Lists with `@for`](../../../md/NG_S02_4.md#1-outputting-lists-with-for): the parts of `@for (user of users; track user.id) { … }`.
- [`track` is mandatory](../../../md/NG_S02_4.md#track-is-mandatory): the error, and why Angular needs a unique value.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/playlist-data.ts`: the `Song` interface, `PLAYLIST` (5 songs) and `UP_NEXT` (3 songs). Every song has a unique `id`. Don't change this file.
- `src/app/app.ts`: `App` has `songs = PLAYLIST` and `upNext = UP_NEXT`.
- `src/app/app.html`: an empty `<ol>` for the songs, a `SONG-COUNT` placeholder, and an "Up next" box with an empty `<ul>` and a button.
- `src/app/song-item/`: a finished `SongItem` component, with a required `song` input. Nothing uses it yet.

## Tasks

### Task 1 — A first loop

Inside `<ol class="songs">`, write a `@for` block that outputs one `<li>` per song of `songs`, with the title, ` — ` and the artist: `Open Road — The Wanderers`. Use each song's `id` for `track`.

The page shows five plain lines.

### Task 2 — Why `track`?

Remove the `track` part (and the `;` before it) and save. Write the error **code** and **message** in `answers.md`. Then write, in one or two sentences, what Angular does with the `track` value. Put `track` back.

### Task 3 — A component inside the loop

Replace the text inside each `<li>` with `<app-song-item>`, and give it the current song through its `song` input. Register `SongItem` in `App`.

Every song now shows as a card with its icon, title, artist and duration.

### Task 4 — The number of songs

Write a getter `songCount` that returns `5 songs` (the real number of items in `songs`). Show it in place of `SONG-COUNT`.

### Task 5 — The queue

1. In the "Up next" box, output one `<li>` per song of `upNext`, with only its title. Use another `@for` (you can use the same variable name `song`: each block has its own).
2. Write `onAddSong()` and bind it to the **+ Add the next song** button: it takes the **first** song out of `upNext` and adds it at the **end** of `songs`.
3. Bind the button's `disabled` property, so you can't click it when `upNext` is empty.

Click the button three times: the playlist grows to 8 songs, the queue empties, and the button turns grey.

## Rules

- No song is written by hand in the template: every song comes from a `@for`.
- No index like `songs[0]` in the template.
- Every `@for` has a `track` with the song's `id`.
- `8`, `5` or `3` are never typed in the code: use `length`.

## Expected result

| You do | The page shows |
|---|---|
| (start) | `5 songs` · Open Road, Desert Lights, Coastline, Midnight Diner, Last Exit · queue: Sunrise Again, Highway Hum, Home at Last |
| add 1 | `6 songs` · Sunrise Again is the last card · queue: Highway Hum, Home at Last |
| add 2 more | `8 songs` · Home at Last is the last card · the queue is empty · the button is grey and disabled |

Each card looks like: `♪  Open Road / The Wanderers  3:42`.

## Done when

- [ ] Task 1: one `@for` outputs the five songs
- [ ] Task 2: the `track` error is written down, with what `track` is for
- [ ] Task 3: each `<li>` holds an `<app-song-item>`
- [ ] Task 4: the count follows the list
- [ ] Task 5: the queue empties into the playlist, and the button disables itself
- [ ] Rules: no hand-written songs, no indexes, `track` everywhere

## Bonus (optional)

Show the playlist's total duration under the count, like `Total: 19:13` for the five starting songs. Write it as a getter: split each `duration` at `:`, turn everything into seconds with `reduce`, then back into minutes and seconds (`padStart` keeps two digits for the seconds). Click **Add** and check that the total grows.

## Hints

<details><summary>Task 1</summary>

`@for (song of songs; track song.id) { … }`. `song` is your choice; `songs` must be the property of the class. Inside the block, `{{ song.title }}` works like any interpolation.

</details>

<details><summary>Task 2</summary>

Read [`track` is mandatory](../../../md/NG_S02_4.md#track-is-mandatory): think about what happens when the list changes.

</details>

<details><summary>Task 3</summary>

`[song]="song"`: the name between `[ ]` is the input's name, the value between the quotes is the loop's variable.

</details>

<details><summary>Task 5</summary>

`shift()` removes the first item of an array and returns it (or `undefined` when the array is empty). `push(x)` adds `x` at the end. Check the returned song with an `if` before you push it.

</details>
