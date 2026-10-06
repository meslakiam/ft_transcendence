# 07.09 TS — Typed Keys: Beat pad, typed

> **TS part of:** [07.09 — Keyboard Events](../exercise.md) (the same beat machine; do the JS part first)
> **Main topic:** a key typed by the user is a plain `string`, so it can't index `sounds` until a **type predicate** proves it's one of the 6 pad keys; and `e.target` is an `EventTarget | null` until `instanceof` narrows it — [TS_S07.md §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates), [TS_S07.md §5](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof)
> **Also uses:** literal union & `Record` (TS_S02 §8, TS_S07 §9), the `in` operator (TS_S07 §3), `KeyboardEvent` (TS_S05 §3), `?.` (TS_S02 §11), `TS7053` (TS_S10 §6)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

You build the beat pad again. `e.key` can be any key of the keyboard, so `sounds[key]` is an error: TypeScript can't know that the key has a sound. You give it a `PadKey` type, a `Record` that must have all 6 sounds, and a small function that **proves** a key is a pad key. Then the input bug of the JS part: `e.target` is only an `EventTarget`, and `instanceof` tells TypeScript, at runtime, that it's an input. You train narrowing values that come from the user before you use them.

## Revise first (10 min)

- [TS_S07 §6 Type Predicates](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates): writing `x is Type` yourself, and the warning.
- [TS_S07 §5 `instanceof`](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof) and [§3 `in`](../../../../../ts/md/TS_S07.md#3-more-on-type-guards-the-in-operator).
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type).
- [JS S07 §9 Keyboard Events](../../../../md/JS_S07.md#9-keyboard-events).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `sounds` object and `MAX_PATTERN` (8), the `e.key` table to fill (Task 1), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the beat pad of the JS part (`../style.css`): `input#song-name`, `.key-info`, 6 `.pad` elements (`#pad-a`, `#pad-s`, `#pad-d`, `#pad-f`, `#pad-j`, `#pad-k`), and the screen `.last-sound`, `.hits`, `.sequence`. It loads `dist/app.js`.
- `../style.css` has `.playing`: a pad lights up.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_09-keyboard-events/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — What does `e.key` give?

Listen to `keydown` on `document`. Hover over the event and over `e.key`, and write their types. Show the key in `.key-info`, inside quotes, like the JS part (`e.key: "a"`), and fill the table of keys.

### Task 2 — Light up the pads

1. In the handler, make the key lower case, then log `sounds[key]`. Run `tsc` and write the error. Why can't TypeScript allow it?
2. Create `type PadKey = 'a' | 's' | 'd' | 'f' | 'j' | 'k';` and give `sounds` the type `Record<PadKey, string>`. Leave out `k` once: write the error.
3. Write `isPadKey(key: string): key is PadKey`: it returns `key in sounds`. Remove the return type once: does the `sounds[key]` error come back? Put it back.
4. Use it as a guard clause: `if (!isPadKey(key)) return;`. After it, `sounds[key]` compiles: show the sound in `.last-sound`.
5. Select the pad with `` document.querySelector(`#pad-${key}`) ``. Hover over the result. Add `.playing` with `?.`. In a `keyup` listener, remove it the same way.

### Task 3 — Count the hits, and the held key

`hits` counts one hit per press, like the JS part: hover over `e.repeat` and count only when it's `false` (the pad stays lit while the key is held).

### Task 4 — The pattern

Keep `const pattern: string[] = [];` with the last hits in upper case, shown in `.sequence` separated by spaces. Remove the **oldest** hit when it's longer than `MAX_PATTERN`. **Escape** clears everything (pattern, hits, `—`), **Enter** logs `Pattern: D F J K A S D F`. Handle Escape and Enter **before** the `isPadKey` guard.

### Task 5 — Don't play while typing

1. At the top of both handlers (after `.key-info`), stop if the event comes from the input. Try `e.target.tagName === 'INPUT'` first: write the errors.
2. Use `instanceof HTMLInputElement` instead. Hover over `e.target` inside that `if`. Why does `instanceof` work, when a `type` alias couldn't be checked like this?

## Rules

- Both listeners are on `document`.
- `sounds` is a `Record<PadKey, string>`, read with brackets only after `isPadKey`. No `as`, no `any`.
- Only `classList` for the pads.
- Guard clauses (early `return`), not deep nested `if`s.

## Expected result

`tsc` prints nothing. **Page**, keys in this order (the same as the JS part):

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

- [ ] Task 1: the 2 types, the `e.key` table, `.key-info` with quotes
- [ ] Task 2: the `string` index error, `PadKey` and the `Record` error, `isPadKey` written by hand, and the pads light up
- [ ] Task 3: hits counted once per press
- [ ] Task 4: the pattern with a max length, Escape and Enter
- [ ] Task 5: the `EventTarget` errors, and `instanceof` narrowing
- [ ] Rules: no `as`, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, replay the pattern with **P** (`setTimeout`, 300 ms apart). The pattern holds upper-case strings: to light the pad of each one, you need its lower-case `PadKey` again. Can you reuse `isPadKey` for that? What would you lose if you used `as PadKey` instead?

## Hints

<details><summary>Task 2</summary>

`e.key.toLowerCase()` is a `string`, and an object type only has its 6 keys: indexing it with any string is `TS7053` ([TS_S10 §6](../../../../../ts/md/TS_S10.md#6-keyof--a-more-useful-example), the note). TypeScript can't infer the predicate here, because `key in sounds` checks the **object**, not the key: you write `key is PadKey` yourself, and TypeScript trusts it ([TS_S07 §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)).

</details>

<details><summary>Task 4</summary>

`if (e.key === 'Escape') { …; return; }` comes before `if (!isPadKey(key)) return;`, or Escape would never get through. `pattern.shift()` removes the oldest.

</details>

<details><summary>Task 5</summary>

`e.target` is typed `EventTarget | null`: the event could come from anything that can receive events ([JS S13 §1](../../../../md/JS_S13.md#1-how-the-dom-really-works), the top of the chain). `HTMLInputElement` is a **class** that exists at runtime, so `instanceof` can check it; a type alias is gone after compiling ([TS_S07 §5](../../../../../ts/md/TS_S07.md#5-type-guards-with-instanceof), the warning).

</details>
