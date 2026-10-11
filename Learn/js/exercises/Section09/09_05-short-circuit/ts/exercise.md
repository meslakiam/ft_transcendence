# 09.05 TS — The Types of `||` and `&&`: Music app defaults & guards, typed

> **TS part of:** [09.05 — Short Circuiting](../exercise.md) (the same users, profiles and members; do the JS part first)
> **Main topic:** `||` and `&&` give **union** types: TypeScript refuses a check whose result is fixed before the code runs, the badge's type shows the leaking `0`, and a `string` return type turns that leak into an error; what types can't see is a real `0` that `||` throws away — [TS_S02.md §5](../../../../../ts/md/TS_S02.md#union-types), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#return-value-types)
> **Also uses:** optional properties (TS_S02 §14), possibly `undefined` (TS_S02 §11), the `void` type (TS_S02 §10), arrays of an object type (TS_S04 §4)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the music app's defaults and guards again, and read the **type** of each `||` and `&&` expression. TypeScript refuses the expressions whose result is decided before the code runs, catches a misspelled guard, and makes sure a fallback chain really ends with a string. The `&&` badge bug becomes visible in a type (`string | 0`), and an error as soon as the function promises a `string`. Lina's muted volume still slips through: you write down why. You train reading union types as "what can come out of this expression".

## Revise first (10 min)

- [TS_S02 §5 Union types](../../../../../ts/md/TS_S02.md#union-types) and [§10 Return value types](../../../../../ts/md/TS_S02.md#return-value-types).
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties) and [§15 The problem with `||`](../../../../../ts/md/TS_S02.md#the-problem-with-).
- [JS S09 §5 Short Circuiting](../../../../md/JS_S09.md#5-short-circuiting--and-).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 3 arrays of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the music app page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_05-short-circuit/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Let TypeScript check the 8 expressions

1. Write the 8 expressions of the JS part as real code: `const e1 = 0 || 'Guest';` … `const e8 = true && 'last';`. Run `tsc`: some lines don't compile. Write which ones, and the 2 different messages.
2. Answer in a comment: why does TypeScript refuse them? Would anybody write `'Nadia' || 'Guest'` on purpose?
3. Comment out the lines that don't compile. Hover over the others: does TypeScript agree with your predictions from the JS part?

No `eval` here: it returns `any` (TypeScript can't know what a string of code computes).

### Task 2 — Defaults with `||`

1. Hover over `users` and write its inferred type. Create `type User` (`name`, and an **optional** `volume`) and give `users` the type `User[]`.
2. Like the JS part, log each volume with `||` and a default of `50`. Hover over `user.volume || 50`:

```
Sara: volume 80
Omar: volume 50
Lina: volume 50
```

3. Lina's bug is still here, and `tsc` says nothing. Answer in a comment: why can't the type `number | undefined` tell TypeScript that `0` is a real volume? (The next exercise fixes it.)

### Task 3 — A chain of fallbacks

1. Create `type Profile` (`nickname` and `fullName`, both optional) and type `profiles`.
2. Write `greet(name: string): string`, which returns `` `Hello ${name}` ``. For each profile, call it with the chain of 2 `||` of the JS part:

```
Hello nadz
Hello Karim Tazi
Hello Anonymous
```

3. Remove `|| 'Anonymous'` once: write the error. The last value of a chain decides if it can be `undefined`.

### Task 4 — `&&` as a guard

1. Create `type Member` and type `members`. Write `showDownload(name: string): void`, and call it for premium members only, with `&&` like the JS part:

```
⬇️ Download button for Sara
```

2. Misspell the guard as `m.premuim` once: write the error. In the JS part, what would this typo have done?
3. Hover over the whole `m.premium && showDownload(m.name)` expression: which 2 types can come out?

### Task 5 — The `&&` trap, typed

1. Write `badgeText(cart: string[]): string` that returns `` cart.length && `${cart.length} items` `` (no template literal around it). Run `tsc`: write the error. Which part of the type is the bug of the JS part?
2. Wrap the expression in a template literal, like the JS part: does it compile now? What would the badge show for an empty cart? Why can't TypeScript help this time?
3. Try the JS part's comparison fix, `cart.length > 0 && …`, without a template literal: write the error.
4. Write the version that is really a `string`, with a ternary. Log both carts:

```
Badge: []
Badge: [2 items]
```

## Rules

- No `any`, no `eval`, no `as`.
- Task 2 and 3: `||` only, no `if`, no ternary. Task 4: `&&` only.
- `badgeText` returns a `string`, without a template literal around the whole result.

## Expected result

`tsc` prints nothing. **Console:**

```
Sara: volume 80
Omar: volume 50
Lina: volume 50
Hello nadz
Hello Karim Tazi
Hello Anonymous
⬇️ Download button for Sara
Badge: []
Badge: [2 items]
```

## Done when

- [ ] Task 1: the refused expressions, the 2 messages, and the hovers
- [ ] Task 2: `User`, the `||` defaults, and why Lina's bug compiles
- [ ] Task 3: `Profile`, `greet`, and the error without `'Anonymous'`
- [ ] Task 4: `Member`, the guard, the `premuim` error, the type of the guard
- [ ] Task 5: the `string | 0` error, the template literal that hides it, the `> 0 &&` error, the ternary
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `const label = m.premium && '⭐ Premium' || 'Free';` for both members, and hover over `label`. Then change `'⭐ Premium'` to `''` (an empty label for premium members): does it compile? What does Sara get now? A type can be right while the logic is wrong: rewrite it with a ternary.

## Hints

<details><summary>Task 1</summary>

When the left side is a literal like `'Nadia'` or `''`, the result is known before the code runs: the right side is never used, or always used. That's almost always a mistake, so TypeScript reports it. It lets the literals `true`, `false`, `0` and `1` through: those are often written on purpose, like `while (true)`.

</details>

<details><summary>Task 2</summary>

`0` is a `number`, like `80`. The type says what a value **is**, not which numbers mean "no value": that's a decision your code makes, and `||` makes the wrong one here.

</details>

<details><summary>Task 5</summary>

`&&` returns the first falsy value: for a number, that's `0`. The type `string | 0` says exactly that. A template literal turns **any** value into text, so `` `${…}` `` is always a `string`, and the `0` becomes the text `'0'`. A comparison returns `false` when it fails: `string | false`.

</details>
