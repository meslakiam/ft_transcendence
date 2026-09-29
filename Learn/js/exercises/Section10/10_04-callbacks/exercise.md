# 10.04 — Functions Accepting Callbacks: Message formatter

> **Main topic:** higher-order functions that receive a **callback**: the HOF decides when to call it, the callback decides what happens; passing the function value (not calling it), `fn.name`, and abstraction — [JS_S10.md §4](../../../md/JS_S10.md#4-functions-accepting-callbacks)
> **Also uses:** rest in destructuring (S09 §4), `split` / `join` / `replaceAll` (S09 §21–22), `forEach` (S11 §3)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A messaging app formats titles and messages in many ways: upper-case the first word, make a URL slug, hide bad words. Instead of writing a new loop for each, you write small **callbacks** that do one job, and higher-order functions that apply any of them. It's the lesson's `transformer`, grown into a tiny reusable toolkit.

## Revise first (10 min)

- [S10 §4 Functions Accepting Callbacks](../../../md/JS_S10.md#4-functions-accepting-callbacks): `oneWord`, `upperFirstWord`, `transformer`, `high5`, and "why callbacks?".

## Starting point

- `script.js`: a `titles` array and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — 3 small callbacks

Write 3 function **expressions** (so they have a `name`), each taking a string and returning a new one:
- `upperFirstWord(str)`: the first word in upper case, the rest unchanged
- `slugify(str)`: lower case, trimmed, spaces replaced by `-`
- `censor(str)`: every `'stupid'` replaced by `'***'`

### Task 2 — `transformer`

Write `transformer(str, fn)`: it logs the original, the result of calling `fn` on it, and the name of `fn`:

```
Original: flash sale on mint tea
Result: FLASH sale on mint tea
Done by: upperFirstWord
Original: Flash Sale On Mint Tea
Result: flash-sale-on-mint-tea
Done by: slugify
```

### Task 3 — `applyToAll`

Write `applyToAll(list, fn)`: it returns a **new** array with `fn` applied to every item (a `for-of` and `push`). Use it on `titles` twice:

```
BEST tea in fes | THIS stupid bug | NEW phones
best tea in fes | this *** bug | new phones
```

### Task 4 — An inline callback

Write `repeatAction(times, fn)`: it calls `fn(i)` for `i` from 1 to `times`. Call it with an **arrow written directly in the call**:

```
📩 SMS 1 sent
📩 SMS 2 sent
📩 SMS 3 sent
```

### Task 5 — Built-in higher-order functions

Write a named callback `logTitle(title, i)` that logs `'<i + 1>. <title>'`, and give it to `titles.forEach`:

```
1. best tea in fes
2. this stupid bug
3. new phones
```

Who calls `logTitle`, and with which arguments? Write it in a comment.

### Task 6 — Why callbacks?

Answer in a comment: `transformer` and `applyToAll` never know what the transformation does. What is this idea called in the lesson, and what do you gain from it? Give an example: a 4th effect you could add **without** changing `transformer` or `applyToAll`.

## Rules

- Callbacks are passed as values: `applyToAll(titles, censor)`, never `censor()`.
- `applyToAll` never changes `titles`.
- No `map`: write the loop yourself in `applyToAll` (that's what `map` does inside, S11).

## Expected result

```
Original: flash sale on mint tea
Result: FLASH sale on mint tea
Done by: upperFirstWord
Original: Flash Sale On Mint Tea
Result: flash-sale-on-mint-tea
Done by: slugify
BEST tea in fes | THIS stupid bug | NEW phones
best tea in fes | this *** bug | new phones
📩 SMS 1 sent
📩 SMS 2 sent
📩 SMS 3 sent
1. best tea in fes
2. this stupid bug
3. new phones
```

## Done when

- [ ] Task 1: 3 callbacks
- [ ] Task 2: `transformer` with `fn.name`
- [ ] Task 3: `applyToAll` returns a new array
- [ ] Task 4: an inline arrow callback
- [ ] Task 5: `forEach` with a named callback, and who calls it
- [ ] Task 6: abstraction explained

## Bonus (optional)

Write `onlyIf(test, fn)`: it returns a new callback that applies `fn` only when `test(str)` is `true`, else returns `str` unchanged. `applyToAll(titles, onlyIf(t => t.includes('tea'), upperFirstWord))` → `BEST tea in fes | this stupid bug | new phones`.

## Hints

<details><summary>Task 1</summary>

`upperFirstWord` is in [§4](../../../md/JS_S10.md#4-functions-accepting-callbacks): split, rest, then join. Arrow functions stored in a `const` get a name too, but function expressions make it obvious.

</details>

<details><summary>Task 3</summary>

`const out = []; for (const item of list) out.push(fn(item)); return out;`

</details>

<details><summary>Task 5</summary>

`forEach` calls your callback once per element, and gives it the element and its index (S11 §3).

</details>
