# 10.08 — Challenge #1 (bind): Team trip poll

> **Main topic:** the idea behind the Poll challenge: an object with methods that use `this`, a method used as a click handler (needs `bind`), a default parameter, and `call` with a fake `this` to test a method — [JS_S10.md §8](../../../md/JS_S10.md#8-challenge-1--poll-app)
> **Also uses:** `new Array(n).fill` (S11 §24), `prompt` (S02 §15), `Number.isInteger` (S12 §1), default parameters (S10 §1)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A team votes for its weekend trip. The poll is one object: it asks with `prompt`, counts the votes, and shows the results in 2 formats. You rebuild the challenge on new data, then you find 2 real holes in the challenge's validation (a `-1` vote and an empty vote), and fix them.

## Revise first (10 min)

- [S10 §8 Challenge #1 — Poll app](../../../md/JS_S10.md#8-challenge-1--poll-app): the whole object, the `bind`, and the bonus with `call`.

## Starting point

- `index.html`: a `.btn-vote` button and a `.results` paragraph. It loads `script.js` with `defer`.
- `script.js`: the `poll` object with `question` and 4 `options`, and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — Answers and `displayResults`

1. Add `answers` to `poll`: an array of 4 zeros, made with `new Array(4).fill(0)` (not typed).
2. Add `displayResults(type = 'array')`:
   - `'array'` → log the `answers` array
   - `'string'` → log `Poll results are 0, 1, 0, 0` **and** write the same text into `.results`

### Task 2 — `registerNewAnswer`

Add `registerNewAnswer()`. It shows a `prompt` with the question, the options (one per line) and `(Write option number)`, converts the answer to a number, adds 1 to the right slot of `answers` when the answer is valid, then calls `displayResults()` and `displayResults('string')`.

For now, validate **exactly** like the challenge: `typeof answer === 'number' && answer < this.answers.length && …` (short circuit, no `if`).

### Task 3 — Attach it with `bind`

Attach `registerNewAnswer` to `.btn-vote` with `bind`. Vote `1`, `2`, `1`: `.results` shows `Poll results are 0, 2, 1, 0`.

Write in a comment what happens without `bind`, and why.

### Task 4 — 2 holes in the validation

Now vote `-1`, then click and leave the box **empty** (click OK). Look at the console:
1. After `-1`: the array looks the same, but the poll object got something new. Log `poll.answers['-1']` and write what you see and why.
2. After the empty vote: which option got a vote nobody gave? Why?

Fix `registerNewAnswer`:
- a vote counts only if the input is not `null` (Cancel) and not empty after `trim`
- the number must be a whole number (`Number.isInteger`) from `0` to `answers.length - 1`

Reload and vote `1`, `2`, `1`, `5`, `-1`, `abc`, *(empty)*, `1.5`: only the first 3 count.

```
Poll results are 0, 2, 1, 0
```

### Task 5 — Test with a fake `this`

`displayResults` only needs an object with `answers`. Call it with `call` and fake data, without touching the real poll:

```
Poll results are 5, 2, 3
```

(`poll.displayResults.call({ answers: [5, 2, 3] }, 'string')`.) Why does it still work, even though that fake object has no `options` and no `question`? And what does the `.results` element show after this call?

## Rules

- All the poll's data and behavior live in the `poll` object; methods use `this`.
- The listener is a bound method.
- `displayResults` uses a default parameter, not `type = type || 'array'`.

## Expected result

**Page:** after the 8 votes of Task 4 (with the fix): `Poll results are 0, 2, 1, 0`.

**Console:** after each vote, the array (Chrome shows it like `(4) [0, 2, 1, 0]`) and the line `Poll results are …`. Task 5 logs `Poll results are 5, 2, 3`.

## Done when

- [ ] Task 1: `answers` from `fill`, and `displayResults` with a default
- [ ] Task 2: `registerNewAnswer` with `prompt`
- [ ] Task 3: `bind` on the button, and why it's needed
- [ ] Task 4: the `-1` and empty-vote holes explained and fixed
- [ ] Task 5: `call` with a fake `this`

## Bonus (optional)

Show the winner under the results: `Leading: Essaouira (2 votes)`, using the index of the biggest count to read `options`. What should it show when 2 options tie?

## Hints

<details><summary>Task 3</summary>

Without `bind`, the browser calls the method with `this` = the button: `this.question` is `undefined` and `this.answers` doesn't exist.

</details>

<details><summary>Task 4</summary>

`-1 < 4` is `true`, so `this.answers[-1]++` runs: arrays are objects, so it creates a **property** named `'-1'`, and `undefined + 1` is `NaN`. `Number('')` is `0`: an empty answer becomes a vote for option 0.

</details>

<details><summary>Task 5</summary>

`displayResults` only reads `this.answers`. With `call`, `this` is the fake object for that call only. The method also writes into `.results`: the fake results replace the real ones on the page until the next vote.

</details>
