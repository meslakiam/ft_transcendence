# 16.14 — Building a simple promise: the café dice game

> **Main topic:** `new Promise(function (resolve, reject) { ... })`: the **executor** runs **immediately** and holds the async work; `resolve(value)` fulfills the promise (`.then` gets `value`), `reject(error)` rejects it (`.catch` gets `error`, best as an `Error` object); only the **first** `resolve` / `reject` counts; `Promise.resolve(x)` / `Promise.reject(err)` make already-settled promises, whose callbacks still run later (microtasks) — [JS_S16.md §14](../../../md/JS_S16.md#14-building-a-simple-promise)
> **Also uses:** `setTimeout` (S12 §11), `randomInt` (S12 §2), `.then` / `.catch` / `.finally` (S16 §7, §9)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → page + console

## Goal

Build your own promise for a café game: the dice rolls for 1 second, then you either win a free tea (fulfilled) or not (rejected). Then test the rules of promises: the executor runs at once, a promise settles only once, and some promises are born settled.

## Revise first (10 min)

- [S16 §14 Building a Simple Promise](../../../md/JS_S16.md#14-building-a-simple-promise): the lottery promise and the 5 bullet points.

## Starting point

- `index.html` / `style.css`: finished. A `.dice` face, a `.btn-roll` button, a `.result` line. The CSS has `rolling` (shakes the dice), `result--win` (green), `result--lose` (red).
- `script.js`: the elements, `faces` (6 dice characters), `randomInt`, and `// TODO` markers.

## Tasks

### Task 1 — `rollDice` returns a promise

`rollDice()` returns a new promise. Its executor logs `Rolling 🎲…`, then after 1 second picks a number from 1 to 6:

- 4 or more → **resolve** with `{ value, message: 'You rolled 5: your tea is free 🍵' }`;
- else → **reject** with `new Error('You rolled 2: no luck this time')`.

### Task 2 — Consume it on a click

On a click: disable the button, add `rolling` to the dice, then `rollDice()`:

- `.then`: show the face (`faces[value - 1]`) and the message in green;
- `.catch`: show the error's message in red (and the face of the number, if you can get it: see the Bonus);
- `.finally`: re-enable the button, remove `rolling`.

### Task 3 — The executor runs right away

Outside the click: log `1. before`, call `rollDice()` with an empty `.catch(() => {})` after it (so a loss isn't shown as an uncaught error), then log `3. after`:

```
1. before
Rolling 🎲…
3. after
```

Why is `Rolling 🎲…` between the 2, and not after `3. after`?

### Task 4 — A promise settles once

Make a promise whose executor calls `resolve('first')`, then `reject(new Error('second'))`, then `resolve('third')`. Consume it with `.then` and `.catch`:

```
Settled with: first
```

### Task 5 — Already settled promises

```js
Promise.resolve('instant win').then(x => console.log(x));
Promise.reject(new Error('instant loss')).catch(err => console.log(err.message));
console.log('sync line');
```

**Predict** the order, then check. Why does `sync line` come first, even though both promises are already settled?

### Task 6 — Reject with an `Error`, not a string

Make a promise that rejects with the **string** `'no luck'`. In its `.catch`, log `err.message`: what do you get? Log the error object in the console for both kinds (string vs `Error`): what extra information does the `Error` give?

## Rules

- `rollDice` uses `new Promise`, `resolve` and `reject` (no `async`).
- The rejection reason is always an `Error` object (except the test in Task 6).

## Expected result

- Click: the dice shakes for 1 second, then a face and either a green `You rolled 5: your tea is free 🍵` or a red `You rolled 2: no luck this time`. The button works again.
- Console:

```
1. before
Rolling 🎲…
3. after
sync line
Settled with: first
instant win
instant loss
```

(`sync line` depends on where you put Task 5, but it's always before the 2 `instant` lines. Each click also logs `Rolling 🎲…`.)

## Done when

- [ ] Task 1: a promise that resolves or rejects after 1 s
- [ ] Task 2: consumed with `.then` / `.catch` / `.finally`
- [ ] Task 3: the executor runs synchronously
- [ ] Task 4: only the first settle counts
- [ ] Task 5: already settled promises still run their callbacks later
- [ ] Task 6: string vs `Error` rejection compared

## Bonus (optional)

On a loss, the page should still show the rolled face. Put the number on the error: `const err = new Error(...); err.value = n; reject(err);`, and read `err.value` in `.catch`.

## Hints

<details><summary>Task 1</summary>

Inside the `setTimeout` callback: roll with `randomInt(1, 6)`, then one `if / else`: `resolve(...)` or `reject(new Error(...))`.

</details>

<details><summary>Task 3</summary>

`new Promise(executor)` calls the executor **during** the `new`, synchronously. Only the 1-second timer inside it is async.

</details>
