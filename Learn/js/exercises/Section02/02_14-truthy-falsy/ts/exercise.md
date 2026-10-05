# 02.14 TS — Optional & Nullable Fields: Game profile card, typed

> **TS part of:** [02.14 — Truthy & Falsy Values](../exercise.md) (the same 3 players and card)
> **Main topic:** a type that says which fields can be empty, and how (missing, `null`); narrowing with truthy checks; `??` vs `||` — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing), [§14](../../../../../ts/md/TS_S02.md#14-optional-parameters--properties), [§15](../../../../../ts/md/TS_S02.md#15-nullish-coalescing)
> **Also uses:** object type aliases (TS_S02 §9), typed `querySelector` (TS_S15 §5), `classList.toggle` (JS S07 §8), `Math.round` (JS S12 §2)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page

## Goal

In the JS part, the bugs came from truthy checks on fields that can be `0` (coins, a 0% win rate). Here the `Player` type says which fields can be empty at all, and how: a missing `bio`, a `null` last match, a `null` win rate. A field that can't be empty needs no check, and a field that can be empty **must** be checked: the compiler refuses the value until you do. You also see why `??` is right for one field and wrong for another. You train modelling "no value" in types.

## Revise first (10 min)

- [TS_S02 §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing): `| null`, and narrowing with `if (!value)`.
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties): `bio?: string`.
- [TS_S02 §15 Nullish Coalescing](../../../../../ts/md/TS_S02.md#15-nullish-coalescing): the table `||` vs `??`.
- [JS S02 §14 Truthy & Falsy](../../../../md/JS_S02.md#14-truthy--falsy-values): the 5 falsy values.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 3 players of the JS part (no types yet), and one `// TODO Task N` marker per task.
- `index.html`: the profile card of the JS part (`../style.css`): `#name`, `#clan`, `#level`, `#coins`, `#bio`, `#last-match`, `#win-rate`, and the buttons `.btn-p1`, `.btn-p2`, `.btn-p3`. It loads `dist/app.js`.
- `../style.css` has `.empty`: a field in grey italics.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_14-truthy-falsy/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The `Player` type

1. Create the type alias `Player`:

| Property | Type | Empty when |
|---|---|---|
| `name` | string | never |
| `clan` | string | `''`: no clan yet |
| `level`, `coins` | number | never (`0` is a real value) |
| `bio` | an **optional** string | the property is missing |
| `lastMatch` | a string or `null` | `null`: never played |
| `winRate` | a number or `null` | `null`: no match yet |

2. Give the type to the 3 players. In `nightOwl`, delete the line `bio: undefined` (an optional property can simply be missing).
3. `nightOwl` still has `winRate: NaN`, and it compiles. Answer in a comment: why? Then change it to `null`.

### Task 2 — Text fields: a truthy check narrows the type

1. Write `setField(selector: string, text: string, isEmpty: boolean): void`. It finds the element (throw an `Error` if it's not there), sets its text, and adds `.empty` when `isEmpty` is `true` or **removes** it when `false` (one `classList.toggle`).
2. Start `renderProfile(p: Player): void` with 3 fields:
   - `#name`: the name, never empty
   - `#bio`: first try `setField('#bio', p.bio, false);` with no check. Write the error. Then use `if (p.bio)`: inside, `p.bio` is a `string`. Else show `No bio yet` with `.empty`.
   - `#clan`: the clan, or `No clan yet` with `.empty` when it's `''`
3. Call `renderProfile(nightOwl)` when the page loads.

### Task 3 — `null` fields, and `??` vs `||`

1. `#last-match`: the date, or `Never played` with `.empty` when it's `null`. Use `??` for the text.
2. Try `??` for the clan too: `p.clan ?? 'No clan yet'`. What does NightOwl show? Write why, then go back to your Task 2 version.
3. `#level` and `#coins`: the numbers as text. The type says they're never empty: **no** check at all. Try `p.coins || 'No coins'` for Zed and write what it shows, then undo.
4. `#win-rate`: `No matches yet` with `.empty` when it's `null`, else a whole percentage (`0.64` → `64%`). First try `Math.round(p.winRate * 100)` with no check, and write the error.

### Task 4 — The buttons

`.btn-p1` shows NightOwl, `.btn-p2` shows Zed, `.btn-p3` shows Luna. Each click calls `renderProfile`. Click NightOwl → Luna → NightOwl: every field is right each time (a field that gets a value loses `.empty`).

## Rules

- No `any`, and no `!` or `as` on a player's fields.
- Text fields where `''` means empty (`clan`): a truthy check or `||`.
- Fields that can be `null` or missing: a check on exactly that (`=== null`, `??`, or `if (p.bio)` for the optional string).
- Number fields that can't be empty (`level`, `coins`): no check.
- `renderProfile` is the only function that calls `setField`.

## Expected result

`tsc` prints nothing. **Page** (*italic* = grey, with `.empty`):

| Field | NightOwl | Zed | Luna |
|---|---|---|---|
| Name | NightOwl | Zed | Luna |
| Clan | *No clan yet* | Atlas Wolves | Night Riders |
| Level | 0 | 12 | 45 |
| Coins | 150 | 0 | 9800 |
| Bio | *No bio yet* | Sniper main 🎯 | GG only |
| Last match | *Never played* | 2026-09-27 | 2026-09-28 |
| Win rate | *No matches yet* | 0% | 64% |

## Done when

- [ ] Task 1: `Player`, the 3 typed players, and the `NaN` answer
- [ ] Task 2: `setField`, the `p.bio` error, and the 3 text fields
- [ ] Task 3: last match with `??`, the 2 experiments written down, the numbers with no check, and the win rate error
- [ ] Task 4: the 3 buttons, `.empty` removed when a field gets a value
- [ ] Rules: the right check for each kind of field, no `!` / `as` on fields

## Bonus (optional)

A 4th player, `ghost`, has the name `'   '` (3 spaces). The type says `name: string`, and 3 spaces are a valid string, so TypeScript is happy, but the card looks empty. Show `Anonymous` with `.empty` instead, using `trim()` ([JS S09 §21](../../../../md/JS_S09.md#21-strings--part-2)). Test it with `renderProfile(ghost)` on load, then go back to NightOwl.

## Hints

<details><summary>Task 1</summary>

`bio?: string` and `lastMatch: string | null` ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-properties), [§11](../../../../../ts/md/TS_S02.md#the-null-and-undefined-types)). `typeof NaN` is `'number'`: for TypeScript, `NaN` is a number like any other, so a type can't tell "no value" from a real number. `null` can.

</details>

<details><summary>Task 2</summary>

`p.bio` is `string | undefined`, and `setField` wants a `string`. Inside `if (p.bio) { … }`, TypeScript narrows it to `string` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)). `classList.toggle('empty', isEmpty)` adds the class when the 2nd argument is `true`, removes it when `false`.

</details>

<details><summary>Task 3</summary>

`??` falls back only on `null` or `undefined`, `||` on every falsy value ([TS_S02 §15](../../../../../ts/md/TS_S02.md#15-nullish-coalescing), the table). Is `''` `null`? Is `0` falsy? For the win rate, check `p.winRate === null` first: after that, it's a `number`.

</details>

<details><summary>Task 4</summary>

`document.querySelector<HTMLButtonElement>('.btn-p2')!.addEventListener('click', () => renderProfile(zed));`. If a field stays grey, look at `setField`: does it remove `.empty`?

</details>
