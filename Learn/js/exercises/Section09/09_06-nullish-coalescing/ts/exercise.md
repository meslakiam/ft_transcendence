# 09.06 TS — `??` and the Types of Missing Values: Config loader, typed

> **TS part of:** [09.06 — Nullish Coalescing](../exercise.md) (the same users, tests and saved settings; do the JS part first)
> **Main topic:** `??` removes only `null` and `undefined` from a type, `||` removes every falsy value: so `saved.theme ?? 'light'` keeps the `''` in its type and the compiler refuses it for a `Theme`; but a real `0` or `false` is just a `number` or a `boolean` for the types, so that choice stays yours; mixing `??` and `||` without `( )` doesn't compile — [TS_S02.md §15](../../../../../ts/md/TS_S02.md#15-nullish-coalescing)
> **Also uses:** union & literal types (TS_S02 §5, §8), `null` vs `undefined` (TS_S02 §11), tuples (TS_S02 §6), optional properties (TS_S02 §14)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You load the app's configuration again, with types for the saved settings (which may hold `null` or an empty theme) and for the finished `Config` (which may not). For one field, the compiler checks your choice of operator: `??` leaves the empty theme in the type. For the 3 others, both operators compile, and only you know whether `0` or `false` is a real setting. You train reading what `??` and `||` do to a type, and knowing when that isn't enough.

## Revise first (10 min)

- [TS_S02 §15 Nullish Coalescing](../../../../../ts/md/TS_S02.md#15-nullish-coalescing): the problem with `||`, the fix with `??`.
- [TS_S02 §11 The `null` and `undefined` types](../../../../../ts/md/TS_S02.md#the-null-and-undefined-types).
- [JS S09 §6 Nullish Coalescing](../../../../md/JS_S09.md#6-nullish-coalescing-).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `users`, `tests` and `saved` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the config page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_06-nullish-coalescing/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Fix Lina

1. Create `type User` (`name`, an optional `volume`) and give `users` the type `User[]`.
2. Like the JS part, log the volumes with `??`:

```
Sara: volume 80
Omar: volume 50
Lina: volume 0
```

3. Hover over `user.volume ?? 50`, then change it to `||` for a moment and hover again. Do the types tell you which operator is right for a volume? Put `??` back.

### Task 2 — `||` vs `??`

1. Hover over `tests` and write its inferred type. Each element is a pair `[value, label]`: create `type TestValue = number | string | boolean | null | undefined;` and give `tests` an array-of-tuples type.
2. Loop with `for (const [value, label] of tests)` like the JS part, and hover over `value`:

```
0: || gives default · ?? gives 0
'': || gives default · ?? gives 
false: || gives default · ?? gives false
null: || gives default · ?? gives default
undefined: || gives default · ?? gives default
NaN: || gives default · ?? gives NaN
```

(The `''` line ends with an empty string.) Write the rule in one sentence.

### Task 3 — One operator per field, typed

1. Create `type Theme = 'light' | 'dark';` and 2 object types:
   - `SavedSettings`: what was saved, so it may be empty: `retries` (a number), `timeoutMs` (a number or `null`), `theme` (a `Theme` or `''`), `debug` (a boolean)
   - `Config`: what the app uses: the same 4 fields, with no `null` and no `''`
2. Give `saved` the type `SavedSettings`. Build `const config: Config` with the defaults of the JS part (3, 5000, `'light'`, `true`), one operator per field, each with its reason in a comment:

```
retries 0 · timeout 5000 ms · theme light · debug false
```

3. Use `??` for the theme once: write the error. Which part of the type is the problem?
4. Use `||` for `retries` once: does it compile? What does the line print? Write why TypeScript can't help with this choice. Undo both.

### Task 4 — A chain of `??`

1. The language comes from 2 places, then a fallback. Write `readEnv(): string | undefined` (returns `undefined`) and `readFile(): string | null` (returns `null`). Then one expression with 2 `??`:

```
language: fr
```

2. Hover over the chain. Remove the last `?? 'fr'` once and hover again: what can come out now? Put it back.
3. Make `readFile` return `''`: what does the line print? Can the type `string | null` say that `''` means "not chosen"? Put `null` back.

### Task 5 — Mixing `??` with `||`

`const count = 0, backup = 5;`. Write `count ?? backup || 10` once: write the error. In the JS part, when did you find this mistake? Here? Then log both groupings with `( )`:

```
(count ?? backup) || 10 → 10
count ?? (backup || 10) → 0
```

## Rules

- No `any`, no `as`.
- No `if` and no ternary in this exercise.
- `config` has the type `Config`, and every field has a comment with the reason for its operator.

## Expected result

`tsc` prints nothing. **Console:**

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

## Done when

- [ ] Task 1: `User`, `??`, and the 2 hovers
- [ ] Task 2: the tuple type for `tests`, the 6 values, the rule
- [ ] Task 3: `SavedSettings` and `Config`, a reasoned operator per field, the theme error, the `retries` test
- [ ] Task 4: the typed chain, its type with and without the fallback, the `''` test
- [ ] Task 5: the mixing error, and the 2 groupings
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Write a generic `withDefault<T>(value: T | null | undefined, fallback: T): T` that uses `??` ([TS_S08 §5](../../../../../ts/md/TS_S08.md#5-generic-functions--inference)). Build `config` with it for `retries`, `timeoutMs` and `debug`. Then try it for `theme`: write the error. Which type did TypeScript pick for `T`, and why?

## Hints

<details><summary>Task 1</summary>

`user.volume` is `number | undefined`. Both operators remove `undefined`, so both give `number`. `0` and `80` are both `number`s: the difference between "muted" and "not set" lives in the values, not in the types.

</details>

<details><summary>Task 3</summary>

`saved.theme` is `Theme | ''`. `||` removes every falsy value, `''` too, so it gives a `Theme`. `??` only removes `null` and `undefined`, so `''` stays in the type, and a `Config` can't hold it. For `retries`, `0 || 3` and `0 ?? 3` are both `number`s.

</details>

<details><summary>Task 5</summary>

JavaScript refuses `??` and `||` together without `( )`, and TypeScript reports it before the code runs: write the `( )` to say which one goes first.

</details>
