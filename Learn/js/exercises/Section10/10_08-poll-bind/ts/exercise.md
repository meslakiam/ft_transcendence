# 10.08 TS — Challenge #1, Typed: Team trip poll, typed

> **TS part of:** [10.08 — Challenge #1 (bind)](../exercise.md) (the same poll; do the JS part first)
> **Main topic:** `new Array(4).fill(0)` is an `any[]` until you set its type; `prompt` returns `string | null` and `Number()` accepts both, so the Cancel and empty votes need a typed check; a `this` type that only asks for `answers` makes the fake-`this` test type-safe; and a method **without parameters** given straight to `addEventListener` compiles: TypeScript doesn't check `this` there, so `bind` stays your job — [TS_S11.md §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)
> **Also uses:** a generic class with its type set at `new` (TS_S08 §9), literal types (TS_S02 §8), default parameters (TS_S05 §4), intersection types (TS_S07 §2), `strictBindCallApply` (TS_S03 §6)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

You rebuild the team trip poll with a `Poll` type. The answers array starts as an `any[]`, a trap you fix at `new`. The results type becomes a literal union, and `displayResults` declares that it only needs `answers`, which is exactly why the fake-`this` test of Task 5 works. Then 2 honest limits: the button bug without `bind` compiles (unlike 10.07's), and the validation holes are about values, not types, so you close them with checks that also narrow `prompt`'s `string | null`. You train combining what the types check with what your code must still check.

## Revise first (10 min)

- [TS_S11 §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind): the `this` "parameter" (the `this: any` part).
- [TS_S02 §11 Type narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if).
- [TS_S07 §2 Intersection Types](../../../../../ts/md/TS_S07.md#2-intersection-types).
- [JS S10 §8 Challenge #1 — Poll app](../../../../md/JS_S10.md#8-challenge-1--poll-app).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `poll` object of the JS part, **without** a type (a TODO for `answers` and the methods), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the poll page (`../style.css`): `.btn-vote` and `.results`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_08-poll-bind/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Types, `answers` and `displayResults`

1. Hover over `new Array(4).fill(0)`: what type is it? Write it with `new Array<number>(4)` and hover again.
2. Create `type ResultType = 'array' | 'string';`, `type PollResults = { answers: number[] };` and `type Poll = PollResults & { … }` with `question`, `options`, and the 2 methods: `displayResults(this: PollResults, type?: ResultType): void` and `registerNewAnswer(this: Poll): void`. Give `poll` the type `Poll`.
3. Select `.results` and `.btn-vote` with their element types (check them for `null`). Write `displayResults` like the JS part, with the default `'array'`. Call `poll.displayResults('table')` once: write the error.

### Task 2 — `registerNewAnswer`

Write it like the JS part, with the challenge's validation for now. Hover over the result of `prompt(…)`. Does `Number(input)` compile with that type?

### Task 3 — Attach it with `bind`

1. Attach `poll.registerNewAnswer` **without** `bind` first. Does `tsc` say anything? Click the button: what happens in the console?
2. Answer in a comment: in 10.07, the same mistake was a compile error. Which parameter made the difference? (Hint: `registerNewAnswer` has none.)
3. Fix it with `bind`. Vote `1`, `2`, `1`: `.results` shows `Poll results are 0, 2, 1, 0`.

### Task 4 — 2 holes in the validation

1. Vote `-1`, then an empty vote, like the JS part, and write what happened to `poll.answers[-1]` and to option 0. Can a type stop a `-1` index, or a `0` that came from an empty text?
2. Fix `registerNewAnswer`: return early when the input is `null` or empty after `trim` (hover over `input` after that line: `null` is gone), and count only a whole number from `0` to `answers.length - 1`.
3. Reload and vote `1`, `2`, `1`, `5`, `-1`, `abc`, *(empty)*, `1.5`, then **Cancel**: only the first 3 count.

```
Poll results are 0, 2, 1, 0
```

### Task 5 — Test with a fake `this`

Like the JS part, call `displayResults` with `call` and `{ answers: [5, 2, 3] }`:

```
Poll results are 5, 2, 3
```

Call it once with `{ votes: [5, 2, 3] }`: write the error. Then answer: why does the fake object work without `options` and `question`?

## Rules

- No `any`, no `as`, no `!`.
- All the poll's data and behavior live in `poll`; methods use `this` and declare it.
- The listener is a bound method. `displayResults` uses a default parameter.

## Expected result

`tsc` prints nothing.

**Page:** after the votes of Task 4.3: `Poll results are 0, 2, 1, 0`.

**Console:** on load `Poll results are 5, 2, 3` (Task 5); then after each counted vote the array and the line `Poll results are …`.

## Done when

- [ ] Task 1: `any[]` vs `number[]`, the 3 types, the `'table'` error
- [ ] Task 2: `prompt`'s type, and `Number` accepting it
- [ ] Task 3: the missing `bind` that compiles, and why
- [ ] Task 4: the holes TypeScript can't see, closed by narrowing and checks
- [ ] Task 5: the fake `this`, and the `votes` error
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, show `Leading: Essaouira (2 votes)` under the results. Write `leading(this: Poll): string`. What does it return for a tie, and which type would make "no leader" explicit?

## Hints

<details><summary>Task 1</summary>

`new Array(4)` gets no values, so TypeScript can't infer the element type: it uses `any`. `new Array<number>(4)` sets it, like `new Set<string>()` in 09.14.

</details>

<details><summary>Task 3</summary>

A click listener may be any function that accepts an event. `registerNewAnswer` takes no parameter at all, so it fits, and TypeScript doesn't compare the `this` types there. In 10.07, `addStamps(n: number)` failed because the event can't be a `number`.

</details>

<details><summary>Task 5</summary>

`displayResults(this: PollResults, …)` only asks for an object with `answers: number[]`. With `strictBindCallApply`, `call` checks the fake object against that type, and the object literal can't have a property the type doesn't know.

</details>
