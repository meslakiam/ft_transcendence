# 10.03 TS — Function Types: Text effects toolbox, typed

> **TS part of:** [10.03 — First-Class & Higher-Order Functions](../exercise.md) (the same 3 text effects; do the JS part first)
> **Main topic:** a **function type** (`type Effect = (text: string) => string`) describes a function **value**: a function assigned to it gets its parameter types from it, an `Effect[]` only accepts matching functions, and higher-order functions use it for what they receive and return; passing `shout()` instead of `shout` doesn't compile, and a generic placeholder makes `applyTwice` work for any type — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S08.md §5](../../../../../ts/md/TS_S08.md#5-generic-functions--inference)
> **Also uses:** `noImplicitAny` (TS_S03 §6), arrow functions with types (TS_S05 §3), default parameters (TS_S05 §4), interfaces for function types (TS_S06 §13)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You treat the text effects as values again, this time with a type for them: `Effect`. Giving a function that type types its parameter for you, and the array of effects refuses a function with the wrong shape. Higher-order functions get readable signatures: `makeRepeater(times: number): Effect` says "I return an effect" before you read the body. The classic mistake of the JS part's rules, `applyTwice(shout(), …)`, becomes a compile error. You train writing and reading function types.

## Revise first (10 min)

- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types).
- [TS_S08 §5 Generic Functions & Inference](../../../../../ts/md/TS_S08.md#5-generic-functions--inference).
- [TS_S06 §13 Interfaces for Function Types](../../../../../ts/md/TS_S06.md#13-interfaces-for-function-types).
- [JS S10 §3 First-Class & Higher-Order Functions](../../../../md/JS_S10.md#3-first-class--higher-order-functions).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 3 effects of the JS part, **commented out** (they have no types yet, so they don't compile), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the toolbox page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_03-first-class-higher-order/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Typed effects, and functions are objects

1. Uncomment the 3 effects and run `tsc`: write the errors.
2. Create `type Effect = (text: string) => string;`. Give `whisper` the type `Effect` and hover over `text` inside it: where did its type come from? Give `sparkle` typed parameters (`text: string`, and the default for `symbol`) and the return type `string`.
3. Give `shout` the type `Effect` too, and write `shout.uses = 0;`: write the error. An `Effect` only describes how to **call** the function. Remove the `Effect` annotation from `shout` and type its parameter instead: the property works now (TypeScript accepts properties added to a `const` function in the same file).
4. Like the JS part:

```
function · name: shout · params: 1
shout.uses: 1
```

### Task 2 — Functions in arrays and objects

1. Put the 3 effects in `const effects: Effect[]`. `sparkle` has 2 parameters: why does it still fit?
2. Add `(a: number, b: number) => a + b` to the array once: write the error (read its second line).
3. Like the JS part:

```
shout: SALAM!
whisper: salam...
sparkle: ✨ Salam ✨
bonjour...
```

### Task 3 — Which ones are higher-order?

Like the JS part, mark the 6 functions as **HOF** or **not**. This time, check each one by hovering: a function type in the parameters or in the return type means "higher-order".

### Task 4 — A function that receives a function

1. Write `applyTwice(fn: Effect, value: string): string`:

```
HEY!!
✨ ✨ wow ✨ ✨
```

2. Write `applyTwice(shout(), 'hey')` once: write the 2 errors. The rule "pass functions without `()`" is now checked for you.
3. Make it generic: `applyTwice<T>(fn: (value: T) => T, value: T): T`. The 2 calls still work, and now numbers too. Hover over the call to see `T`:

```
20
```

(`applyTwice((n: number) => n * 2, 5)`.)

### Task 5 — A function that returns a function

Write `makeRepeater(times: number): Effect`. Hover over `makeRepeater`, then over `triple`:

```
hahaha
```

### Task 6 — Both at once

Write `compose(f: Effect, g: Effect): Effect`, and `loudSparkle` from `shout` and `sparkle`:

```
✨ GOAL! ✨
```

## Rules

- No `any`, no `as`.
- Every function that receives or returns a function says so in its types.
- `makeRepeater` and `compose` return functions; they never log.

## Expected result

`tsc` prints nothing. **Console:**

```
function · name: shout · params: 1
shout.uses: 1
shout: SALAM!
whisper: salam...
sparkle: ✨ Salam ✨
bonjour...
HEY!!
✨ ✨ wow ✨ ✨
20
hahaha
✨ GOAL! ✨
```

## Done when

- [ ] Task 1: the untyped errors, `Effect`, the inferred `text`, the `uses` error and fix
- [ ] Task 2: `Effect[]`, why `sparkle` fits, the `add` error
- [ ] Task 3: 6 functions classified, checked by hovering
- [ ] Task 4: `applyTwice`, the `shout()` errors, the generic version
- [ ] Task 5: `makeRepeater` returns an `Effect`
- [ ] Task 6: `compose`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `pipe(...fns: Effect[]): Effect`: `pipe(whisper, sparkle, shout)('Hello')` → `✨ HELLO... ✨!`. Then describe `Effect` with an interface instead of a type alias ([TS_S06 §13](../../../../../ts/md/TS_S06.md#13-interfaces-for-function-types)): does anything else in your file need to change?

## Hints

<details><summary>Task 1</summary>

When a function is assigned to a variable with a function type, TypeScript reads the parameter types from that type: `text` is a `string` without writing it. A property like `uses` is not part of `(text: string) => string`.

</details>

<details><summary>Task 2</summary>

`sparkle`'s second parameter is optional (it has a default), so `sparkle(text)` works: it can be called like an `Effect`. `add` needs 2 numbers, but an `Effect` is called with 1 string.

</details>

<details><summary>Task 4</summary>

`shout()` **calls** the function (with no argument: the first error) and passes its result, a `string` (the second error). `applyTwice(shout, …)` passes the function itself.

</details>
