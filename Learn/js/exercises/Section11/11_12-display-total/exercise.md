# 11.12 — Bankist step (`calcDisplayBalance`): Player XP

> **Main topic:** the idea behind Bankist's `calcDisplayBalance`: compute a total from a history array with `reduce`, **store** it on the object (so other features can use it without recomputing), and display it — [JS_S11.md §12](../../../md/JS_S11.md#12-bankist-calcdisplaybalance)
> **Also uses:** `reduce` (S11 §11), `push` (S03 §9), click events (S07 §3), `Math.floor` (S12 §2)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → page

## Goal

A game shows the player's XP. The XP is not stored as one number: it's a history of gains and losses, like Bankist's movements. You compute the total with `reduce`, save it on the player object, show the XP and the level, and let the player win matches and buy items, where buying checks the **stored** total.

## Revise first (10 min)

- [S11 §12 Bankist: calcDisplayBalance](../../../md/JS_S11.md#12-bankist-calcdisplaybalance).
- [S11 §11](../../../md/JS_S11.md#11-reduce): a sum with `reduce`.

## Starting point

- `index.html`: `.player-name`, `.xp-total`, `.level`, 3 buttons (`.btn-win`, `.btn-sword`, `.btn-potion`) and a `.message`. It loads `script.js` with `defer`.
- `script.js`: the `player` object (a name and an `xpHistory` of gains and losses), the labels selected, and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — `calcDisplayXP`

Write `calcDisplayXP(player)`: it computes the total of `xpHistory` with `reduce`, **stores** it as `player.xp`, and shows it in `.xp-total` (`365 XP`). Also show the name in `.player-name` (`🎮 NightOwl`). Call it on load.

### Task 2 — The level

A level is every 100 XP, starting at level 1: level = floor(xp ÷ 100) + 1. Show it in `.level` inside `calcDisplayXP`:

`365 XP` → `Level 4`

### Task 3 — Win a match

`.btn-win` adds `+100` to the **history** (not to `player.xp` directly), then calls `calcDisplayXP` again. The message says `+100 XP! ⚔️`.

### Task 4 — Buy with the stored total

`.btn-sword` (300 XP) and `.btn-potion` (50 XP): if `player.xp` is at least the cost, add `-cost` to the history, recompute, and show `Bought: <item> 🛍️`; else show `Not enough XP (<xp> / <cost>)`. Write one function `buy(item, cost)` used by both buttons.

| Action | XP | Level | Message |
|---|---|---|---|
| Page load | `365 XP` | `Level 4` | *(empty)* |
| Golden sword | `65 XP` | `Level 1` | `Bought: Golden sword 🛍️` |
| Golden sword | `65 XP` | `Level 1` | `Not enough XP (65 / 300)` |
| Win a match | `165 XP` | `Level 2` | `+100 XP! ⚔️` |
| Health potion | `115 XP` | `Level 2` | `Bought: Health potion 🛍️` |

### Task 5 — Why store it?

Answer in a comment: `buy` reads `player.xp` instead of running the `reduce` again. Why is that better, and what must you **never** forget after you change the history? (Look at what Bankist does after a transfer.)

## Rules

- The history is the source of truth: every change goes into `xpHistory`, then `calcDisplayXP` recomputes.
- Only `calcDisplayXP` writes `player.xp` and the XP / level labels.
- `buy` is one function used by 2 buttons.

## Expected result

**Page:** the 5 rows of the Task 4 table, in that order.

## Done when

- [ ] Task 1: `reduce` → stored on the object → displayed
- [ ] Task 2: the level from the total
- [ ] Task 3: a gain pushed into the history
- [ ] Task 4: one `buy` function that checks the stored total
- [ ] Task 5: why store it, and when to recompute

## Bonus (optional)

Show the last 5 history entries under the XP (`+45 · -50 · +200 · -30 · +80`, newest first) with `slice(-5)`, `toReversed()` (S11 §25) and `map`.

## Hints

<details><summary>Task 1</summary>

`player.xp = player.xpHistory.reduce(…, 0);`, then the labels.

</details>

<details><summary>Task 4</summary>

`const buy = function (item, cost) { … }`, and each button calls it through a small arrow: `() => buy('Golden sword', 300)`. After `push`, call `calcDisplayXP(player)` so `player.xp` is fresh again.

</details>
