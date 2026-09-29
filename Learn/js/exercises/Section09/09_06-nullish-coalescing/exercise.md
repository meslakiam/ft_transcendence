# 09.06 — Nullish Coalescing (`??`): Config loader

> **Main topic:** `??` treats only `null` and `undefined` as "missing", so `0`, `''` and `false` survive; choosing between `||` and `??` for each value; `( )` when mixing them — [JS_S09.md §6](../../../md/JS_S09.md#6-nullish-coalescing-)
> **Also uses:** `||` (S09 §5), destructuring in `for-of` (S09 §1, §9)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

You fix the muted-volume bug of the last exercise with `??`, compare `||` and `??` side by side on every falsy value, then load an app's configuration where each field needs a thoughtful choice: is `0` a real setting or "not set"? Is `''`?

## Revise first (10 min)

- [S09 §6 Nullish Coalescing](../../../md/JS_S09.md#6-nullish-coalescing-): `numGuests = 0` with `||` vs `??`.
- [09.05](../09_05-short-circuit/exercise.md), Task 2: Lina's bug.

## Starting point

- `script.js`: the same `users` as 09.05, `tests` (pairs of `[value, label]` for the 6 tricky values), `saved` (settings from last time), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Fix Lina

Same as 09.05 Task 2, with `??` instead of `||`:

```
Sara: volume 80
Omar: volume 50
Lina: volume 0
```

### Task 2 — `||` vs `??`

Loop over `tests` with `for (const [value, label] of tests)`, and log what `value || 'default'` and `value ?? 'default'` give:

```
0: || gives default · ?? gives 0
'': || gives default · ?? gives 
false: || gives default · ?? gives false
null: || gives default · ?? gives default
undefined: || gives default · ?? gives default
NaN: || gives default · ?? gives NaN
```

(The `''` line ends with an empty string.) Write the rule in one sentence in a comment.

### Task 3 — One operator per field

Build `config` from `saved`, with these defaults: `retries` 3, `timeoutMs` 5000, `theme` `'light'`, `debug` `true`. For **each** field, choose `||` or `??`, and write why in a comment:
- `retries: 0` means "never retry": a real choice
- `timeoutMs: null` means "never set"
- `theme: ''` is not a valid theme: it means "not chosen"
- `debug: false` means "debug off": a real choice

```
retries 0 · timeout 5000 ms · theme light · debug false
```

### Task 4 — A chain of `??`

A language setting can come from 3 places, checked in order: `const envValue = undefined, fileValue = null, fallback = 'fr';`. One expression with 2 `??`:

```
language: fr
```

Then set `fileValue` to `''` and run again. What do you get, and is it what you want?

### Task 5 — Mixing `??` with `||`

`const count = 0, backup = 5;`. Write `count ?? backup || 10`: run, write the error. JavaScript refuses to guess what you mean. Write both groupings with `( )` and log them:

```
(count ?? backup) || 10 → 10
count ?? (backup || 10) → 0
```

Explain in a comment why they differ.

## Rules

- Task 1: `??` only.
- Task 3: every field has a comment with the reason for its operator.
- No `if` and no ternary in this exercise.

## Expected result

```
Sara: volume 80
Omar: volume 50
Lina: volume 0
0: || gives default · ?? gives 0
'': || gives default · ?? gives 
false: || gives default · ?? gives false
null: || gives default · ?? gives default
undefined: || gives default · ?? gives default
NaN: || gives default · ?? gives NaN
retries 0 · timeout 5000 ms · theme light · debug false
language: fr
(count ?? backup) || 10 → 10
count ?? (backup || 10) → 0
```

The Task 5 error: `SyntaxError: Unexpected token '||'`.

## Done when

- [ ] Task 1: Lina keeps her `0`
- [ ] Task 2: the 6 values compared, and the rule in one sentence
- [ ] Task 3: a reasoned choice for each field
- [ ] Task 4: a chain of `??`, and the `''` test
- [ ] Task 5: the mixing error, and the 2 groupings explained

## Bonus (optional)

Write `setting(value, fallback, allowEmpty)`: it returns `value ?? fallback` when `allowEmpty` is `true`, else `value || fallback`. Rewrite `config` with it. Is the code clearer, or less clear? Why?

## Hints

<details><summary>Task 2</summary>

`??` asks one question: "is it `null` or `undefined`?". `||` asks "is it falsy?", which also catches `0`, `''`, `false` and `NaN`.

</details>

<details><summary>Task 3</summary>

Use `??` when a falsy value is a real choice to keep. Use `||` when every falsy value means "not set".

</details>

<details><summary>Task 5</summary>

`(count ?? backup)` is `0` (not nullish), then `0 || 10` is `10`. In the other grouping, `count` is not nullish, so `??` returns it right away: `0`.

</details>
