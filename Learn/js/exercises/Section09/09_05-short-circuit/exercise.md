# 09.05 — Short Circuiting (`&&` and `||`): Music app defaults & guards

> **Main topic:** `||` returns the first **truthy** value, `&&` returns the first **falsy** value, both can return any type and stop early (short-circuit); `||` for defaults, `&&` to run code only when something exists — [JS_S09.md §5](../../../md/JS_S09.md#5-short-circuiting--and-)
> **Also uses:** truthy / falsy (S02 §14), `for-of` (S09 §9), template literals (S02 §10)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A music app needs default values (volume, display name) and small guards ("show the download button only for premium members"). `||` and `&&` do both in one expression. You predict what they return, use them for real features, and find the 2 classic traps: `||` throws away a real `0`, and `&&` can leak a `0` into the page.

## Revise first (10 min)

- [S09 §5 Short Circuiting](../../../md/JS_S09.md#5-short-circuiting--and-): the `||` rules, the `&&` rules, and the `numGuests = 0` warning.
- [S02 §14 Truthy & Falsy](../../../md/JS_S02.md#14-truthy--falsy-values): the 5 falsy values.

## Starting point

- `script.js`: 3 arrays (`users` with volumes, `profiles` with names, `members` with a premium flag), 8 expressions to predict, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Predict, then check

Write your prediction after each of the 8 expressions in the comment. Then log them in the format `<expression> → <result>`: put the expressions in an array of **strings**, and loop with `for-of`, using `eval(expression)` to compute each one (`eval` runs a string as code: fine for a test like this, never for real user input).

```
0 || 'Guest' → Guest
```

For each wrong prediction, write the rule you missed.

### Task 2 — Defaults with `||`

For each user, log the volume, with a default of `50` when there is no volume. Use `||`:

```
Sara: volume 80
Omar: volume 50
Lina: volume 50
```

Lina **muted** her app on purpose (`0`), and now she gets `50`! Write in a comment why. (The next exercise fixes it.)

### Task 3 — A chain of fallbacks

For each profile, greet the user with the first name that exists: the nickname, else the full name, else `'Anonymous'`. One expression with 2 `||`:

```
Hello nadz
Hello Karim Tazi
Hello Anonymous
```

Here, is skipping an empty `''` nickname a bug or what you want? Why?

### Task 4 — `&&` as a guard

Write the arrow `showDownload(name)` that logs `⬇️ Download button for <name>`. Loop over `members` and call it **only for premium members**, with `&&` instead of an `if`:

```
⬇️ Download button for Sara
```

Write in a comment why `showDownload` is never even **called** for Omar.

### Task 5 — The `&&` trap in a UI

A cart badge shows the number of items, but only if the cart isn't empty. Someone wrote:

```js
`${cart.length && `${cart.length} items`}`
```

Log it for `const cart = [];` and for `const cart2 = ['Milk', 'Tea'];`:

```
Badge shows: 0
Badge shows: 2 items
```

The empty cart shows a `0` on the page instead of nothing! Write in a comment why `&&` returned `0`, and fix it so the empty cart shows an empty badge (use a comparison, like `cart.length > 0 && …`, or a ternary). What does the fixed version show for the empty cart?

## Rules

- Task 2 and 3: `||` only, no `if`, no ternary.
- Task 4: `&&` only, no `if`.
- Predictions are written **before** you run.

## Expected result

```
0 || 'Guest' → Guest
'Nadia' || 'Guest' → Nadia
'' || null → null
undefined || 0 || '' || 'Hi' || 42 → Hi
7 && 'ok' → ok
0 && 'ok' → 0
'a' && 42 && null && 'b' → null
true && 'last' → last
Sara: volume 80
Omar: volume 50
Lina: volume 50
Hello nadz
Hello Karim Tazi
Hello Anonymous
⬇️ Download button for Sara
Badge shows: 0
Badge shows: 2 items
```

(With your Task 5 fix, the first badge line shows `Badge shows: false` with `> 0 &&`, or `Badge shows: ` with a ternary: pick one and explain.)

## Done when

- [ ] Task 1: 8 predictions first, then checked
- [ ] Task 2: `||` defaults, and Lina's bug explained
- [ ] Task 3: a chain of 2 `||`, and "bug or wanted?"
- [ ] Task 4: `&&` guard, and why the function isn't called
- [ ] Task 5: the `0` leak explained and fixed

## Bonus (optional)

`||` and `&&` return **values**, not only `true` / `false`. Write `const label = member.premium && '⭐ Premium' || 'Free';` and test it for both members. Then find a case where this pattern gives the wrong answer (hint: what if the first value after `&&` is falsy?). Why is a ternary safer here?

## Hints

<details><summary>Task 1</summary>

`||` stops at the first truthy value and returns it; if none, it returns the **last** value. `&&` stops at the first falsy value and returns it; if none, it returns the last value.

</details>

<details><summary>Task 2</summary>

`0` is falsy, so `0 || 50` skips it. `||` can't tell "no value" from "a value that happens to be falsy".

</details>

<details><summary>Task 4</summary>

`m.premium && showDownload(m.name)`: when `m.premium` is `false`, `&&` returns `false` right away, and the right side is never evaluated.

</details>

<details><summary>Task 5</summary>

`0` is falsy, so `&&` returns it, and a template literal turns it into the text `'0'`. A comparison returns `false` instead, and a ternary lets you choose `''`.

</details>
