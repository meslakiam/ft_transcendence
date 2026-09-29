# 07.09 — Keyboard Events: Beat pad

> **Main topic:** `keydown` and `keyup` on `document`, the event object `e`, and `e.key` — [JS_S07.md §9](../../../md/JS_S07.md#9-keyboard-events)
> **Also uses:** `classList` (S07 §8), bracket notation (S03 §12), `push` / `shift` (S03 §9), `e.target` (S13 §6)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A beat machine you play with the keyboard: 6 keys light up 6 pads, a screen shows the last sound, the number of hits and the pattern you played. You learn what `e.key` really gives (upper case, Space, arrows…), why `keydown` and `keyup` work as a pair, what happens when you **hold** a key, and why global keyboard shortcuts must ignore the text inputs.

## Revise first (10 min)

- [S07 §9 Keyboard Events](../../../md/JS_S07.md#9-keyboard-events): "global → listen on `document`", the table of the 3 events, and the event object.
- [S03 §12](../../../md/JS_S03.md#12-dot-vs-bracket-notation): `obj[key]` when the key is in a variable.
- [S13 §6](../../../md/JS_S13.md#6-event-propagation-bubbling--capturing): `e.target`.

## Starting point

- `index.html`: an input `#song-name`, a `.key-info` line, 6 `.pad` elements with the ids `pad-a`, `pad-s`, `pad-d`, `pad-f`, `pad-j`, `pad-k`, and the screen: `.last-sound`, `.hits`, `.sequence`. It loads `script.js` with `defer`.
- `script.js`: `'use strict';`, the `sounds` object (key → sound name), `MAX_PATTERN` (8), a table to fill (Task 1), and one `// TODO Task N` marker per task.
- `style.css`: finished. The class `.playing` lights a pad up.

## Tasks

### Task 1 — What does `e.key` give?

Listen to `keydown` on `document`. In the handler, log the event object `e` once and look at it in the console. Then show the key in `.key-info`, **inside quotes**, so you can see spaces:

`e.key: "a"`

Press each key of the table in `script.js` and write what `e.key` gives. Watch for 2 surprises: **Shift + A**, and **Space**.

### Task 2 — Light up the pads

In the `keydown` handler:
1. make the key lower case, so `A` and `a` play the same pad
2. if that key has no sound in `sounds`, stop (guard clause)
3. add `.playing` to the pad `#pad-<key>` (build the selector with a template literal)
4. show the sound name in `.last-sound` (read it from `sounds` with brackets)

Add a **`keyup`** listener that removes `.playing` from the same pad.

Press and release **A**: the Kick pad lights up while the key is down. Press **X**: nothing happens.

### Task 3 — Count the hits, and the held key

1. Every hit adds 1 to a `hits` variable, shown in `.hits`.
2. Now **hold** the **S** key for 2 seconds: the hits keep climbing! When a key is held down, `keydown` fires again and again. The event object has `e.repeat`: `true` for those repeated events. Count a hit only when `e.repeat` is `false`, but keep the pad lit.
3. Try `keypress` instead of `keydown` for a moment, and press **Escape**: nothing fires. Write in a comment which keys `keypress` misses, and why the lesson calls it deprecated. Go back to `keydown`.

### Task 4 — The pattern

Keep an array `pattern` of the last hits, in upper case. Show it in `.sequence`, separated by spaces: `A S D`.
- when the pattern is longer than `MAX_PATTERN`, remove the **oldest** hit
- **Escape** clears everything: the pattern, the hits (back to `0`) and `.last-sound` (back to `—`)
- **Enter** logs the pattern in the console: `Pattern: D F J K A S D F`

### Task 5 — Don't play while typing

Click in the **Name your beat** input and type `asdf`: the pads play, and the pattern changes! Keyboard events on `document` get **every** key, even the ones typed in an input.

Fix it: at the top of the `keydown` handler, after updating `.key-info`, stop if the event comes from the input (`e.target`). Every tag name is in upper case (`'INPUT'`). Do the same in the `keyup` handler.

## Rules

- Both listeners are on `document`.
- Only `classList` for the pads, no `.style`.
- The sound names come from `sounds` with brackets: no `if (key === 'a')` chain and no `switch`.
- Guard clauses (early `return`), not deep nested `if`s.

## Expected result

**Page**, keys in this order:

| Keys | `.key-info` | Last | Hits | Pattern |
|---|---|---|---|---|
| **A** down (the Kick pad lights up), then up (it goes dark) | `e.key: "a"` | `Kick` | 1 | `A` |
| **Shift + S** | `e.key: "S"` | `Snare` | 2 | `A S` |
| hold **S** for 2 s | `e.key: "S"` | `Snare` | still 2 | `A S` |
| **X** | `e.key: "x"` | `Snare` | 2 | `A S` |
| **Space** | `e.key: " "` | `Snare` | 2 | `A S` |
| **D F J K A S D F** | `e.key: "f"` | `Clap` | 10 | `D F J K A S D F` |
| **Enter** | `e.key: "Enter"` | `Clap` | 10 | same; console: `Pattern: D F J K A S D F` |
| type `a` in the input | `e.key: "a"` | `Clap` | 10 | same, no pad lights up |
| click outside the input, **Escape** | `e.key: "Escape"` | `—` | 0 | *(empty)* |

## Done when

- [ ] Task 1: the `e.key` table filled, `.key-info` with quotes
- [ ] Task 2: pads light on `keydown` and go dark on `keyup`, unknown keys ignored
- [ ] Task 3: hits counted once per press, and the `keypress` comment
- [ ] Task 4: the pattern with a max length, Escape and Enter
- [ ] Task 5: typing in the input plays nothing
- [ ] Rules: listeners on `document`, sounds read with brackets

## Bonus (optional)

Replay the pattern: when you press **P**, light up each pad of `pattern` one after the other, 300 ms apart, with `setTimeout` (S12 §11). Hint: pad number `i` starts at `i * 300` ms and stops 150 ms later.

## Hints

<details><summary>Task 1</summary>

With Shift, `e.key` is the **character** you typed, so it's `'A'`. Space is a real space character: `' '`, which is invisible without quotes.

</details>

<details><summary>Task 2</summary>

`const key = e.key.toLowerCase();` then `if (!sounds[key]) return;`. `sounds['x']` is `undefined`, which is falsy. The pad: `document.querySelector(`#pad-${key}`)`.

</details>

<details><summary>Task 3</summary>

Add the class **before** the `e.repeat` check, and count **after** it: `if (e.repeat) return;`.
`keypress` only fires for keys that type a character.

</details>

<details><summary>Task 4</summary>

`pattern.push(…)`, then `if (pattern.length > MAX_PATTERN) pattern.shift();`. `pattern.join(' ')` for the screen. To empty a `const` array: `pattern.length = 0;`.

</details>

<details><summary>Task 5</summary>

`e.target` is the element where the key was pressed. When you type in the input, it's the input; else it's `<body>`. `if (e.target.tagName === 'INPUT') return;`

</details>
