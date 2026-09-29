# 02.14 — Truthy & Falsy Values: Game profile card

> **Main topic:** the 5 falsy values, `Boolean()`, implicit conversion in `if`, and the `0` bug — [JS_S02.md §14](../../../md/JS_S02.md#14-truthy--falsy-values)
> **Also uses:** functions and objects (S03 §2, §11), DOM: `textContent`, click events, `classList` (S07 §2, §3, §8), `Number.isNaN` (S12 §1)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A game shows a profile card for each player. Some fields can be empty: no clan, no bio, never played. You use truthy/falsy checks where they are right (empty text), and you find the bugs they cause where they are wrong (`0` coins, `0%` win rate). You train knowing **when** a truthy check is safe.

## Revise first (10 min)

- [S02 §14 Truthy & Falsy Values](../../../md/JS_S02.md#14-truthy--falsy-values): the 5 falsy values, and the `height = 0` bug.
- [S02 §5 Data Types](../../../md/JS_S02.md#5-data-types): `undefined` vs `null`.
- [S12 §1](../../../md/JS_S12.md#1-converting--checking-numbers): `Number.isNaN`.

## Starting point

- `script.js`: 3 player objects, and one `// TODO Task N` marker per task.
- `index.html`: the profile card with 7 fields: `#name`, `#clan`, `#level`, `#coins`, `#bio`, `#last-match`, `#win-rate`, and 3 buttons: `.btn-p1`, `.btn-p2`, `.btn-p3`. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.empty` shows a field in grey italics.

The 3 players:

| Field | `nightOwl` | `zed` | `luna` |
|---|---|---|---|
| `name` | `'NightOwl'` | `'Zed'` | `'Luna'` |
| `clan` | `''` | `'Atlas Wolves'` | `'Night Riders'` |
| `level` | `0` | `12` | `45` |
| `coins` | `150` | `0` | `9800` |
| `bio` | `undefined` | `'Sniper main 🎯'` | `'GG only'` |
| `lastMatch` | `null` | `'2026-09-27'` | `'2026-09-28'` |
| `winRate` | `NaN` (no match yet) | `0` (lost them all) | `0.64` |

## Tasks

### Task 1 — Predict `Boolean()`

The 11 values are: `0`, `'0'`, `''`, `' '`, `'false'`, `null`, `undefined`, `NaN`, `-1`, `[]`, `{}`.

Write your prediction for each one in the comment in `script.js`. **Then** log them, one line each, in this format (the value as you typed it, an arrow, then `Boolean(value)`):

```
0 → false
```

Check your predictions against the console, not against the expected result below.

### Task 2 — Text fields: truthy checks are right here

Write `renderProfile(player)`. For now it fills 4 fields:

| Field | When the value is truthy | When it's falsy (text + class `.empty`) |
|---|---|---|
| `#name` | the name | *(the name is always there)* |
| `#clan` | the clan | `No clan yet` |
| `#bio` | the bio | `No bio yet` |
| `#last-match` | the date | `Never played` |

Use the value itself as the condition: `if (player.clan)`. No `=== ''`, no `Boolean()`.
Call `renderProfile(nightOwl)` when the page loads.

### Task 3 — Number fields: the `0` bug

1. Add `#level` and `#coins` to `renderProfile`, **the same way**: `if (player.level)` shows the number, else `Unknown` with `.empty`.
2. Load NightOwl: the level shows `Unknown`. Write in a comment why this is a bug.
3. Fix both fields: a number field is empty only when its value is `undefined` or `null`. Now NightOwl shows level `0`.

### Task 4 — Win rate: `NaN` vs `0`

The win rate is shown as a whole percentage: `0.64` → `64%`.

- `NaN` means "no match yet" → `No matches yet` with `.empty`
- `0` means "lost every match" → `0%`, a real value

1. Write it first with a truthy check. Test with Zed (Task 5 buttons, or call `renderProfile(zed)`): the result is wrong. Write why in a comment.
2. Fix it with `Number.isNaN`.

### Task 5 — The buttons

- `.btn-p1` shows NightOwl, `.btn-p2` shows Zed, `.btn-p3` shows Luna.
- When you switch players, a field that was empty but now has a value must **lose** the `.empty` class.

## Rules

- Text fields (`clan`, `bio`, `lastMatch`): truthy check only (`if (player.bio)`).
- Number fields (`level`, `coins`, `winRate`): **no** truthy check.
- `renderProfile` is the only function that touches the card. The buttons call it.
- Change the look only with `classList`.
- No `==`.

## Expected result

**Console:**

```
0 → false
'0' → true
'' → false
' ' → true
'false' → true
null → false
undefined → false
NaN → false
-1 → true
[] → true
{} → true
```

**Page:**

| Field | NightOwl | Zed | Luna |
|---|---|---|---|
| Name | NightOwl | Zed | Luna |
| Clan | *No clan yet* | Atlas Wolves | Night Riders |
| Level | 0 | 12 | 45 |
| Coins | 150 | 0 | 9800 |
| Bio | *No bio yet* | Sniper main 🎯 | GG only |
| Last match | *Never played* | 2026-09-27 | 2026-09-28 |
| Win rate | *No matches yet* | 0% | 64% |

*Italic* = grey with the `.empty` class. Click NightOwl → Luna → NightOwl: every field is right each time.

## Done when

- [ ] Task 1: 11 predictions written first, then checked
- [ ] Task 2: clan, bio and last match use truthy checks
- [ ] Task 3: the level/coins bug is explained and fixed
- [ ] Task 4: the `NaN` vs `0` bug is explained and fixed with `Number.isNaN`
- [ ] Task 5: 3 buttons, and `.empty` is removed when a field gets a value
- [ ] Rules: no truthy check on number fields

## Bonus (optional)

A player named `'   '` (3 spaces) is truthy, but the name looks empty. Make a 4th player with that name and show `Anonymous` instead, with `.empty`. Use `trim()` (S09 §21). Why does `trim()` make the check work?

## Hints

<details><summary>Task 1</summary>

To print `'0' → true`, the label is a string that contains quotes: `"'0' →"` or `` `'0' →` ``. `console.log` puts a space between its arguments.

</details>

<details><summary>Task 2</summary>

A small helper saves a lot of lines: `setField(selector, text, isEmpty)` sets the text, then adds or removes `.empty`. Every field then takes one `if / else`, or even one call.

</details>

<details><summary>Task 3</summary>

`0` is one of the 5 falsy values, but `0` coins is a real amount. That's the `height = 0` example in [§14](../../../md/JS_S02.md#14-truthy--falsy-values).

</details>

<details><summary>Task 4</summary>

`0` and `NaN` are both falsy, so a truthy check can't tell them apart. `Number.isNaN(x)` is `true` only for `NaN`. `Math.round(winRate * 100)` gives a whole number (S12 §2).

</details>

<details><summary>Task 5</summary>

In `setField`, if you only ever `add('empty')`, the class stays forever. Remove it in the other case.

</details>
