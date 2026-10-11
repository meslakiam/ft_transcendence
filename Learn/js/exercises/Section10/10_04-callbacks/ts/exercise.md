# 10.04 TS — Typed Callbacks: Message formatter, typed

> **TS part of:** [10.04 — Functions Accepting Callbacks](../exercise.md) (the same titles and formatters; do the JS part first)
> **Main topic:** the callback's **function type** is the contract between the higher-order function and the callback: an inline arrow gets its parameter types from it, a callback with the wrong parameter type doesn't compile, a callback may take **fewer** parameters than it's given but not more, and a generic `applyToAll<T, U>` works for any list and any result — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S08.md §6](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters)
> **Also uses:** the `void` type (TS_S02 §10), arrow functions with a function type (TS_S05 §3), rest in destructuring (TS_S05 §7), a typed empty array (TS_S04 §5)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the message formatter toolkit again, with types on both sides of every callback. The higher-order functions declare what kind of callback they accept, and the callbacks get checked against it: a callback that expects a number where a string comes doesn't compile, while an inline arrow needs no types at all. `applyToAll` becomes generic, so it can also turn titles into lengths. Last, you read the callback type of `forEach` to answer "who calls it, with which arguments?". You train designing callback types.

## Revise first (10 min)

- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types) (`performJob(cb: (msg: string) => void)`) and [The `void` type](../../../../../ts/md/TS_S02.md#the-void-type).
- [TS_S05 §3 Where it saves a lot: callbacks](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks).
- [TS_S08 §6 Multiple generic parameters](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters).
- [JS S10 §4 Functions Accepting Callbacks](../../../../md/JS_S10.md#4-functions-accepting-callbacks).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `titles` array of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the formatter page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_04-callbacks/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — 3 typed callbacks

Create `type StringFn = (str: string) => string;` and write `upperFirstWord`, `slugify` and `censor` like the JS part, as function expressions stored in `const`s of type `StringFn`. Hover over `str` inside one of them.

### Task 2 — `transformer`

Write `transformer(str: string, fn: StringFn): void` like the JS part:

```
Original: flash sale on mint tea
Result: FLASH sale on mint tea
Done by: upperFirstWord
Original: Flash Sale On Mint Tea
Result: flash-sale-on-mint-tea
Done by: slugify
```

Call `transformer('x', (n: number) => String(n))` once: write the error (all 3 lines).

### Task 3 — A generic `applyToAll`

1. Write `applyToAll<T, U>(list: T[], fn: (item: T) => U): U[]` with a `for-of` and a typed empty array:

```
BEST tea in fes | THIS stupid bug | NEW phones
best tea in fes | this *** bug | new phones
```

2. Use it once more with an inline arrow that returns each title's length. Hover over the call: what did TypeScript pick for `T` and `U`?

```
Lengths: 15 | 15 | 10
```

### Task 4 — An inline callback

1. Write `repeatAction(times: number, fn: (i: number) => void): void`, and call it with an arrow written in the call, like the JS part. Hover over `i` in that arrow:

```
📩 SMS 1 sent
📩 SMS 2 sent
📩 SMS 3 sent
```

2. Break it on purpose, one at a time: type the arrow's parameter as `i: string` (write the error), then write an arrow that **returns** `i * 2` (does it compile? Why can a callback typed `void` return a value?).

### Task 5 — Built-in higher-order functions

1. Write `logTitle(title: string, i: number): void` and give it to `titles.forEach`:

```
1. best tea in fes
2. this stupid bug
3. new phones
```

2. Hover over `forEach`: which 3 arguments does it give its callback? Write a callback with a 4th parameter once: write the error. Then answer: who calls `logTitle`, and with which arguments? Why can it ignore the 3rd one?

### Task 6 — Why callbacks?

Like the JS part, answer in a comment: what is this idea called, and what do you gain? Add one sentence: what does the type `StringFn` add to that idea?

## Rules

- No `any`, no `as`.
- Callbacks are passed as values. `applyToAll` never changes `titles`, and uses no `map`.
- Every higher-order function types the callback it receives.

## Expected result

`tsc` prints nothing. **Console:**

```
Original: flash sale on mint tea
Result: FLASH sale on mint tea
Done by: upperFirstWord
Original: Flash Sale On Mint Tea
Result: flash-sale-on-mint-tea
Done by: slugify
BEST tea in fes | THIS stupid bug | NEW phones
best tea in fes | this *** bug | new phones
Lengths: 15 | 15 | 10
📩 SMS 1 sent
📩 SMS 2 sent
📩 SMS 3 sent
1. best tea in fes
2. this stupid bug
3. new phones
```

## Done when

- [ ] Task 1: 3 callbacks typed with `StringFn`
- [ ] Task 2: `transformer`, and the wrong callback error
- [ ] Task 3: generic `applyToAll`, and `T` / `U` for the lengths
- [ ] Task 4: the inferred `i`, the `string` error, the `void` question
- [ ] Task 5: `forEach`'s callback type, the 4-parameter error, who calls `logTitle`
- [ ] Task 6: abstraction, and what the type adds
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `onlyIf(test: (str: string) => boolean, fn: StringFn): StringFn`. `applyToAll(titles, onlyIf((t) => t.includes('tea'), upperFirstWord))` → `BEST tea in fes | this stupid bug | new phones`. Hover over `t` in the inline test.

## Hints

<details><summary>Task 2</summary>

`transformer` will call `fn` with a `string`. A callback that needs a `number` can't handle that: "Types of parameters … are incompatible".

</details>

<details><summary>Task 4</summary>

The arrow is written where a `(i: number) => void` is expected, so `i` gets the type `number` from there ([TS_S05 §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks)). A `void` return type for a callback means "the caller won't use what you return", not "you may not return anything".

</details>

<details><summary>Task 5</summary>

`forEach` calls the callback with the element, its index and the whole array. A function that takes fewer parameters can still be called with more arguments: JavaScript ignores the extra ones. A function that **needs** more can't be satisfied.

</details>
