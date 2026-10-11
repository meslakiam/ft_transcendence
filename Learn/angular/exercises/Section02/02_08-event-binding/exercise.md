# 02.08 — Event Binding & State: My Travel Gallery

> **Main topic:** event binding `(event)="method()"` and changing state — [NG_S02_2.md §7](../../../md/NG_S02_2.md#7-event-binding) · [§8](../../../md/NG_S02_2.md#8-managing-state--changing-data)
> **Also uses:** getters (S02.2 §6), string interpolation (S02.2 §3), change detection (S02.2 §9)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The gallery shows the first photo, but none of its buttons work. You make **Next** and **Previous** walk through the photos (and go round at the ends), count likes with a button **and** a double-click on the photo, and reset everything. You never touch the DOM yourself: you only change properties, and Angular updates the page. You train the core loop of every Angular app: event → method → property → screen.

## Revise first (10 min)

- [§7 Event Binding](../../../md/NG_S02_2.md#7-event-binding): `(click)="onSelectUser()"`, why the `()` after the method name, the `on…` naming.
- [§8 Managing State](../../../md/NG_S02_2.md#8-managing-state--changing-data): just change the property.
- [§9 Change Detection](../../../md/NG_S02_2.md#9-behind-the-scenes-change-detection-with-zonejs): why the page updates.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/photos-data.ts`: four photos (`title` + `file`). Don't change this file.
- `src/app/gallery/gallery.ts`: the `Gallery` class with `photos`, `currentIndex = 0`, and two finished getters: `currentPhoto` (the photo at `currentIndex`) and `imagePath`.
- `src/app/gallery/gallery.html`: the photo, its caption with a `POSITION` placeholder, the buttons (`◀ Previous`, `♥ LIKES`, `Next ▶`) and a **Reset** link.
- `public/assets/photos/`: the four pictures.

Open the browser's **Console** too: Task 1 logs there.

## Tasks

### Task 1 — Listen to a click

Write a method `onNext()` that only logs `Next clicked`. Bind it to the **Next ▶** button's `click` event. Click three times: the console shows the message three times (or once with a counter `3` next to it).

### Task 2 — Next photo, and the position

1. Write a getter `position` that returns `Photo 1 of 4` (the number is `currentIndex + 1`; the `4` comes from the array's length). Show it in place of `POSITION`.
2. Make `onNext()` show the next photo: add 1 to `currentIndex`. On the **last** photo, Next goes back to the **first** one. Keep the `console.log`.

Click Next five times: `Desert road` (2 of 4), `Night city` (3 of 4), `Forest path` (4 of 4), `Mountain lake` (1 of 4), `Desert road` (2 of 4).

### Task 3 — Previous photo

Write `onPrevious()` and bind it to **◀ Previous**. On the **first** photo, Previous goes to the **last** one (`Forest path`, 4 of 4).

### Task 4 — Likes

1. Add a property `likes`, starting at `0`. Show it in place of `LIKES`: `♥ 0`.
2. Write `onLike()`: it adds 1. Bind it to the **♥** button.
3. A double-click on the photo also likes it: bind the same method to the `<img>`'s `dblclick` event.

### Task 5 — Reset

Write `onReset()` and bind it to **Reset**: back to the first photo, and `0` likes.

## Rules

- Change the page only by changing properties in methods: no `document.querySelector`, no `.textContent`, no `.src`.
- Every event handler method starts with `on`.
- `4` is never typed in the code: use the array's `length`.
- Don't change `photos-data.ts`, the two given getters, or the CSS.

## Expected result

| You do | The page shows |
|---|---|
| (start) | `Mountain lake` · `Photo 1 of 4` · `♥ 0` |
| Next, Next | `Night city` · `Photo 3 of 4` |
| Next, Next | `Mountain lake` · `Photo 1 of 4` (it went round) |
| Previous | `Forest path` · `Photo 4 of 4` (it went round the other way) |
| ♥, ♥ | `♥ 2` |
| double-click the photo | `♥ 3` |
| Reset | `Mountain lake` · `Photo 1 of 4` · `♥ 0` |

The console shows `Next clicked` once for every click on **Next ▶** (four times in this table).

## Done when

- [ ] Task 1: `Next clicked` shows in the console on every click
- [ ] Task 2: `position` works, and Next goes round after the last photo
- [ ] Task 3: Previous goes round before the first photo
- [ ] Task 4: the ♥ button and the double-click both add a like
- [ ] Task 5: Reset brings back photo 1 and `♥ 0`
- [ ] Rules: no DOM code, `on…` names, no hard-coded `4`

## Bonus (optional)

Give every photo its **own** likes: when you go to the next photo, its count starts at `0`, and when you come back, the old count is still there. Hint: an array of numbers, one per photo, with the same indexes as `photos`. Reset sets them all back to `0`.

## Hints

<details><summary>Task 1</summary>

In the template: `(click)="onNext()"`. The parentheses after `onNext` don't call it right away: Angular calls it on every click ([§7](../../../md/NG_S02_2.md#7-event-binding)).

</details>

<details><summary>Task 2</summary>

The last index is `this.photos.length - 1`. An `if` / `else` in `onNext()` is enough: either back to `0`, or `+ 1`.

</details>

<details><summary>Task 3</summary>

It's the mirror of Task 2: check for index `0` first.

</details>

<details><summary>Task 4</summary>

The event's name goes between the parentheses: `click` for a click, `dblclick` for a double-click. Put the cursor between empty `()` and press **Ctrl+Space** to see the list of events.

</details>
