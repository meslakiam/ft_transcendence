# 08.08 TS — Typing `this`: The `this` detective, typed

> **TS part of:** [08.08 — The `this` Keyword](../exercise.md) (the same playlist and buttons; do the JS part first)
> **Main topic:** TypeScript gives `this` a type in each kind of call (the object for a method, the element for a regular listener, the global object at the top level), refuses a `this` that would be `any` or a hidden global (`noImplicitThis`), and a written `this` "parameter" turns a call that loses `this` into a compile error — [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), [TS_S11.md §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind)
> **Also uses:** `unknown` (TS_S02 §13), object types (TS_S02 §9), `TS2367` (TS_S07 §4), typed listeners (07.03 TS), `insertAdjacentHTML` (JS S13 §2)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You investigate `this` again, but now with a second detective: the compiler. For every way to call a function, you predict `this`, then ask TypeScript with a hover or an error. TypeScript already knows `this` in a method and in a regular click handler. It refuses the 2 dangerous cases (a plain function and a top-level arrow) and even tells you what `this` would have been. Then you take a method out of its object: TypeScript misses it, until you **write** the type of `this`. You train reading `this` with types, and replacing it with `e.currentTarget` where it doesn't fit.

## Revise first (10 min)

- [JS S08 §8 The this Keyword](../../../../md/JS_S08.md#8-the-this-keyword): the table.
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `noImplicitThis`.
- [TS_S11 §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind): only the part about `this: any`, "a special syntax for telling TypeScript what `this` inside a function refers to".

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `playlist` object of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the detective page of the JS part (`../style.css`): `.btn-regular`, `.btn-arrow` and an empty `ul.clues`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_08-this-keyword/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Predict

Copy your table of the JS part into the comment, with one more column: **what TypeScript says** (a type from a hover, or an error). Fill it during Tasks 2–5.

### Task 2 — 3 tests

1. At the top level, hover over `this` and write its type. Log `` `global: this === window → ${this === window}` ``.
2. Write `const showThis = function () { return this; };`. Run `tsc`: write the error. Fix it by telling TypeScript what `this` can be: `function (this: unknown)`. Log the simple-call test of the JS part.
3. Write `const arrowThis = () => this;`. Run `tsc`: write the error, and what it tells you about the arrow's `this`. Delete it: in TypeScript, this test doesn't compile.

```
global: this === window → true
simple call: this === undefined → true
```

### Task 3 — A method

Add `owner()` and `describe()` to `playlist`, like the JS part. Hover over `playlist.owner()`: what type is the `this` it returns?

```
method: this === playlist → true
Road trip (12 songs)
```

### Task 4 — `this` is decided at call time

1. Create `const podcast = { name: 'Tech Talk', songs: 5 };` and write `podcast.describe = playlist.describe;`. Run `tsc`: write the error. Create `podcast` with `describe: playlist.describe` **in its literal** instead, and log `podcast.describe()`:

```
Tech Talk (5 songs)
```

2. Take the method out: `const describe = playlist.describe;` then `describe();`. Run `tsc`: what does it say? Reload: write the console error.
3. Create `type Show = { name: string; songs: number };` and give `describe` a `this` parameter: `describe(this: Show) { … }`. Run `tsc` again: write the error at the `describe()` call. Delete the bad call (keep the `this` type).

### Task 5 — Event listeners

Write `addClue(text: string): void` like the JS part.

1. `.btn-regular` gets a **regular** function handler. Hover over `this` inside it: what type? Add the clue `regular handler: this is the button → <true/false>`.
2. `.btn-arrow` gets an **arrow** handler that compares `this` with the button. Run `tsc`: write the errors. In an arrow handler, use the event instead: take the event as `e`, and add `arrow handler: e.currentTarget is the button → <true/false>`.

## Rules

- Every `true` / `false` comes from an `===` comparison.
- `describe` reads its data with `this`, never with `playlist.`.
- No `any`: `this` gets a type where TypeScript can't infer it.
- The final file compiles: the tests that can't compile are deleted, with their error written down.

## Expected result

`tsc` prints nothing. **Console:**

```
global: this === window → true
simple call: this === undefined → true
method: this === playlist → true
Road trip (12 songs)
Tech Talk (5 songs)
```

**Page:** after a click on each button, the list shows:
- `regular handler: this is the button → true`
- `arrow handler: e.currentTarget is the button → true`

## Done when

- [ ] Task 1: the table with TypeScript's column
- [ ] Task 2: the global type, the `TS2683` fix with `this: unknown`, and the `TS7041` answer
- [ ] Task 3: 2 methods, and the type of `this` in a method
- [ ] Task 4: the borrowed method in the literal, the lost `this` TypeScript misses, and the `TS2684` with `this: Show`
- [ ] Task 5: the button type of `this`, the arrow errors, and `e.currentTarget`
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, change the text of the clicked button to `Clicked ✓` inside the regular handler, using only `this`. Hover over `this.textContent`: why does TypeScript allow it there? Then do the same in the arrow handler with `e.currentTarget`: hover over it. What type is it, and why can't you write `textContent` on it directly?

## Hints

<details><summary>Task 2</summary>

A plain function's `this` depends on the call, so TypeScript can't type it: with `strict`, that's an error ([TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on)). `this: unknown` is not a real parameter: it only tells TypeScript what `this` may be, and it's gone in `dist/app.js` ([TS_S11 §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind)).

</details>

<details><summary>Task 4</summary>

Without a written `this` type, TypeScript doesn't check **how** a method is called. With `this: Show`, every call must have a `Show` before the dot: `describe()` has nothing there (`void`).

</details>

<details><summary>Task 5</summary>

The DOM types say that a regular listener on a button is called with `this` = that button. An arrow at the top level takes the global `this`, which can never be the button: TypeScript reports both problems. `e.currentTarget` is the element the listener is attached to, whatever kind of function you use.

</details>
