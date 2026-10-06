# 07.06 TS — Refactoring with a Safety Net: Water tracker, typed

> **TS part of:** [07.06 — Refactoring (DRY)](../exercise.md) (the same water tracker and the same test table; do the JS part first)
> **Main topic:** refactoring with the compiler as a safety net: `tsc` must give 0 errors after every step, each element is selected **once** with its type (one `!` instead of 41), and a literal union makes the repeated messages impossible to misspell — [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types), [TS_S02.md §9](../../../../../ts/md/TS_S02.md#the-type-keyword)
> **Also uses:** typed `querySelector` & `!` (TS_S15 §5, TS_S02 §11), `void` (TS_S02 §10), `const` literal types (TS_S10 §2), `style` on `HTMLElement` (07.05 TS)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page

## Goal

`src/app.ts` holds the water tracker of the JS part, already in TypeScript: it compiles and works, but every handler is a copy of the others, and each of the 41 selections needs its own `!`. You refactor it step by step, like the JS part, with 2 checks after **each** step: `tsc` gives 0 errors, and the click test gives the same page. Along the way, the 4 messages become a type, so a typo in one of them can't slip through. You train refactoring with types: the compiler checks the shape, the test checks the behavior.

## Revise first (10 min)

- [JS S07 §6 Refactoring (DRY)](../../../../md/JS_S07.md#6-refactoring-dry).
- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types) and [§9 Type aliases](../../../../../ts/md/TS_S02.md#the-type-keyword): one type, used in many places.
- [TS_S10 §2 `const` vs `let`](../../../../../ts/md/TS_S10.md#const-vs-let).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the working, repetitive code of the JS part, with a `!` after every `querySelector` and `<HTMLElement>` where `style` is used, and the `// TODO` markers at the end.
- `index.html`: the tracker of the JS part (`../style.css`): `.amount`, `.goal`, `.bar__fill` (a `<div>`), `.message`, and 4 buttons `.btn-glass`, `.btn-bottle`, `.btn-undo`, `.btn-reset`. It loads `dist/app.js`.

**The behavior you must keep:** see **Expected result**. Click through it **before** you change anything, and again after every task, right after `tsc`.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_06-refactoring-dry/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload and click the test.

## Tasks

### Task 1 — Measure the mess

Before changing anything, fill the comment under `// TODO Task 1`: how many `document.querySelector` (each with a `!`), how many `<HTMLElement>`, how many `2000`, how many lines. Run `tsc` (0 errors) and click the test table.

Answer in a comment: why does every `.bar__fill` selection need `<HTMLElement>`, but `.amount` and `.message` don't?

### Task 2 — Select once, with the right type

Store the 3 elements the handlers change in `const` variables at the top: `.amount` and `.message` as `HTMLParagraphElement`, `.bar__fill` as `HTMLDivElement`, each with **one** `!`. Use them everywhere. Run `tsc`, run the test.

Count the `!` after `querySelector` now (the 4 buttons still have theirs). If you forget to replace one old `document.querySelector('.amount')!`, does `tsc` tell you? Why not?

### Task 3 — One function to show the state

1. Create `type Message = 'Start drinking!' | 'Keep drinking!' | '💪 Halfway there!' | '🎉 Goal reached!';`.
2. Write `displayMessage(message: Message): void`, and `updateUI(): void` like the JS part: it reads `water` and updates the 3 elements. Each handler changes `water`, then calls `updateUI()`. The Reset handler too.
3. In `updateUI`, write `displayMessage('💪 Halfway there')` once (no `!` at the end): write the error. Undo.

Run `tsc`, run the test.

### Task 4 — Merge the branches

Like the JS part:
1. Set the color **once**, with a ternary: green when the goal is reached, else blue. Store the ternary in a `const` first and hover over it: what type did TypeScript infer?
2. The width `if / else` becomes one line with a ternary.
3. "Halfway there" and "Keep drinking" become one branch with a ternary for the message. Hover over that ternary: is it still a `Message`?

Run `tsc`, run the test.

### Task 5 — One function to add water

Write `addWater(ml: number): void`: it changes `water` (a negative `ml` removes water), never lets it go under `0`, and calls `updateUI()`. The glass, bottle and undo handlers each become **one line**. Run `tsc`, run the test.

### Task 6 — Name the numbers

1. Replace every `2000`, `250`, `500` and color code with constants at the top: `GOAL`, `GLASS`, `BOTTLE`, `GREEN`, `BLUE`. "Halfway" is `GOAL / 2`. Hover over `GOAL` and over `GREEN`: what types are they?
2. Write `.goal` from `GOAL` once when the page loads (`Goal: 2000 ml`).
3. Change `GOAL` to `3000` and check that **everything** follows (the halfway message at 1500, the goal at 3000, the `.goal` text). Put it back to `2000`.
4. Count again (the same things as Task 1) and write the new numbers next to the old ones.

## Rules

- After every task: `tsc` gives 0 errors **and** the test table gives the same page.
- `water` is the only state. `updateUI` is the only function that writes to the page (except `displayMessage`, which it calls).
- In the final file, each element is selected **once** with its type, and each number, color or message is typed **once** (the messages in `Message`, and at their one use).
- Handlers are 1 line each. No `any`.

## Expected result

`tsc` prints nothing. **Page**, clicks in this order (the same before and after the refactor):

| Click | `.amount` | Bar | `.message` | Bar color |
|---|---|---|---|---|
| *(page load)* | `0 ml` | empty | `Start drinking!` | blue |
| Glass | `250 ml` | 12.5% | `Keep drinking!` | blue |
| Bottle | `750 ml` | 37.5% | `Keep drinking!` | blue |
| Bottle | `1250 ml` | 62.5% | `💪 Halfway there!` | blue |
| Glass | `1500 ml` | 75% | `💪 Halfway there!` | blue |
| Bottle | `2000 ml` | 100% | `🎉 Goal reached!` | green |
| Bottle | `2500 ml` | 100% | `🎉 Goal reached!` | green |
| −250 | `2250 ml` | 100% | `🎉 Goal reached!` | green |
| −250 | `2000 ml` | 100% | `🎉 Goal reached!` | green |
| Reset | `0 ml` | empty | `Start drinking!` | blue |
| −250 | `0 ml` | empty | `Start drinking!` | blue |

The final file is about a third of the original length, with one `!` per element instead of 41.

## Done when

- [ ] Task 1: the 4 counts, the test passes, and the `<HTMLElement>` answer
- [ ] Task 2: 3 typed elements selected once, and the "forgotten old line" answer
- [ ] Task 3: `Message`, `displayMessage`, `updateUI`, and the misspelled-message error
- [ ] Task 4: branches merged, and the 2 hover types
- [ ] Task 5: `addWater(ml)`, handlers of 1 line
- [ ] Task 6: constants and their types, the `GOAL = 3000` check, and the new counts
- [ ] Rules: `tsc` and the test after every task

## Bonus (optional)

Like the JS bonus, add a **Cup · 150 ml** button (in `index.html`, with a class `btn-cup`). How many lines do you add? Then try to show a new message `'☕ Nice cup!'` for a moment after a cup: what does `tsc` say, and what's the one place you must change to allow it?

## Hints

<details><summary>Task 1</summary>

`style` belongs to `HTMLElement`; `querySelector('.bar__fill')` only gives an `Element` (07.05 TS). `textContent` exists on every node, so `.amount` and `.message` work as plain `Element`s.

</details>

<details><summary>Task 2</summary>

An old line that still selects the element again is valid code: it has the right type and does the right thing, it's only **repeated**. TypeScript checks types, not duplication: that's what your counts are for.

</details>

<details><summary>Task 3</summary>

`displayMessage` only accepts the 4 strings of `Message`, exactly. A message written in one place and expected in another can't drift apart anymore.

</details>

<details><summary>Task 4</summary>

A ternary between 2 string literals gives the union of the 2 literal types. Between 2 `Message`s, it's still a `Message`, so `displayMessage` accepts it.

</details>

<details><summary>Task 6</summary>

A `const` keeps the literal type of its value ([TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let)): `GOAL` is `2000`, `GREEN` is `'#22c55e'`. `GOAL / 2` is a `number`.

</details>
